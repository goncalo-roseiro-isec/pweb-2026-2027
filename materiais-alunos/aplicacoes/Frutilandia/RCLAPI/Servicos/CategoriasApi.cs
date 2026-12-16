using RCLAPI.DTOs;

namespace RCLAPI.Servicos;

// A implementação: cada método é um pedido à API, feito pela ApiClienteBase.
public class CategoriasApi(IHttpClientFactory fabrica) : ApiClienteBase(fabrica), ICategoriasApi
{
    public Task<ResultadoApi<List<CategoriaDto>>> ObterTodasAsync() =>
        GetAsync<List<CategoriaDto>>("api/categorias");

    public Task<ResultadoApi<List<ProdutoDto>>> ObterProdutosAsync(int categoriaId) =>
        GetAsync<List<ProdutoDto>>($"api/categorias/{categoriaId}/produtos");
}
