using RCLAPI.DTOs;

namespace RCLAPI.Servicos;

// Os pedidos de /api/auth que abrem, renovam e fecham sessões.
// Nenhum leva token de acesso: para entrar ainda não há, e para renovar já expirou.
public interface IAutenticacaoApi
{
    // POST /api/auth/registar (B.9): cria a conta de cliente. Depois, o cliente entra.
    Task<ResultadoApi> RegistarAsync(RegistarDto dados);

    // POST /api/auth/entrar: os tokens e o utilizador.
    Task<ResultadoApi<SessaoDto>> EntrarAsync(EntrarDto dados);

    // POST /api/auth/renovar: um par novo (o refresh token enviado deixa de valer).
    Task<ResultadoApi<SessaoDto>> RenovarAsync(string refreshToken);

    // POST /api/auth/sair: o refresh token deixa de valer.
    Task<ResultadoApi> SairAsync(string refreshToken);
}
