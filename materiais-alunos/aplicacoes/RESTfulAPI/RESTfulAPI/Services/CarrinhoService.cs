using System.Globalization;
using Microsoft.EntityFrameworkCore;
using RESTfulAPI.Data;
using RESTfulAPI.DTOs;
using RESTfulAPI.Entities;
using RESTfulAPI.Erros;
using RESTfulAPI.Mappers;

namespace RESTfulAPI.Services;

// O carrinho de um cliente, na tabela CarrinhoItens (aula A). Uma linha por produto
// (o índice único UtilizadorId + ProdutoId garante-o); a linha guarda só a quantidade.
// As regras de stock são as mesmas do carrinho de visitante (CarrinhoLocal, na RCLAPI),
// mas aqui são as que contam: a app pode enganar-se ou ser enganada, a API não.
public class CarrinhoService(AppDbContext db) : ICarrinhoService
{
    private static readonly CultureInfo Portugues = CultureInfo.GetCultureInfo("pt-PT");

    // A quantidade máxima que se pode ter: o stock, arredondado para baixo (3,5 Kg → 3).
    // 0 se o produto não estiver à venda.
    private static int Maximo(Produto p) => p.Disponivel ? (int)Math.Floor(p.EmStock) : 0;

    private static string Unidade(Produto p) => p.modoentrega?.Nome ?? "unidades";

    public async Task<CarrinhoDto> ObterAsync(string utilizadorId)
    {
        // Sem AsNoTracking: as linhas podem ser corrigidas e gravadas já a seguir.
        var linhas = await db.CarrinhoItens
            .Where(c => c.UtilizadorId == utilizadorId)
            .OrderBy(c => c.DataAdicao)
            .Include(c => c.produto).ThenInclude(p => p.categoria)
            .Include(c => c.produto).ThenInclude(p => p.modoentrega)
            .ToListAsync();

        var itens = new List<ItemCarrinhoDto>();
        var avisos = new List<string>();

        foreach (var linha in linhas)
        {
            var produto = linha.produto;
            var maximo = Maximo(produto);

            // Deixou de estar à venda: sai do carrinho.
            if (maximo == 0)
            {
                avisos.Add($"{produto.Nome} deixou de estar à venda e foi retirado do carrinho.");
                db.CarrinhoItens.Remove(linha);
                continue;
            }

            // O stock baixou: a quantidade desce até ao que há.
            if (linha.Quantidade > maximo)
            {
                avisos.Add($"Só temos {maximo.ToString(Portugues)} {Unidade(produto)} de {produto.Nome}. Ajustámos a quantidade.");
                linha.Quantidade = maximo;
            }

            itens.Add(new ItemCarrinhoDto(produto.ToDto(), linha.Quantidade));
        }

        // Se alguma coisa foi corrigida, grava (sem correções, o SaveChanges não faz nada).
        await db.SaveChangesAsync();
        return new CarrinhoDto(itens, avisos);
    }

    public async Task<Resultado> DefinirAsync(string utilizadorId, int produtoId, int quantidade)
    {
        var produto = await db.Produtos.Include(p => p.modoentrega).FirstOrDefaultAsync(p => p.Id == produtoId);
        if (produto is null)
            return Resultado.NaoEncontrado(CodigosErro.ProdutoNaoEncontrado, $"O produto {produtoId} não existe.");

        var maximo = Maximo(produto);
        if (maximo == 0)
            return Resultado.Conflito(CodigosErro.ProdutoIndisponivel, $"{produto.Nome}: de momento não está à venda.");
        if (quantidade > maximo)
            return Resultado.Conflito(CodigosErro.StockInsuficiente,
                $"Só temos {maximo.ToString(Portugues)} {Unidade(produto)} de {produto.Nome}.");

        // Já está no carrinho: muda a quantidade. Não está: linha nova.
        var linha = await db.CarrinhoItens.FirstOrDefaultAsync(c => c.UtilizadorId == utilizadorId && c.ProdutoId == produtoId);
        if (linha is null)
            db.CarrinhoItens.Add(new CarrinhoItem { UtilizadorId = utilizadorId, ProdutoId = produtoId, Quantidade = quantidade });
        else
            linha.Quantidade = quantidade;

        await db.SaveChangesAsync();
        return Resultado.Ok();
    }

    public async Task RemoverAsync(string utilizadorId, int produtoId) =>
        await db.CarrinhoItens.Where(c => c.UtilizadorId == utilizadorId && c.ProdutoId == produtoId).ExecuteDeleteAsync();

    public async Task<CarrinhoDto> SincronizarAsync(string utilizadorId, List<LinhaCarrinhoDto> linhas)
    {
        var avisos = new List<string>();

        // O mesmo produto duas vezes no pedido: junta-se numa linha só.
        var pedidas = linhas.GroupBy(l => l.ProdutoId)
            .ToDictionary(g => g.Key, g => g.Sum(l => l.Quantidade));

        // Os produtos pedidos que existem, e o carrinho que a conta já tem.
        var ids = pedidas.Keys.ToList();
        var produtos = await db.Produtos.Include(p => p.modoentrega)
            .Where(p => ids.Contains(p.Id)).ToDictionaryAsync(p => p.Id);
        var naConta = await db.CarrinhoItens.Where(c => c.UtilizadorId == utilizadorId)
            .ToDictionaryAsync(c => c.ProdutoId);

        foreach (var (produtoId, quantidadeDispositivo) in pedidas)
        {
            if (!produtos.TryGetValue(produtoId, out var produto))
            {
                avisos.Add("Um produto do carrinho deste dispositivo já não existe na loja.");
                continue;
            }

            var maximo = Maximo(produto);
            if (maximo == 0)
            {
                avisos.Add($"{produto.Nome} deixou de estar à venda e não passou para a conta.");
                continue;
            }

            // Soma: o que a conta já tinha + o que estava no dispositivo, até ao stock.
            naConta.TryGetValue(produtoId, out var linha);
            var total = (linha?.Quantidade ?? 0) + quantidadeDispositivo;
            if (total > maximo)
            {
                avisos.Add($"Só temos {maximo.ToString(Portugues)} {Unidade(produto)} de {produto.Nome}: o carrinho ficou com {maximo.ToString(Portugues)}.");
                total = maximo;
            }

            if (linha is null)
                db.CarrinhoItens.Add(new CarrinhoItem { UtilizadorId = utilizadorId, ProdutoId = produtoId, Quantidade = total });
            else
                linha.Quantidade = total;
        }

        await db.SaveChangesAsync();

        // O carrinho completo, já com os dados atuais (e os avisos do Obter, se os houver).
        var carrinho = await ObterAsync(utilizadorId);
        return carrinho with { Avisos = [.. avisos, .. carrinho.Avisos] };
    }
}
