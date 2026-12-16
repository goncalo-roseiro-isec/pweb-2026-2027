using RCLAPI.DTOs;

namespace RCLAPI.Servicos;

// Os favoritos guardados na conta (B.10): /api/favoritos. Precisa de sessão (o token diz de quem são).
public interface IFavoritosApi
{
    Task<ResultadoApi<List<ProdutoDto>>> ObterAsync();

    Task<ResultadoApi> AdicionarAsync(int produtoId);

    Task<ResultadoApi> RemoverAsync(int produtoId);

    // Junta os favoritos do dispositivo aos da conta e devolve a lista completa.
    Task<ResultadoApi<List<ProdutoDto>>> SincronizarAsync(List<int> produtoIds);
}
