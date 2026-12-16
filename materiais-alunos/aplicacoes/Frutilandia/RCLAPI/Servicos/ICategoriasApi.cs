using RCLAPI.DTOs;

namespace RCLAPI.Servicos;

// O que as páginas podem pedir à API sobre categorias.
// A página pede a interface (@inject ICategoriasApi); não sabe que há HTTP por trás.
public interface ICategoriasApi
{
    // GET /api/categorias
    Task<ResultadoApi<List<CategoriaDto>>> ObterTodasAsync();

    // GET /api/categorias/{id}/produtos
    Task<ResultadoApi<List<ProdutoDto>>> ObterProdutosAsync(int categoriaId);
}
