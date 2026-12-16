using RESTfulAPI.DTOs;

namespace RESTfulAPI.Services;

// O que os controllers podem pedir sobre produtos. Recebe e devolve DTOs.
public interface IProdutoService
{
    // GET /api/produtos?categoriaId=&promocao=&pesquisa=: a lista, com os filtros que vierem.
    Task<List<ProdutoDto>> GetAllAsync(int? categoriaId, bool? promocao, string? pesquisa);

    // GET /api/produtos/{id}: o produto, ou NaoEncontrado.
    Task<Resultado<ProdutoDto>> GetByIdAsync(int id);

    // POST /api/produtos: o produto criado; Invalido (categoria ou modo inexistente, imagem) ou Conflito.
    Task<Resultado<ProdutoDto>> CreateAsync(CriarProdutoDto dto);

    // PUT /api/produtos/{id}: NaoEncontrado, Invalido ou Conflito se falhar.
    Task<Resultado> UpdateAsync(int id, AtualizarProdutoDto dto);

    // DELETE /api/produtos/{id}: NaoEncontrado se falhar.
    Task<Resultado> DeleteAsync(int id);
}
