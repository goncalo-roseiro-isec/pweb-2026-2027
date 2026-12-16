using RESTfulAPI.DTOs;

namespace RESTfulAPI.Services;

// O que o AuthController pode pedir: criar contas, abrir, renovar e fechar sessões,
// e ler e alterar a conta de quem tem a sessão aberta.
public interface IAuthService
{
    // POST /api/auth/registar: a conta criada; Invalido (palavra-passe fraca) ou Conflito (email repetido).
    Task<Resultado<ContaDto>> RegistarAsync(RegistarDto dto);

    // POST /api/auth/entrar: os tokens; NaoAutenticado (credenciais) ou Proibido (conta Pendente).
    Task<Resultado<SessaoDto>> EntrarAsync(EntrarDto dto);

    // POST /api/auth/renovar: um par de tokens novo; NaoAutenticado se o refresh token já não valer.
    Task<Resultado<SessaoDto>> RenovarAsync(string refreshToken);

    // POST /api/auth/sair: o refresh token deixa de valer. Nunca falha (sair duas vezes não é erro).
    Task SairAsync(string refreshToken);

    // GET /api/auth/me: a conta deste utilizador (o id vem do token), ou NaoEncontrado.
    Task<Resultado<ContaDto>> ObterContaAsync(string utilizadorId);

    // PUT /api/auth/me: altera os dados e a morada; NaoEncontrado se a conta já não existir.
    Task<Resultado> AtualizarContaAsync(string utilizadorId, AtualizarContaDto dto);
}
