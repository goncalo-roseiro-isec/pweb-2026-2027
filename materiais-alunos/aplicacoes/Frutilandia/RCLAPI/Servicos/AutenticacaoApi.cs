using RCLAPI.DTOs;

namespace RCLAPI.Servicos;

// Sem ISessaoUtilizador (como os serviços do catálogo): estes pedidos não levam token.
// E não podia levar: a sessão usa esta classe para renovar, e se esta classe usasse a sessão,
// cada uma precisava da outra para ser criada (uma dependência circular).
public class AutenticacaoApi(IHttpClientFactory fabrica) : ApiClienteBase(fabrica), IAutenticacaoApi
{
    public async Task<ResultadoApi> RegistarAsync(RegistarDto dados) =>
        await PostAsync<object>("api/auth/registar", dados);

    public Task<ResultadoApi<SessaoDto>> EntrarAsync(EntrarDto dados) =>
        PostAsync<SessaoDto>("api/auth/entrar", dados);

    // O corpo é { "refreshToken": "..." }: um objeto anónimo chega.
    public Task<ResultadoApi<SessaoDto>> RenovarAsync(string refreshToken) =>
        PostAsync<SessaoDto>("api/auth/renovar", new { refreshToken });

    public async Task<ResultadoApi> SairAsync(string refreshToken) =>
        await PostAsync<object>("api/auth/sair", new { refreshToken });
}
