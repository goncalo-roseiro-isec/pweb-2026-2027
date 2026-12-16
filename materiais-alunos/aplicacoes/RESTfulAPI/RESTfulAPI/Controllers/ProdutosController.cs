using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RESTfulAPI.Autenticacao;
using RESTfulAPI.DTOs;
using RESTfulAPI.Services;

namespace RESTfulAPI.Controllers;

// Os endpoints de /api/produtos.
// O mesmo desenho dos outros controllers: cada método chama UM método do Service
// e escolhe o status code. Não tem regras de negócio nem acesso à base de dados.
/// <summary>Os produtos da loja.</summary>
[ApiController]
[Route("api/produtos")]
// Ficha 8 (aula B): a classe inteira só para funcionários (Admin ou Gestor): POST, PUT e DELETE.
// Os GET abrem uma exceção com [AllowAnonymous]: o catálogo é público, qualquer visitante o vê.
// Assim, um método novo que alguém acrescente fica fechado por omissão, até se decidir o contrário.
[Authorize(Roles = Perfis.Funcionarios)]
public class ProdutosController(IProdutoService service) : ApiControllerBase
{
    // GET /api/produtos?categoriaId=1&promocao=true&pesquisa=laranja
    // Os três filtros vêm da query string e são opcionais.
    // [FromQuery]: o valor vem do que está depois do "?" no URL; se não vier, fica null.
    /// <summary>Lista os produtos, pelo nome, com filtros opcionais.</summary>
    /// <param name="categoriaId">Só os desta categoria.</param>
    /// <param name="promocao">true: só os que estão em promoção.</param>
    /// <param name="pesquisa">Texto a procurar no nome ou no detalhe.</param>
    /// <response code="200">A lista (pode vir vazia).</response>
    /// <response code="400">DADOS_INVALIDOS: um filtro com um valor que não serve (por exemplo categoriaId=abc).</response>
    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<List<ProdutoDto>>> GetAll(
        [FromQuery] int? categoriaId,
        [FromQuery] bool? promocao,
        [FromQuery] string? pesquisa)
    {
        return Ok(await service.GetAllAsync(categoriaId, promocao, pesquisa));
    }

    // GET /api/produtos/7 → 200 com o produto (e a categoria aninhada), ou 404.
    /// <summary>Um produto, pelo id, com a categoria e o modo de entrega.</summary>
    /// <param name="id">O id do produto.</param>
    /// <response code="200">O produto.</response>
    /// <response code="404">PRODUTO_NAO_ENCONTRADO.</response>
    [HttpGet("{id:int}")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProdutoDto>> GetById(int id)
    {
        var r = await service.GetByIdAsync(id);
        if (!r.Sucesso) return Erro(r);
        return Ok(r.Valor);
    }

    // POST /api/produtos → 201 + Location, 400 (validação ou categoria inexistente) ou 409.
    // Se o JSON tiver erros de validação, o [ApiController] responde 400 e este método nem corre.
    /// <summary>Cria um produto, com a imagem em Base64 (ou null).</summary>
    /// <param name="dto">O produto novo (sem id).</param>
    /// <response code="201">O produto criado; o header Location diz onde.</response>
    /// <response code="400">DADOS_INVALIDOS, JSON_INVALIDO, CATEGORIA_INEXISTENTE, MODO_ENTREGA_INEXISTENTE ou IMAGEM_...</response>
    /// <response code="409">PRODUTO_NOME_REPETIDO.</response>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ProdutoDto>> Create(CriarProdutoDto dto)
    {
        var r = await service.CreateAsync(dto);
        if (!r.Sucesso) return Erro(r);
        // 201 Created, header Location: /api/produtos/{id}, e o produto criado no body.
        return CreatedAtAction(nameof(GetById), new { id = r.Valor!.Id }, r.Valor);
    }

    // PUT /api/produtos/7 → 204, 400, 404 ou 409.
    /// <summary>Altera um produto: manda-se o produto inteiro (null na imagem tira-a).</summary>
    /// <param name="id">O id do produto.</param>
    /// <param name="dto">Os novos valores.</param>
    /// <response code="204">Alterado (sem body).</response>
    /// <response code="400">DADOS_INVALIDOS, JSON_INVALIDO, CATEGORIA_INEXISTENTE, MODO_ENTREGA_INEXISTENTE ou IMAGEM_...</response>
    /// <response code="404">PRODUTO_NAO_ENCONTRADO.</response>
    /// <response code="409">PRODUTO_NOME_REPETIDO.</response>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(int id, AtualizarProdutoDto dto)
    {
        var r = await service.UpdateAsync(id, dto);
        if (!r.Sucesso) return Erro(r);
        return NoContent();
    }

    // DELETE /api/produtos/7 → 204, ou 404 se não existir.
    /// <summary>Apaga um produto.</summary>
    /// <param name="id">O id do produto.</param>
    /// <response code="204">Apagado (sem body).</response>
    /// <response code="404">PRODUTO_NAO_ENCONTRADO.</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var r = await service.DeleteAsync(id);
        if (!r.Sucesso) return Erro(r);
        return NoContent();
    }
}
