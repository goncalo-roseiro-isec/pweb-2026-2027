using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RESTfulAPI.Autenticacao;
using RESTfulAPI.DTOs;
using RESTfulAPI.Services;

namespace RESTfulAPI.Controllers;

// As encomendas de quem tem sessão iniciada (aula C).
// [Authorize(Roles = Cliente)] na classe: todos os endpoints pedem um token de um Cliente.
//   sem token → 401; token de Admin ou Gestor → 403 (os funcionários tratam as encomendas
//   na Gestão de Loja, não aqui). No Swagger, cada endpoint aparece com o cadeado.
// O cliente vem SEMPRE do token (UtilizadorId), nunca do endereço: pedir a encomenda de outro
// cliente dá 404, como se não existisse (não se confirma sequer que existe).
[ApiController]
[Route("api/encomendas")]
[Authorize(Roles = Perfis.Cliente)]
public class EncomendasController(IEncomendaService service) : ApiControllerBase
{
    // O nome de quem faz o pedido (claim "name" do token), para o histórico.
    private string NomeUtilizador => User.FindFirst(NomesClaims.Nome)?.Value ?? "";

    /// <summary>Cria uma encomenda com o carrinho inteiro do cliente.</summary>
    /// <remarks>Os produtos, as quantidades e os preços vêm da API (carrinho e tabela Produtos), não do pedido.
    /// Se faltar stock, a linha fica com o que havia (QuantidadeConfirmada).</remarks>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<EncomendaDto>> Criar(CriarEncomendaDto dto)
    {
        var r = await service.CriarAsync(UtilizadorId, NomeUtilizador, dto);
        if (!r.Sucesso) return Erro(r);
        return CreatedAtAction(nameof(Obter), new { id = r.Valor!.Id }, r.Valor);
    }

    /// <summary>As encomendas do cliente: filtros, ordenação e paginação no endereço.</summary>
    /// <remarks>Exemplo: /api/encomendas?estado=Paga&amp;ordem=antigas&amp;pagina=2&amp;porPagina=5</remarks>
    [HttpGet]
    public async Task<ActionResult<PaginaDto<EncomendaResumoDto>>> Listar([FromQuery] FiltroEncomendasDto filtro) =>
        Ok(await service.ListarAsync(UtilizadorId, filtro));

    /// <summary>Uma encomenda do cliente, com as linhas, as moradas e o histórico.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EncomendaDto>> Obter(int id)
    {
        var r = await service.ObterAsync(UtilizadorId, id);
        if (!r.Sucesso) return Erro(r);
        return Ok(r.Valor);
    }

    /// <summary>Pagamento simulado (demora 2 segundos): a encomenda fica à espera da confirmação da loja.</summary>
    [HttpPost("{id:int}/pagar")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<EncomendaDto>> Pagar(int id)
    {
        var r = await service.PagarAsync(UtilizadorId, NomeUtilizador, id);
        if (!r.Sucesso) return Erro(r);
        return Ok(r.Valor);
    }

    /// <summary>Cancela a encomenda (só até estar paga) e repõe o stock.</summary>
    [HttpPost("{id:int}/cancelar")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<EncomendaDto>> Cancelar(int id, CancelarEncomendaDto dto)
    {
        var r = await service.CancelarAsync(UtilizadorId, NomeUtilizador, id, dto.Motivo);
        if (!r.Sucesso) return Erro(r);
        return Ok(r.Valor);
    }
}
