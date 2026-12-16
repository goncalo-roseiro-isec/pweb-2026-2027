using Microsoft.EntityFrameworkCore;
using RESTfulAPI.Data;
using RESTfulAPI.Entities;

namespace RESTfulAPI.Repositories;

// O acesso à tabela Produtos: cumpre o IProdutoRepository.
// Diferença para os outros dois: os produtos vêm sempre com a categoria e o modo
// de entrega (Include), porque o ProdutoMapper.ToDto precisa dos nomes.
public class ProdutoRepository(AppDbContext context, ILogger<ProdutoRepository> logger) : IProdutoRepository
{
    // A lista, com filtros opcionais (null = sem esse filtro).
    public async Task<List<Produto>> GetAllAsync(int? categoriaId, bool? promocao, string? pesquisa)
    {
        // A consulta vai-se construindo; o SQL só é gerado e enviado no ToListAsync.
        // IQueryable: uma consulta ainda por executar, à qual se podem juntar mais condições.
        IQueryable<Produto> consulta = context.Produtos
            .AsNoTracking()
            .Include(p => p.categoria)      // JOIN com Categorias
            .Include(p => p.modoentrega);   // LEFT JOIN com ModosEntrega

        // Cada filtro que vier junta um WHERE à consulta.
        if (categoriaId is not null)
            consulta = consulta.Where(p => p.CategoriaId == categoriaId);

        if (promocao is not null)
            consulta = consulta.Where(p => p.Promocao == promocao);

        // Pesquisa no nome ou no detalhe: Contains passa a LIKE '%texto%' no SQL.
        // O "!" diz ao compilador que Nome e Detalhe não são null (são obrigatórios).
        if (!string.IsNullOrWhiteSpace(pesquisa))
            consulta = consulta.Where(p => p.Nome!.Contains(pesquisa) || p.Detalhe!.Contains(pesquisa));

        // Só aqui a consulta vai à base de dados.
        return await consulta.OrderBy(p => p.Nome).ToListAsync();
    }

    // Um produto, com a categoria e o modo. Com tracking: o PUT e o DELETE usam o objeto devolvido.
    public Task<Produto?> GetByIdAsync(int id) =>
        context.Produtos
            .Include(p => p.categoria)
            .Include(p => p.modoentrega)
            .FirstOrDefaultAsync(p => p.Id == id);

    // Nome repetido? excetoId: no PUT, o próprio produto não conta.
    public Task<bool> NomeExisteAsync(string nome, int? excetoId = null) =>
        context.Produtos.AnyAsync(p => p.Nome == nome.Trim() && p.Id != excetoId);

    // INSERT: marcar como novo e gravar. Depois disto, produto.Id já tem o id novo.
    public async Task<bool> AddAsync(Produto produto)
    {
        context.Produtos.Add(produto);
        return await GravarAsync();
    }

    // UPDATE: o objeto já está a ser seguido (veio do GetByIdAsync), basta gravar.
    public Task<bool> UpdateAsync(Produto produto) => GravarAsync();

    // DELETE: marcar para apagar e gravar.
    public async Task<bool> DeleteAsync(Produto produto)
    {
        context.Produtos.Remove(produto);
        return await GravarAsync();
    }

    // Grava as alterações; se a base de dados recusar (por exemplo, um CHECK do preço),
    // devolve false em vez de rebentar.
    private async Task<bool> GravarAsync()
    {
        try
        {
            await context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException ex)
        {
            // A exceção não sobe (o Service decide o que dizer à app), mas fica registada
            // no log, com o erro do SQL Server: sem isto, perdia-se a causa.
            logger.LogWarning(ex, "A base de dados recusou a gravação.");
            return false;
        }
    }
}
