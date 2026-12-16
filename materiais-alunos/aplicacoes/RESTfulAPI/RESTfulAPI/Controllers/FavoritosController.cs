using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RESTfulAPI.Autenticacao;
using RESTfulAPI.DTOs;
using RESTfulAPI.Services;

namespace RESTfulAPI.Controllers;

// Os endpoints de /api/favoritos (ficha 8, aula B): só para clientes.
// Nenhum endereço tem o id do utilizador: é sempre o do token (UtilizadorId, no ApiControllerBase).
// Um /api/favoritos/{utilizadorId} deixava qualquer pessoa ler os favoritos de outra.
/// <summary>Os favoritos de quem tem a sessão iniciada (só clientes).</summary>
[ApiController]
[Route("api/favoritos")]
[Authorize(Roles = Perfis.Cliente)]
public class FavoritosController(IFavoritoService service) : ApiControllerBase
{
    // GET /api/favoritos → 200 com os produtos.
    /// <summary>Os meus favoritos, os mais recentes primeiro.</summary>
    [HttpGet]
    public async Task<ActionResult<List<ProdutoDto>>> Obter() =>
        Ok(await service.ObterAsync(UtilizadorId));

    // PUT /api/favoritos/7 → 204. PUT e não POST: repetir dá o mesmo resultado (o produto fica favorito).
    /// <summary>Marca um produto como favorito.</summary>
    /// <param name="produtoId">O id do produto.</param>
    /// <response code="204">Marcado (ou já estava).</response>
    /// <response code="404">PRODUTO_NAO_ENCONTRADO.</response>
    [HttpPut("{produtoId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Adicionar(int produtoId)
    {
        var r = await service.AdicionarAsync(UtilizadorId, produtoId);
        if (!r.Sucesso) return Erro(r);
        return NoContent();
    }

    // DELETE /api/favoritos/7 → 204.
    /// <summary>Tira um produto dos favoritos.</summary>
    /// <param name="produtoId">O id do produto.</param>
    /// <response code="204">Tirado (ou não estava).</response>
    [HttpDelete("{produtoId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Remover(int produtoId)
    {
        await service.RemoverAsync(UtilizadorId, produtoId);
        return NoContent();
    }

    // POST /api/favoritos/sincronizar, com [3, 7, 12] → 200 com a lista completa.
    /// <summary>Junta aos meus favoritos os que estavam no dispositivo (antes de entrar).</summary>
    // O parâmetro chama-se dto, como nos outros controllers: o ErrosApi reconhece esse nome
    // quando o corpo vem vazio (JSON_INVALIDO, em português).
    /// <param name="dto">Os ids dos favoritos do dispositivo, por exemplo [3, 7, 12].</param>
    /// <response code="200">Os favoritos da conta, já com os do dispositivo.</response>
    [HttpPost("sincronizar")]
    public async Task<ActionResult<List<ProdutoDto>>> Sincronizar(List<int> dto) =>
        Ok(await service.SincronizarAsync(UtilizadorId, dto));
}
