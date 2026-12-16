using RCLAPI.DTOs;

namespace RCLAPI.Servicos;

// Igual ao CarrinhoApi: recebe a sessão, e o ApiClienteBase junta o token e renova-o se for preciso.
public class EncomendasApi(IHttpClientFactory fabrica, ISessaoUtilizador sessao) : ApiClienteBase(fabrica, sessao), IEncomendasApi
{
    public Task<ResultadoApi<EncomendaDto>> CriarAsync(CriarEncomendaDto dados) =>
        PostAsync<EncomendaDto>("api/encomendas", dados);

    public Task<ResultadoApi<PaginaDto<EncomendaResumoDto>>> ListarAsync(FiltroEncomendas filtro) =>
        GetAsync<PaginaDto<EncomendaResumoDto>>("api/encomendas" + filtro.ParaEndereco());

    public Task<ResultadoApi<EncomendaDto>> ObterAsync(int id) =>
        GetAsync<EncomendaDto>($"api/encomendas/{id}");

    public Task<ResultadoApi<EncomendaDto>> PagarAsync(int id) =>
        PostAsync<EncomendaDto>($"api/encomendas/{id}/pagar", null);

    public Task<ResultadoApi<EncomendaDto>> CancelarAsync(int id, string? motivo) =>
        PostAsync<EncomendaDto>($"api/encomendas/{id}/cancelar", new { motivo });
}
