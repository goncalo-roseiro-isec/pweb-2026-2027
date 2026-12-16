using RESTfulAPI.DTOs;

namespace RESTfulAPI.Services;

// Os favoritos de um cliente. Todos os métodos recebem o id do utilizador, que o controller
// tira do token: nunca vem do pedido.
public interface IFavoritoService
{
    // GET /api/favoritos: os produtos favoritos, os mais recentes primeiro.
    Task<List<ProdutoDto>> ObterAsync(string utilizadorId);

    // PUT /api/favoritos/{produtoId}: marca. Marcar duas vezes não é erro. NaoEncontrado se o produto não existir.
    Task<Resultado> AdicionarAsync(string utilizadorId, int produtoId);

    // DELETE /api/favoritos/{produtoId}: desmarca. Desmarcar o que não estava marcado não é erro.
    Task RemoverAsync(string utilizadorId, int produtoId);

    // POST /api/favoritos/sincronizar: junta os favoritos do dispositivo aos da conta (união)
    // e devolve a lista completa.
    Task<List<ProdutoDto>> SincronizarAsync(string utilizadorId, List<int> produtoIds);
}
