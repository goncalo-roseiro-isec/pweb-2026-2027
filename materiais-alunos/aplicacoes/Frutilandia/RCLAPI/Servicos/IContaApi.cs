using RCLAPI.DTOs;

namespace RCLAPI.Servicos;

// "A minha conta" (B.9): GET e PUT /api/auth/me. Precisa de sessão: os pedidos levam o token.
public interface IContaApi
{
    Task<ResultadoApi<ContaDto>> ObterAsync();

    Task<ResultadoApi> AtualizarAsync(AtualizarContaDto dados);
}
