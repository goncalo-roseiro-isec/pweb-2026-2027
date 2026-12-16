using RESTfulAPI.Entities;

namespace RESTfulAPI.Repositories;

// O que se pode pedir à base de dados sobre modos de entrega.
// Os mesmos métodos do ICategoriaRepository, para a entidade ModoEntrega.
public interface IModoEntregaRepository
{
    // Todos os modos de entrega, por nome.
    Task<List<ModoEntrega>> GetAllAsync();

    // Um modo de entrega, ou null se não existir.
    Task<ModoEntrega?> GetByIdAsync(int id);

    // Existe um modo com este id? (o ProdutoService usa-o antes de gravar um produto)
    Task<bool> ExisteAsync(int id);

    // Já há outro modo com este nome? excetoId: no PUT, ignora o próprio.
    Task<bool> NomeExisteAsync(string nome, int? excetoId = null);

    // Há produtos com este modo de entrega? (se houver, não se pode apagar)
    Task<bool> TemProdutosAsync(int id);

    // Gravações: devolvem false se a base de dados recusar.
    Task<bool> AddAsync(ModoEntrega modo);
    Task<bool> UpdateAsync(ModoEntrega modo);
    Task<bool> DeleteAsync(ModoEntrega modo);
}
