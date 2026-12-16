using RESTfulAPI.Entities;

namespace RESTfulAPI.Repositories;

// O que se pode pedir à base de dados sobre produtos.
// Os produtos vêm sempre com a categoria e o modo de entrega (o Mapper precisa deles).
public interface IProdutoRepository
{
    // A lista de produtos, com filtros.
    // Os filtros são opcionais: null quer dizer "sem esse filtro".
    // Vêm do URL: GET /api/produtos?categoriaId=1&promocao=true&pesquisa=maçã
    Task<List<Produto>> GetAllAsync(int? categoriaId, bool? promocao, string? pesquisa);

    // Um produto, ou null se não existir.
    Task<Produto?> GetByIdAsync(int id);

    // Já há outro produto com este nome? excetoId: no PUT, ignora o próprio.
    Task<bool> NomeExisteAsync(string nome, int? excetoId = null);

    // Gravações: devolvem false se a base de dados recusar.
    Task<bool> AddAsync(Produto produto);
    Task<bool> UpdateAsync(Produto produto);
    Task<bool> DeleteAsync(Produto produto);
}
