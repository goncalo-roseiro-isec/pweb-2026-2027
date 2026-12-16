using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RESTfulAPI.Autenticacao;
using RESTfulAPI.DTOs;
using RESTfulAPI.Services;

namespace RESTfulAPI.Controllers;

// Os endpoints de /api/carrinho (ficha 8, aula B): só para clientes, e sempre o carrinho do token.
/// <summary>O carrinho de quem tem a sessão iniciada (só clientes).</summary>
[ApiController]
[Route("api/carrinho")]
[Authorize(Roles = Perfis.Cliente)]
public class CarrinhoController(ICarrinhoService service) : ApiControllerBase
{
    // GET /api/carrinho → 200 com as linhas, o total e os avisos.
    /// <summary>O meu carrinho, com os preços e o stock atuais.</summary>
    /// <response code="200">O carrinho. Se alguma quantidade foi ajustada ao stock, vem explicado em "avisos".</response>
    [HttpGet]
    public async Task<ActionResult<CarrinhoDto>> Obter() =>
        Ok(await service.ObterAsync(UtilizadorId));

    // PUT /api/carrinho/7 com { "quantidade": 2 } → 204.
    /// <summary>Põe o produto no carrinho com esta quantidade (ou muda a que lá está).</summary>
    /// <param name="produtoId">O id do produto.</param>
    /// <param name="dto">A quantidade que deve ficar.</param>
    /// <response code="204">Feito.</response>
    /// <response code="400">DADOS_INVALIDOS: quantidade fora de 1 a 9999.</response>
    /// <response code="404">PRODUTO_NAO_ENCONTRADO.</response>
    /// <response code="409">STOCK_INSUFICIENTE ou PRODUTO_INDISPONIVEL.</response>
    [HttpPut("{produtoId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Definir(int produtoId, QuantidadeDto dto)
    {
        var r = await service.DefinirAsync(UtilizadorId, produtoId, dto.Quantidade);
        if (!r.Sucesso) return Erro(r);
        return NoContent();
    }

    // DELETE /api/carrinho/7 → 204.
    /// <summary>Tira um produto do carrinho.</summary>
    /// <param name="produtoId">O id do produto.</param>
    /// <response code="204">Tirado (ou não estava).</response>
    [HttpDelete("{produtoId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Remover(int produtoId)
    {
        await service.RemoverAsync(UtilizadorId, produtoId);
        return NoContent();
    }

    // POST /api/carrinho/sincronizar com [{ "produtoId": 7, "quantidade": 2 }] → 200 com o carrinho.
    /// <summary>Junta ao meu carrinho o que estava no dispositivo (as quantidades somam-se, até ao stock).</summary>
    /// <param name="dto">As linhas do carrinho do dispositivo.</param>
    /// <response code="200">O carrinho da conta; o que foi ajustado vem em "avisos".</response>
    /// <response code="400">DADOS_INVALIDOS.</response>
    [HttpPost("sincronizar")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CarrinhoDto>> Sincronizar(List<LinhaCarrinhoDto> dto) =>
        Ok(await service.SincronizarAsync(UtilizadorId, dto));
}
