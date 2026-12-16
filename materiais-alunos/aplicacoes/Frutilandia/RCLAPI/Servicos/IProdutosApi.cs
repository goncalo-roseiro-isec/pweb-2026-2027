using RCLAPI.DTOs;

namespace RCLAPI.Servicos;

// O que as páginas podem pedir à API sobre produtos.
public interface IProdutosApi
{
    // GET /api/produtos (com filtros opcionais: ?promocao=true&pesquisa=kiwi)
    Task<ResultadoApi<List<ProdutoDto>>> ObterTodosAsync(bool? promocao = null, string? pesquisa = null);

    // GET /api/produtos/{id}
    Task<ResultadoApi<ProdutoDto>> ObterAsync(int id);
}
