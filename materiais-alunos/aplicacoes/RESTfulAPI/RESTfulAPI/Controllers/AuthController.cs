using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RESTfulAPI.Autenticacao;
using RESTfulAPI.DTOs;
using RESTfulAPI.Services;

namespace RESTfulAPI.Controllers;

// Os endpoints de /api/auth: contas e sessões (ficha 8, aula B).
// O mesmo desenho dos outros controllers: cada método chama UM método do Service.
// [AllowAnonymous] em quase todos: para entrar, ainda não há token.
/// <summary>Contas e sessões: registar, entrar, renovar, sair e a minha conta.</summary>
[ApiController]
[Route("api/auth")]
public class AuthController(IAuthService service, ChavesJwt chaves) : ApiControllerBase
{
    // POST /api/auth/registar → 201 com a conta, 400 ou 409.
    /// <summary>Cria uma conta de cliente (role Cliente, estado Activo).</summary>
    /// <response code="201">A conta criada. Para usar a loja, é preciso entrar a seguir.</response>
    /// <response code="400">DADOS_INVALIDOS (um campo, em "errors") ou PASSWORD_FRACA.</response>
    /// <response code="409">EMAIL_REPETIDO.</response>
    [HttpPost("registar")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ContaDto>> Registar(RegistarDto dto)
    {
        var r = await service.RegistarAsync(dto);
        if (!r.Sucesso) return Erro(r);
        // 201 Created, com Location: /api/auth/me (onde a conta se lê, depois de entrar).
        return CreatedAtAction(nameof(ObterConta), null, r.Valor);
    }

    // POST /api/auth/entrar → 200 com os tokens, 401 ou 403.
    /// <summary>Entra: troca o email e a palavra-passe por um token de acesso e um refresh token.</summary>
    /// <response code="200">Os tokens (copie o tokenAcesso para o botão Authorize) e o utilizador.</response>
    /// <response code="401">CREDENCIAIS_INVALIDAS.</response>
    /// <response code="403">CONTA_PENDENTE: a conta ainda não foi aprovada.</response>
    [HttpPost("entrar")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<SessaoDto>> Entrar(EntrarDto dto)
    {
        var r = await service.EntrarAsync(dto);
        if (!r.Sucesso) return Erro(r);
        return Ok(r.Valor);
    }

    // POST /api/auth/renovar → 200 com um par novo, ou 401.
    /// <summary>Renova: troca o refresh token por um par de tokens novo. O refresh token enviado deixa de valer.</summary>
    /// <response code="200">Os tokens novos.</response>
    /// <response code="401">SESSAO_EXPIRADA: o refresh token já não vale (é preciso entrar outra vez).</response>
    /// <response code="403">CONTA_PENDENTE: a conta foi suspensa.</response>
    [HttpPost("renovar")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<SessaoDto>> Renovar(RefreshTokenDto dto)
    {
        var r = await service.RenovarAsync(dto.RefreshToken);
        if (!r.Sucesso) return Erro(r);
        return Ok(r.Valor);
    }

    // POST /api/auth/sair → 204, sempre.
    /// <summary>Sai: o refresh token deixa de valer (a sessão já não se pode renovar).</summary>
    /// <response code="204">Feito (também se o refresh token já não existia).</response>
    [HttpPost("sair")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Sair(RefreshTokenDto dto)
    {
        await service.SairAsync(dto.RefreshToken);
        return NoContent();
    }

    // GET /api/auth/me → 200 com a conta de quem fez o pedido.
    // [Authorize] sem roles: basta um token válido, de qualquer utilizador.
    // "me" quer dizer "eu": o id vem do token (UtilizadorId), nunca do endereço.
    /// <summary>A minha conta: os dados e a morada de quem fez o pedido.</summary>
    /// <response code="200">A conta.</response>
    /// <response code="404">CONTA_NAO_ENCONTRADA.</response>
    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ContaDto>> ObterConta()
    {
        var r = await service.ObterContaAsync(UtilizadorId);
        if (!r.Sucesso) return Erro(r);
        return Ok(r.Valor);
    }

    // PUT /api/auth/me → 204.
    /// <summary>Altera a minha conta: nome, apelido, telemóvel, NIF e morada.</summary>
    /// <response code="204">Alterada (sem body).</response>
    /// <response code="400">DADOS_INVALIDOS.</response>
    /// <response code="404">CONTA_NAO_ENCONTRADA.</response>
    [HttpPut("me")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AtualizarConta(AtualizarContaDto dto)
    {
        var r = await service.AtualizarContaAsync(UtilizadorId, dto);
        if (!r.Sucesso) return Erro(r);
        return NoContent();
    }

    // GET /api/auth/chave-publica → a chave pública, em texto (formato PEM).
    // Pode ser pública: com ela só se VERIFICA uma assinatura. Para experimentar no jwt.io:
    // colar o token, escolher RS256 e colar esta chave na caixa "Verify signature".
    /// <summary>A chave pública que verifica as assinaturas dos tokens (para o jwt.io).</summary>
    /// <response code="200">A chave, em PEM ("-----BEGIN PUBLIC KEY-----...").</response>
    [HttpGet("chave-publica")]
    [AllowAnonymous]
    [Produces("text/plain")]
    public ContentResult ChavePublica() => Content(chaves.PublicaPem, "text/plain");
}
