using System.Security.Cryptography;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using GestaoLoja.Data;
using GestaoLoja.Entities;
using GestaoLoja.Interfaces;

namespace GestaoLoja.Services;

// O tratamento das encomendas pelos funcionários (aula C). A Gestão de Loja fala diretamente com
// a base de dados (não passa pela API), por isso as regras da API têm de estar também aqui:
// - quem pode fazer o quê está no EstadoEncomenda (o mesmo ficheiro nos dois projetos);
// - cada mudança é uma transação: o estado, o stock e o histórico mudam juntos, ou nada muda;
// - o estado só muda se ainda for o que se leu (UPDATE ... WHERE Estado = @lido): se o cliente
//   cancelar no mesmo instante em que o gestor expede, só um dos dois consegue.
public class EncomendasService(IDbContextFactory<ApplicationDbContext> fabrica,
    AuthenticationStateProvider autenticacao, UserManager<ApplicationUser> userManager) : IEncomendasService
{
    public async Task<string?> AvancarAsync(int id)
    {
        await using var db = await fabrica.CreateDbContextAsync();

        var estado = await EstadoAtualAsync(db, id);
        if (estado is null)
            return "A encomenda já não existe.";
        if (EstadoEncomenda.Seguinte(estado) is not { } seguinte)
            return $"Não há nada a fazer numa encomenda \"{EstadoEncomenda.Nome(estado)}\".";

        var novo = seguinte.Novo;
        // Ao expedir, a encomenda ganha um código de expedição (fictício).
        string? codigo = novo == EstadoEncomenda.Enviada
            ? $"EXP-{RandomNumberGenerator.GetInt32(10_000_000, 100_000_000)}"
            : null;

        await using var transacao = await db.Database.BeginTransactionAsync();

        // Só muda se ainda estiver como se leu. "codigo ?? e.CodigoExpedicao": só mexe no código ao expedir.
        var alteradas = await db.Encomendas
            .Where(e => e.Id == id && e.Estado == estado)
            .ExecuteUpdateAsync(s => s
                .SetProperty(e => e.Estado, novo)
                .SetProperty(e => e.CodigoExpedicao, e => codigo ?? e.CodigoExpedicao));
        if (alteradas == 0)
            return "A encomenda mudou entretanto (o cliente pode tê-la cancelado). Atualiza a página.";

        var descricao = novo switch
        {
            EstadoEncomenda.Paga => "Pagamento confirmado.",
            EstadoEncomenda.EmPreparacao => "Encomenda em preparação.",
            EstadoEncomenda.Enviada => $"Encomenda expedida (código {codigo}).",
            EstadoEncomenda.Entregue => "Encomenda entregue.",
            _ => EstadoEncomenda.Nome(novo)
        };
        db.AcoesEncomenda.Add(await AcaoAsync(id, estado, novo, descricao));
        await db.SaveChangesAsync();

        await transacao.CommitAsync();
        return null;
    }

    public async Task<string?> CancelarAsync(int id, string? motivo)
    {
        await using var db = await fabrica.CreateDbContextAsync();

        var estado = await EstadoAtualAsync(db, id);
        if (estado is null)
            return "A encomenda já não existe.";
        if (!EstadoEncomenda.FuncionarioPodeCancelar(estado))
            return $"Uma encomenda \"{EstadoEncomenda.Nome(estado)}\" já não pode ser cancelada.";

        await using var transacao = await db.Database.BeginTransactionAsync();

        // 1. O estado (só se ainda for o que se leu).
        var alteradas = await db.Encomendas
            .Where(e => e.Id == id && e.Estado == estado)
            .ExecuteUpdateAsync(s => s.SetProperty(e => e.Estado, EstadoEncomenda.Cancelada));
        if (alteradas == 0)
            return "A encomenda mudou entretanto. Atualiza a página.";

        // 2. O stock volta (igual ao EncomendaService.ReporStockAsync da API).
        var linhas = await db.LinhasEncomenda
            .Where(l => l.EncomendaId == id && l.ProdutoId != null && l.QuantidadeConfirmada > 0)
            .Select(l => new { l.ProdutoId, l.QuantidadeConfirmada })
            .ToListAsync();
        foreach (var linha in linhas)
        {
            await db.Produtos
                .Where(p => p.Id == linha.ProdutoId)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(p => p.Disponivel, p => p.Disponivel || p.EmStock == 0)
                    .SetProperty(p => p.EmStock, p => p.EmStock + linha.QuantidadeConfirmada));
        }

        // 3. O histórico.
        var descricao = "Cancelada pela loja."
            + (string.IsNullOrWhiteSpace(motivo) ? "" : $" Motivo: {motivo.Trim()}")
            + (EstadoEncomenda.JaPaga(estado) ? " Reembolso simulado." : "")
            + " Stock reposto.";
        db.AcoesEncomenda.Add(await AcaoAsync(id, estado, EstadoEncomenda.Cancelada, descricao));
        await db.SaveChangesAsync();

        await transacao.CommitAsync();
        return null;
    }

    private static Task<string?> EstadoAtualAsync(ApplicationDbContext db, int id) => db.Encomendas
        .Where(e => e.Id == id)
        .Select(e => e.Estado)
        .FirstOrDefaultAsync();

    // Uma ação feita pelo funcionário com sessão iniciada: o Id, o nome e o perfil vêm da sessão.
    private async Task<AcaoEncomenda> AcaoAsync(int encomendaId, string anterior, string novo, string descricao)
    {
        var utilizador = (await autenticacao.GetAuthenticationStateAsync()).User;
        var conta = await userManager.GetUserAsync(utilizador);

        return new AcaoEncomenda
        {
            EncomendaId = encomendaId,
            EstadoAnterior = anterior,
            EstadoNovo = novo,
            Descricao = descricao,
            UtilizadorId = conta?.Id ?? "",
            NomeUtilizador = conta is null ? "" : $"{conta.Nome} {conta.Apelido}".Trim(),
            Perfil = utilizador.IsInRole("Admin") ? "Admin" : "Gestor"
        };
    }
}
