using System.Text.Json;
using Microsoft.JSInterop;

namespace RCLAPI.Servicos;

// A implementação, com JavaScript interop: o C# chama as funções do browser
// localStorage.getItem / setItem / removeItem. O localStorage só guarda texto,
// por isso os valores são convertidos em JSON.
// (Na Web isto exige que a página já esteja ligada ao browser: é por isso que
// desligámos o prerender na A.1.)
public class ArmazenamentoLocal(IJSRuntime js) : IArmazenamentoLocal
{
    public async Task<T?> LerAsync<T>(string chave)
    {
        try
        {
            var json = await js.InvokeAsync<string?>("localStorage.getItem", chave);
            return string.IsNullOrEmpty(json) ? default : JsonSerializer.Deserialize<T>(json);
        }
        catch (Exception)
        {
            // Texto estragado ou localStorage indisponível: começa do zero, em vez de rebentar.
            return default;
        }
    }

    public async Task GuardarAsync<T>(string chave, T valor) =>
        await js.InvokeVoidAsync("localStorage.setItem", chave, JsonSerializer.Serialize(valor));

    public async Task ApagarAsync(string chave) =>
        await js.InvokeVoidAsync("localStorage.removeItem", chave);
}
