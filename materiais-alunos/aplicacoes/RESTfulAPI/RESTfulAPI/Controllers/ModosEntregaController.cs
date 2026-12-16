using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RESTfulAPI.Autenticacao;
using RESTfulAPI.DTOs;
using RESTfulAPI.Services;

namespace RESTfulAPI.Controllers;

// Os endpoints de /api/modos-entrega (minúsculas e hífen: boa prática nos URLs).
// O mesmo desenho do CategoriasController: cada método chama um método do Service
// e escolhe o status code (Ok 200, CreatedAtAction 201, NoContent 204, ou Erro).
/// <summary>Os modos de entrega (Kg, Lt, Uni...).</summary>
[ApiController]
[Route("api/modos-entrega")]
// Ficha 8 (aula B): a classe inteira só para funcionários (Admin ou Gestor): POST, PUT e DELETE.
// Os GET abrem uma exceção com [AllowAnonymous]: o catálogo é público, qualquer visitante o vê.
// Assim, um método novo que alguém acrescente fica fechado por omissão, até se decidir o contrário.
[Authorize(Roles = Perfis.Funcionarios)]
public class ModosEntregaController(IModoEntregaService service) : ApiControllerBase
{
    // GET /api/modos-entrega → 200 com a lista.
    /// <summary>Lista todos os modos de entrega, pelo nome.</summary>
    /// <response code="200">A lista (pode vir vazia).</response>
    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<List<ModoEntregaDto>>> GetAll()
    {
        return Ok(await service.GetAllAsync());
    }

    // GET /api/modos-entrega/2 → 200 com o modo, ou 404.
    /// <summary>Um modo de entrega, pelo id.</summary>
    /// <param name="id">O id do modo de entrega.</param>
    /// <response code="200">O modo de entrega.</response>
    /// <response code="404">MODO_ENTREGA_NAO_ENCONTRADO.</response>
    [HttpGet("{id:int}")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ModoEntregaDto>> GetById(int id)
    {
        var r = await service.GetByIdAsync(id);
        if (!r.Sucesso) return Erro(r);
        return Ok(r.Valor);
    }

    // POST /api/modos-entrega → 201 com o header Location, 400 ou 409.
    /// <summary>Cria um modo de entrega.</summary>
    /// <param name="dto">O modo novo (sem id).</param>
    /// <response code="201">O modo criado; o header Location diz onde.</response>
    /// <response code="400">DADOS_INVALIDOS ou JSON_INVALIDO.</response>
    /// <response code="409">MODO_ENTREGA_NOME_REPETIDO.</response>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ModoEntregaDto>> Create(CriarModoEntregaDto dto)
    {
        var r = await service.CreateAsync(dto);
        if (!r.Sucesso) return Erro(r);
        // nameof(GetById): o nome do método que lê um modo, para montar o Location.
        return CreatedAtAction(nameof(GetById), new { id = r.Valor!.Id }, r.Valor);
    }

    // PUT /api/modos-entrega/2 → 204, 400, 404 ou 409.
    /// <summary>Altera um modo de entrega: manda-se o modo inteiro.</summary>
    /// <param name="id">O id do modo de entrega.</param>
    /// <param name="dto">Os novos valores.</param>
    /// <response code="204">Alterado (sem body).</response>
    /// <response code="400">DADOS_INVALIDOS ou JSON_INVALIDO.</response>
    /// <response code="404">MODO_ENTREGA_NAO_ENCONTRADO.</response>
    /// <response code="409">MODO_ENTREGA_NOME_REPETIDO.</response>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(int id, AtualizarModoEntregaDto dto)
    {
        var r = await service.UpdateAsync(id, dto);
        if (!r.Sucesso) return Erro(r);
        return NoContent();
    }

    // DELETE /api/modos-entrega/2 → 204, 404, ou 409 se estiver a ser usado por produtos.
    /// <summary>Apaga um modo de entrega, se nenhum produto o usar.</summary>
    /// <param name="id">O id do modo de entrega.</param>
    /// <response code="204">Apagado (sem body).</response>
    /// <response code="404">MODO_ENTREGA_NAO_ENCONTRADO.</response>
    /// <response code="409">MODO_ENTREGA_EM_USO.</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id)
    {
        var r = await service.DeleteAsync(id);
        if (!r.Sucesso) return Erro(r);
        return NoContent();
    }
}
