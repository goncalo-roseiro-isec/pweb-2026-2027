namespace RCLAPI.Servicos;

// Como o ContaApi: com ISessaoUtilizador, cada pedido leva o token (e, se tiver expirado, é renovado).
public class CarrinhoApi(IHttpClientFactory fabrica, ISessaoUtilizador sessao) : ApiClienteBase(fabrica, sessao), ICarrinhoApi
{
    public Task<ResultadoApi<CarrinhoDetalhe>> ObterAsync() =>
        GetAsync<CarrinhoDetalhe>("api/carrinho");

    // O corpo é { "quantidade": 2 }.
    public async Task<ResultadoApi> DefinirAsync(int produtoId, int quantidade) =>
        await PutAsync<object>($"api/carrinho/{produtoId}", new { quantidade });

    public async Task<ResultadoApi> RemoverAsync(int produtoId) =>
        await DeleteAsync<object>($"api/carrinho/{produtoId}");

    // LinhaCarrinho(ProdutoId, Quantidade) vai em JSON como { "produtoId": 7, "quantidade": 2 }.
    public Task<ResultadoApi<CarrinhoDetalhe>> SincronizarAsync(List<LinhaCarrinho> linhas) =>
        PostAsync<CarrinhoDetalhe>("api/carrinho/sincronizar", linhas);
}
