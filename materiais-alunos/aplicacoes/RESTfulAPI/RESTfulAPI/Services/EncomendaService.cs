using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using RESTfulAPI.Autenticacao;
using RESTfulAPI.Data;
using RESTfulAPI.DTOs;
using RESTfulAPI.Entities;
using RESTfulAPI.Erros;
using RESTfulAPI.Mappers;

namespace RESTfulAPI.Services;

// As encomendas dos clientes (aula C). Duas ideias novas, usadas em quase todos os métodos:
//
// 1. TRANSAÇÃO: uma operação com vários passos (criar a encomenda, descontar o stock, esvaziar
//    o carrinho) ou acontece toda, ou não acontece nada. BeginTransactionAsync abre-a;
//    CommitAsync confirma tudo; se o método sair antes do Commit (um return, uma exceção),
//    o "await using" fecha a transação e a base de dados desfaz tudo (rollback).
//
// 2. "SÓ MUDA SE AINDA ESTIVER COMO EU LI": um UPDATE com condição (ExecuteUpdateAsync).
//    O stock só desce se ainda houver (WHERE EmStock >= quantidade); o estado só muda se ainda
//    for o que se leu (WHERE Estado = 'Paga'). A base de dados faz a verificação e a alteração
//    de uma só vez: dois pedidos ao mesmo tempo nunca vendem a mesma laranja duas vezes.
public class EncomendaService(AppDbContext db) : IEncomendaService
{
    // ---------- Criar ----------

    public async Task<Resultado<EncomendaDto>> CriarAsync(string utilizadorId, string nome, CriarEncomendaDto dados)
    {
        var conta = await db.Users.Include(u => u.morada).FirstOrDefaultAsync(u => u.Id == utilizadorId);
        if (conta is null)
            return Resultado<EncomendaDto>.NaoEncontrado(CodigosErro.ContaNaoEncontrada, "A conta já não existe.");

        // O carrinho guardado na API (aula B): é daqui que vêm os produtos e as quantidades.
        var carrinho = await db.CarrinhoItens
            .Where(c => c.UtilizadorId == utilizadorId)
            .Include(c => c.produto).ThenInclude(p => p.modoentrega)
            .OrderBy(c => c.DataAdicao)
            .ToListAsync();
        if (carrinho.Count == 0)
            return Resultado<EncomendaDto>.Invalido(CodigosErro.CarrinhoVazio, "O carrinho está vazio.");

        // As moradas são CÓPIAS (linhas novas em Moradas): se o cliente mudar a da conta, a encomenda não muda.
        var entrega = dados.MoradaEntrega?.ToEntity() ?? (conta.morada is null ? null : Copia(conta.morada));
        if (entrega is null)
            return Resultado<EncomendaDto>.Invalido(CodigosErro.MoradaEmFalta,
                "Indica a morada de entrega: a tua conta ainda não tem morada.");
        var faturacao = dados.MoradaFaturacao?.ToEntity() ?? Copia(entrega);

        var encomenda = new Encomenda
        {
            // Um número provisório e único: o definitivo (FL-2026-000123) precisa do Id, que só existe depois de gravar.
            Numero = "TMP-" + Guid.NewGuid().ToString("N")[..16],
            UtilizadorId = utilizadorId,
            Estado = EstadoEncomenda.AguardaPagamento,
            // Cópias dos dados do cliente, como estão hoje.
            NomeCliente = conta.NomeParaMostrar(),
            EmailCliente = conta.Email ?? "",
            TelemovelCliente = dados.Telemovel ?? conta.Telemovel,
            NifFaturacao = dados.Nif,
            moradaentrega = entrega,
            moradafaturacao = faturacao
        };

        // A partir daqui, tudo ou nada.
        await using var transacao = await db.Database.BeginTransactionAsync();

        foreach (var item in carrinho)
        {
            var produto = item.produto;
            var confirmada = await ReservarAsync(produto.Id, item.Quantidade);

            // A linha copia o produto como está agora (nome, detalhe, preço, IVA): se a loja o mudar
            // amanhã, esta encomenda continua a mostrar o que o cliente comprou.
            encomenda.linhas.Add(new LinhaEncomenda
            {
                ProdutoId = produto.Id,
                NomeProduto = produto.Nome ?? "",
                DetalheProduto = produto.Detalhe ?? "",
                ModoEntregaNome = produto.modoentrega?.Nome,
                PrecoUnitario = produto.Preco,
                TaxaIva = produto.TaxaIva,
                QuantidadePedida = item.Quantidade,
                QuantidadeConfirmada = confirmada,
                TotalLinha = produto.Preco * confirmada
            });
        }

        // Nenhum produto tinha stock: não há encomenda. Sai sem Commit: a transação desfaz tudo.
        if (encomenda.linhas.All(l => l.QuantidadeConfirmada == 0))
            return Resultado<EncomendaDto>.Conflito(CodigosErro.StockInsuficiente,
                "Nenhum produto do carrinho tem stock. Não foi criada nenhuma encomenda.");

        // Os totais. Os preços já incluem IVA: o valor sem IVA de cada linha é Total / (1 + taxa),
        // arredondado a cêntimos; o IVA é a diferença.
        encomenda.Total = encomenda.linhas.Sum(l => l.TotalLinha);
        encomenda.TotalSemIva = encomenda.linhas.Sum(l =>
            Math.Round(l.TotalLinha / (1 + l.TaxaIva / 100m), 2, MidpointRounding.AwayFromZero));
        encomenda.TotalIva = encomenda.Total - encomenda.TotalSemIva;

        var faltas = encomenda.linhas.Count(l => l.QuantidadeConfirmada < l.QuantidadePedida);
        Registar(encomenda, EstadoEncomenda.AguardaPagamento, utilizadorId, nome,
            faltas == 0
                ? "Encomenda criada."
                : $"Encomenda criada. Sem stock suficiente para {faltas} produto(s).");

        db.Encomendas.Add(encomenda);
        // O carrinho esvazia (as linhas foram lidas acima, por isso o EF Core sabe quais são).
        db.CarrinhoItens.RemoveRange(carrinho);
        await db.SaveChangesAsync();

        // Agora já há Id: o número definitivo.
        encomenda.Numero = $"FL-{encomenda.Data:yyyy}-{encomenda.Id:D6}";
        await db.SaveChangesAsync();

        // Tudo correu bem: confirma.
        await transacao.CommitAsync();

        return Resultado<EncomendaDto>.Ok(encomenda.ToDto());
    }

    // Tira do stock até "pedida" unidades. Devolve quantas conseguiu (0 se não havia).
    private async Task<int> ReservarAsync(int produtoId, int pedida)
    {
        // Até 3 tentativas: entre ler o stock e descontá-lo, outro cliente pode ter levado algum.
        for (var tentativa = 1; tentativa <= 3; tentativa++)
        {
            // 1. Quanto há agora? Um produto que não está à venda conta como 0.
            var stock = await db.Produtos
                .Where(p => p.Id == produtoId && p.Disponivel)
                .Select(p => p.EmStock)
                .FirstOrDefaultAsync();
            var quantidade = Math.Min(pedida, (int)Math.Floor(stock));
            if (quantidade <= 0)
                return 0;

            // 2. Desconta, mas só se ainda houver. Um único UPDATE:
            //    UPDATE Produtos SET EmStock = EmStock - 3, Disponivel = (EmStock - 3 > 0)
            //    WHERE Id = 7 AND Disponivel = 1 AND EmStock >= 3
            //    Se chegar a 0, o produto deixa de estar à venda (a restrição CK_Produtos_DisponivelComStock obriga).
            var alteradas = await db.Produtos
                .Where(p => p.Id == produtoId && p.Disponivel && p.EmStock >= quantidade)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(p => p.EmStock, p => p.EmStock - quantidade)
                    .SetProperty(p => p.Disponivel, p => p.EmStock - quantidade > 0));

            // 1 linha alterada: conseguiu. 0: alguém levou o stock entretanto; volta a ler.
            if (alteradas == 1)
                return quantidade;
        }
        return 0;
    }

    private static Morada Copia(Morada m) => new()
    {
        Rua = m.Rua,
        Localidade = m.Localidade,
        Cidade = m.Cidade,
        CodigoPostal = m.CodigoPostal,
        Pais = m.Pais
    };

    // ---------- Listar e obter ----------

    public async Task<PaginaDto<EncomendaResumoDto>> ListarAsync(string utilizadorId, FiltroEncomendasDto filtro)
    {
        // Só as do cliente. A consulta vai crescendo; só é executada no CountAsync e no ToListAsync.
        var consulta = db.Encomendas.AsNoTracking().Where(e => e.UtilizadorId == utilizadorId);

        if (!string.IsNullOrWhiteSpace(filtro.Estado))
            consulta = consulta.Where(e => e.Estado == filtro.Estado);
        if (filtro.De is DateTime de)
            consulta = consulta.Where(e => e.Data >= de.Date);
        if (filtro.Ate is DateTime ate)
            consulta = consulta.Where(e => e.Data < ate.Date.AddDays(1));

        consulta = filtro.Ordem switch
        {
            "antigas" => consulta.OrderBy(e => e.Data),
            "maior" => consulta.OrderByDescending(e => e.Total).ThenByDescending(e => e.Data),
            "menor" => consulta.OrderBy(e => e.Total).ThenByDescending(e => e.Data),
            _ => consulta.OrderByDescending(e => e.Data)
        };

        // Quantas são ao todo (para os botões das páginas) e só as desta página (SKIP e TAKE no SQL).
        var total = await consulta.CountAsync();
        var itens = await consulta
            .Skip((filtro.Pagina - 1) * filtro.PorPagina)
            .Take(filtro.PorPagina)
            .Select(e => new EncomendaResumoDto(
                e.Id, e.Numero, e.Data, e.Estado, EstadoEncomenda.Nome(e.Estado),
                e.linhas.Count(l => l.QuantidadeConfirmada > 0),
                e.linhas.Any(l => l.QuantidadeConfirmada < l.QuantidadePedida),
                e.Total))
            .ToListAsync();

        return new PaginaDto<EncomendaResumoDto>(itens, total, filtro.Pagina, filtro.PorPagina);
    }

    public async Task<Resultado<EncomendaDto>> ObterAsync(string utilizadorId, int id)
    {
        var encomenda = await Completa()
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == id && e.UtilizadorId == utilizadorId);

        return encomenda is null
            ? NaoEncontrada()
            : Resultado<EncomendaDto>.Ok(encomenda.ToDto());
    }

    // ---------- Pagar e cancelar ----------

    public async Task<Resultado<EncomendaDto>> PagarAsync(string utilizadorId, string nome, int id)
    {
        var estado = await EstadoAtualAsync(utilizadorId, id);
        if (estado is null)
            return NaoEncontrada();
        if (estado != EstadoEncomenda.AguardaPagamento)
            return Resultado<EncomendaDto>.Conflito(CodigosErro.EncomendaEstadoInvalido, "Esta encomenda já não está à espera de pagamento.");

        // O "banco" demora um pouco a responder (é aqui que a app mostra o loader).
        await Task.Delay(TimeSpan.FromSeconds(2));
        var referencia = $"SIM-{RandomNumberGenerator.GetInt32(10_000_000, 100_000_000)}";

        await using var transacao = await db.Database.BeginTransactionAsync();

        // Só passa a AguardaConfirmacao se ainda estiver em AguardaPagamento (o cliente pode ter cancelado noutro separador).
        DateTime? agora = DateTime.UtcNow;
        var alteradas = await db.Encomendas
            .Where(e => e.Id == id && e.Estado == EstadoEncomenda.AguardaPagamento)
            .ExecuteUpdateAsync(s => s
                .SetProperty(e => e.Estado, EstadoEncomenda.AguardaConfirmacao)
                .SetProperty(e => e.DataPagamento, agora)
                .SetProperty(e => e.ReferenciaPagamento, referencia));
        if (alteradas == 0)
            return Resultado<EncomendaDto>.Conflito(CodigosErro.EncomendaEstadoInvalido, "A encomenda mudou entretanto. Atualiza a página.");

        db.AcoesEncomenda.Add(Acao(id, EstadoEncomenda.AguardaPagamento, EstadoEncomenda.AguardaConfirmacao,
            utilizadorId, nome, $"Pagamento simulado ({referencia})."));
        await db.SaveChangesAsync();
        await transacao.CommitAsync();

        return await ObterAsync(utilizadorId, id);
    }

    public async Task<Resultado<EncomendaDto>> CancelarAsync(string utilizadorId, string nome, int id, string? motivo)
    {
        var estado = await EstadoAtualAsync(utilizadorId, id);
        if (estado is null)
            return NaoEncontrada();
        if (!EstadoEncomenda.ClientePodeCancelar(estado))
            return Resultado<EncomendaDto>.Conflito(CodigosErro.EncomendaEstadoInvalido,
                $"A encomenda está \"{EstadoEncomenda.Nome(estado)}\": já não pode ser cancelada.");

        await using var transacao = await db.Database.BeginTransactionAsync();

        // 1. O estado só muda se ainda for o que se leu (a loja pode ter começado a preparar entretanto).
        var alteradas = await db.Encomendas
            .Where(e => e.Id == id && e.Estado == estado)
            .ExecuteUpdateAsync(s => s.SetProperty(e => e.Estado, EstadoEncomenda.Cancelada));
        if (alteradas == 0)
            return Resultado<EncomendaDto>.Conflito(CodigosErro.EncomendaEstadoInvalido, "A encomenda mudou entretanto. Atualiza a página.");

        // 2. O stock volta (dentro da mesma transação: se o passo 3 falhar, também se desfaz).
        await ReporStockAsync(db, id);

        // 3. O histórico.
        var descricao = "Cancelada pelo cliente."
            + (string.IsNullOrWhiteSpace(motivo) ? "" : $" Motivo: {motivo.Trim()}")
            + (EstadoEncomenda.JaPaga(estado) ? " Reembolso simulado." : "")
            + " Stock reposto.";
        db.AcoesEncomenda.Add(Acao(id, estado, EstadoEncomenda.Cancelada, utilizadorId, nome, descricao));
        await db.SaveChangesAsync();

        await transacao.CommitAsync();
        return await ObterAsync(utilizadorId, id);
    }

    // Devolve ao stock o que cada linha tinha confirmado. Se o produto estava esgotado (stock 0),
    // volta a ficar à venda. Linhas cujo produto foi apagado (ProdutoId null) ficam de fora.
    // É public static porque a Gestão de Loja faz o mesmo (lá, numa cópia deste método).
    public static async Task ReporStockAsync(AppDbContext contexto, int encomendaId)
    {
        var linhas = await contexto.LinhasEncomenda
            .Where(l => l.EncomendaId == encomendaId && l.ProdutoId != null && l.QuantidadeConfirmada > 0)
            .Select(l => new { l.ProdutoId, l.QuantidadeConfirmada })
            .ToListAsync();

        foreach (var linha in linhas)
        {
            await contexto.Produtos
                .Where(p => p.Id == linha.ProdutoId)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(p => p.Disponivel, p => p.Disponivel || p.EmStock == 0)
                    .SetProperty(p => p.EmStock, p => p.EmStock + linha.QuantidadeConfirmada));
        }
    }

    // ---------- Ajudantes ----------

    // A encomenda com tudo o que o detalhe mostra.
    private IQueryable<Encomenda> Completa() => db.Encomendas
        .Include(e => e.moradaentrega)
        .Include(e => e.moradafaturacao)
        .Include(e => e.linhas)
        .Include(e => e.acoes);

    // O estado de uma encomenda do cliente (null: não existe ou é de outro cliente).
    private Task<string?> EstadoAtualAsync(string utilizadorId, int id) => db.Encomendas
        .Where(e => e.Id == id && e.UtilizadorId == utilizadorId)
        .Select(e => e.Estado)
        .FirstOrDefaultAsync();

    // Acrescenta uma ação a uma encomenda que ainda vai ser gravada (na criação) e muda o estado.
    private static void Registar(Encomenda e, string novo, string utilizadorId, string nome, string descricao)
    {
        e.acoes.Add(new AcaoEncomenda
        {
            EstadoAnterior = null,
            EstadoNovo = novo,
            Descricao = descricao,
            UtilizadorId = utilizadorId,
            NomeUtilizador = nome,
            Perfil = Perfis.Cliente
        });
        e.Estado = novo;
    }

    // Uma ação de uma encomenda que já existe (pagar, cancelar). Na API, quem age é sempre um cliente.
    private static AcaoEncomenda Acao(int encomendaId, string anterior, string novo,
        string utilizadorId, string nome, string descricao) => new()
    {
        EncomendaId = encomendaId,
        EstadoAnterior = anterior,
        EstadoNovo = novo,
        Descricao = descricao,
        UtilizadorId = utilizadorId,
        NomeUtilizador = nome,
        Perfil = Perfis.Cliente
    };

    private static Resultado<EncomendaDto> NaoEncontrada() =>
        Resultado<EncomendaDto>.NaoEncontrado(CodigosErro.EncomendaNaoEncontrada, "Não encontrámos esta encomenda.");
}
