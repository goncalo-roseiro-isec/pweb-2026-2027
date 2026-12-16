using RCLAPI.DTOs;

namespace RCLAPI.Servicos;

// Com ISessaoUtilizador: o ApiClienteBase junta o token e, se ele tiver expirado, renova-o sozinho.
// Esta classe não tem uma linha sobre tokens: é por isso que a renovação está no ApiClienteBase.
public class ContaApi(IHttpClientFactory fabrica, ISessaoUtilizador sessao) : ApiClienteBase(fabrica, sessao), IContaApi
{
    public Task<ResultadoApi<ContaDto>> ObterAsync() =>
        GetAsync<ContaDto>("api/auth/me");

    public async Task<ResultadoApi> AtualizarAsync(AtualizarContaDto dados) =>
        await PutAsync<object>("api/auth/me", dados);
}
