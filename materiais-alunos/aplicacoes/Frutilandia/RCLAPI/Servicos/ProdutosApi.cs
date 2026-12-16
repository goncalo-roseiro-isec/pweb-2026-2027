using RCLAPI.DTOs;

namespace RCLAPI.Servicos;

public class ProdutosApi(IHttpClientFactory fabrica) : ApiClienteBase(fabrica), IProdutosApi
{
    public Task<ResultadoApi<List<ProdutoDto>>> ObterTodosAsync(bool? promocao = null, string? pesquisa = null)
    {
        // Só se põem no endereço os filtros que vierem.
        // Uri.EscapeDataString: "maçã" → "ma%C3%A7%C3%A3" (o endereço só aceita alguns caracteres).
        var filtros = new List<string>();
        if (promocao is not null)
            filtros.Add($"promocao={promocao.Value.ToString().ToLower()}");
        if (!string.IsNullOrWhiteSpace(pesquisa))
            filtros.Add($"pesquisa={Uri.EscapeDataString(pesquisa)}");

        var endereco = filtros.Count == 0 ? "api/produtos" : "api/produtos?" + string.Join("&", filtros);
        return GetAsync<List<ProdutoDto>>(endereco);
    }

    public Task<ResultadoApi<ProdutoDto>> ObterAsync(int id) =>
        GetAsync<ProdutoDto>($"api/produtos/{id}");
}
