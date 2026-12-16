using Microsoft.EntityFrameworkCore;
using RESTfulAPI.Data;
using RESTfulAPI.DTOs;
using RESTfulAPI.Entities;
using RESTfulAPI.Erros;
using RESTfulAPI.Mappers;

namespace RESTfulAPI.Services;

// Os favoritos de um cliente, na tabela Favoritos (aula A, migration FavoritosCarrinhoEncomendas).
// Aqui o Service fala diretamente com o AppDbContext, como o AuthService: são consultas
// pequenas, usadas só por este Service, e um Repository só repetiria cada uma delas.
public class FavoritoService(AppDbContext db) : IFavoritoService
{
    public async Task<List<ProdutoDto>> ObterAsync(string utilizadorId)
    {
        // Os favoritos deste utilizador, com o produto, a categoria e o modo de entrega (para o ProdutoDto).
        var favoritos = await db.Favoritos.AsNoTracking()
            .Where(f => f.UtilizadorId == utilizadorId)
            .OrderByDescending(f => f.DataAdicao)
            .Include(f => f.produto).ThenInclude(p => p.categoria)
            .Include(f => f.produto).ThenInclude(p => p.modoentrega)
            .ToListAsync();

        return favoritos.Select(f => f.produto.ToDto()).ToList();
    }

    public async Task<Resultado> AdicionarAsync(string utilizadorId, int produtoId)
    {
        if (!await db.Produtos.AnyAsync(p => p.Id == produtoId))
            return Resultado.NaoEncontrado(CodigosErro.ProdutoNaoEncontrado, $"O produto {produtoId} não existe.");

        // Já é favorito: não há nada a fazer (PUT pode repetir-se sem mudar o resultado).
        if (await db.Favoritos.AnyAsync(f => f.UtilizadorId == utilizadorId && f.ProdutoId == produtoId))
            return Resultado.Ok();

        db.Favoritos.Add(new Favorito { UtilizadorId = utilizadorId, ProdutoId = produtoId });
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            // Dois pedidos iguais ao mesmo tempo: o segundo bate na chave (UtilizadorId, ProdutoId).
            // O produto ficou favorito na mesma.
        }
        return Resultado.Ok();
    }

    // ExecuteDeleteAsync: um DELETE direto na base de dados, sem ler a linha primeiro.
    public async Task RemoverAsync(string utilizadorId, int produtoId) =>
        await db.Favoritos.Where(f => f.UtilizadorId == utilizadorId && f.ProdutoId == produtoId).ExecuteDeleteAsync();

    public async Task<List<ProdutoDto>> SincronizarAsync(string utilizadorId, List<int> produtoIds)
    {
        // Os que já estão na conta, e os que existem na loja (um produto pode ter sido apagado).
        var naConta = await db.Favoritos.Where(f => f.UtilizadorId == utilizadorId).Select(f => f.ProdutoId).ToListAsync();
        var existem = await db.Produtos.Where(p => produtoIds.Contains(p.Id)).Select(p => p.Id).ToListAsync();

        // União: os do dispositivo que existem e ainda não estão na conta.
        foreach (var id in existem.Except(naConta))
            db.Favoritos.Add(new Favorito { UtilizadorId = utilizadorId, ProdutoId = id });

        await db.SaveChangesAsync();
        return await ObterAsync(utilizadorId);
    }
}
