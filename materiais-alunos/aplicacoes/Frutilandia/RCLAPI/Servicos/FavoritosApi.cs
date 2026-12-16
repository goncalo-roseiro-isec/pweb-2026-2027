using RCLAPI.DTOs;

namespace RCLAPI.Servicos;

// Como o ContaApi: com ISessaoUtilizador, cada pedido leva o token (e, se tiver expirado, é renovado).
public class FavoritosApi(IHttpClientFactory fabrica, ISessaoUtilizador sessao) : ApiClienteBase(fabrica, sessao), IFavoritosApi
{
    public Task<ResultadoApi<List<ProdutoDto>>> ObterAsync() =>
        GetAsync<List<ProdutoDto>>("api/favoritos");

    // PUT sem corpo: o produto vai no endereço.
    public async Task<ResultadoApi> AdicionarAsync(int produtoId) =>
        await PutAsync<object>($"api/favoritos/{produtoId}", null);

    public async Task<ResultadoApi> RemoverAsync(int produtoId) =>
        await DeleteAsync<object>($"api/favoritos/{produtoId}");

    public Task<ResultadoApi<List<ProdutoDto>>> SincronizarAsync(List<int> produtoIds) =>
        PostAsync<List<ProdutoDto>>("api/favoritos/sincronizar", produtoIds);
}
