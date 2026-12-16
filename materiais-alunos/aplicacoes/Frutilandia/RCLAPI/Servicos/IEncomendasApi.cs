using RCLAPI.DTOs;

namespace RCLAPI.Servicos;

// As encomendas do cliente com sessão iniciada (aula C). Todos os pedidos levam o token.
public interface IEncomendasApi
{
    Task<ResultadoApi<EncomendaDto>> CriarAsync(CriarEncomendaDto dados);
    Task<ResultadoApi<PaginaDto<EncomendaResumoDto>>> ListarAsync(FiltroEncomendas filtro);
    Task<ResultadoApi<EncomendaDto>> ObterAsync(int id);
    Task<ResultadoApi<EncomendaDto>> PagarAsync(int id);
    Task<ResultadoApi<EncomendaDto>> CancelarAsync(int id, string? motivo);
}
