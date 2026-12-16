using Microsoft.EntityFrameworkCore;
using RESTfulAPI.Data;
using RESTfulAPI.Entities;

namespace RESTfulAPI.Repositories;

// O acesso à tabela ModosEntrega: cumpre o IModoEntregaRepository.
// O mesmo desenho do CategoriaRepository; o AppDbContext chega pelo construtor primário.
public class ModoEntregaRepository(AppDbContext context, ILogger<ModoEntregaRepository> logger) : IModoEntregaRepository
{
    // Listagem só para ler: AsNoTracking, ordenada por nome.
    public Task<List<ModoEntrega>> GetAllAsync() =>
        context.ModosEntrega.AsNoTracking().OrderBy(m => m.Nome).ToListAsync();

    // Com tracking, porque o PUT e o DELETE alteram ou apagam o objeto devolvido.
    public Task<ModoEntrega?> GetByIdAsync(int id) =>
        context.ModosEntrega.FirstOrDefaultAsync(m => m.Id == id);

    // Só pergunta se existe (SELECT ... EXISTS).
    public Task<bool> ExisteAsync(int id) =>
        context.ModosEntrega.AnyAsync(m => m.Id == id);

    // Nome repetido? excetoId: no PUT, o próprio não conta.
    public Task<bool> NomeExisteAsync(string nome, int? excetoId = null) =>
        context.ModosEntrega.AnyAsync(m => m.Nome == nome.Trim() && m.Id != excetoId);

    // Há produtos com este modo? Pergunta-se à tabela Produtos.
    public Task<bool> TemProdutosAsync(int id) =>
        context.Produtos.AnyAsync(p => p.ModoEntregaId == id);

    // INSERT: marcar como novo e gravar.
    public async Task<bool> AddAsync(ModoEntrega modo)
    {
        context.ModosEntrega.Add(modo);
        return await GravarAsync();
    }

    // UPDATE: o objeto já está a ser seguido, basta gravar.
    public Task<bool> UpdateAsync(ModoEntrega modo) => GravarAsync();

    // DELETE: marcar para apagar e gravar.
    public async Task<bool> DeleteAsync(ModoEntrega modo)
    {
        context.ModosEntrega.Remove(modo);
        return await GravarAsync();
    }

    // Grava as alterações; se a base de dados recusar, devolve false em vez de rebentar.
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
