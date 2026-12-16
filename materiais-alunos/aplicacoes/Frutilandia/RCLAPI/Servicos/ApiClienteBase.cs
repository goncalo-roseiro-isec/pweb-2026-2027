using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace RCLAPI.Servicos;

// A base de todos os serviços que falam com a RESTfulAPI (CategoriasApi, ProdutosApi, ...).
// Faz o pedido, e transforma QUALQUER resposta num ResultadoApi:
//   2xx                → Ok, com os dados lidos do JSON;
//   4xx/5xx            → Falha, com o "codigo" e o "detail" do ProblemDetails da API (ficha 6);
//   sem ligação        → Falha SEM_LIGACAO;
//   demorou demasiado  → Falha SEM_RESPOSTA.
// Assim, nenhuma exceção chega às páginas.
// abstract: não se usa sozinha; os serviços herdam dela.
//
// Ficha 8 (aula B): os serviços que precisam de sessão (favoritos e carrinho da conta, perfil)
// passam também a ISessaoUtilizador. Com ela, esta classe:
//   1. junta o token a cada pedido: "Authorization: Bearer eyJ...";
//   2. se a API responder 401 (o token expirou), pede um par novo à sessão e repete o pedido, UMA vez;
//   3. se não for possível renovar, devolve "A sessão terminou. Entra outra vez."
// Os serviços do catálogo (categorias, produtos) não passam a sessão: o catálogo é público.
// (ISessaoUtilizador? sessao = null): o "= null" deixa os serviços sem sessão como estavam.
public abstract class ApiClienteBase(IHttpClientFactory fabrica, ISessaoUtilizador? sessao = null)
{
    // GET: devolve os dados (T) lidos do JSON da resposta.
    protected Task<ResultadoApi<T>> GetAsync<T>(string endereco) =>
        EnviarAsync<T>(() => new HttpRequestMessage(HttpMethod.Get, endereco));

    // POST, PUT e DELETE (aula B). O corpo, se houver, vai em JSON.
    // JsonContent.Create: converte o objeto em JSON, com as regras da Web ("Quantidade" → "quantidade").
    protected Task<ResultadoApi<T>> PostAsync<T>(string endereco, object? corpo) =>
        EnviarAsync<T>(() => new HttpRequestMessage(HttpMethod.Post, endereco) { Content = JsonContent.Create(corpo) });

    protected Task<ResultadoApi<T>> PutAsync<T>(string endereco, object? corpo) =>
        EnviarAsync<T>(() => new HttpRequestMessage(HttpMethod.Put, endereco) { Content = JsonContent.Create(corpo) });

    protected Task<ResultadoApi<T>> DeleteAsync<T>(string endereco) =>
        EnviarAsync<T>(() => new HttpRequestMessage(HttpMethod.Delete, endereco));

    // O coração da classe: envia um pedido e traduz a resposta.
    // Recebe uma "receita" do pedido (Func<HttpRequestMessage>) e não o pedido já feito:
    // um HttpRequestMessage só se pode enviar uma vez, e depois de renovar o token é preciso outro igual.
    protected async Task<ResultadoApi<T>> EnviarAsync<T>(Func<HttpRequestMessage> criarPedido)
    {
        // O HttpClient com o endereço da API e o header do Dev Tunnel (registado no Program.cs / MauiProgram.cs).
        var http = fabrica.CreateClient(AppConfig.ApiClientName);

        try
        {
            // 1. Com sessão iniciada, o pedido leva o token de acesso.
            var token = sessao is null ? null : await sessao.ObterTokenAsync();
            using var resposta = await EnviarComTokenAsync(http, criarPedido, token);

            // 2. 401 num pedido que levava token: o token expirou (TOKEN_EXPIRADO) ou deixou de valer.
            //    A sessão pede um par novo à API (com o refresh token) e o pedido repete-se, uma vez.
            if (resposta.StatusCode == HttpStatusCode.Unauthorized && sessao is not null && token is not null)
            {
                var renovacao = await sessao.RenovarAsync(token);
                if (!renovacao.Sucesso)
                    return ResultadoApi<T>.Falha(renovacao.Codigo!, renovacao.Mensagem!);

                using var repetida = await EnviarComTokenAsync(http, criarPedido, await sessao.ObterTokenAsync());
                return await LerRespostaAsync<T>(repetida);
            }

            return await LerRespostaAsync<T>(resposta);
        }
        catch (HttpRequestException)
        {
            // Não chegou resposta nenhuma: API parada, endereço errado, sem internet, túnel em baixo.
            return Falha<T>(MensagensErro.SemLigacao);
        }
        catch (TaskCanceledException)
        {
            // Passou o tempo máximo (Timeout do HttpClient) sem resposta.
            return Falha<T>(MensagensErro.SemResposta);
        }
        catch (JsonException)
        {
            // Chegou uma resposta, mas o JSON não é o que esperávamos.
            return Falha<T>(MensagensErro.RespostaInvalida);
        }
    }

    // Cria o pedido a partir da receita e, se houver token, junta o header Authorization.
    private static Task<HttpResponseMessage> EnviarComTokenAsync(HttpClient http, Func<HttpRequestMessage> criarPedido, string? token)
    {
        var pedido = criarPedido();
        if (token is not null)
            pedido.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return http.SendAsync(pedido);
    }

    // A resposta (de sucesso ou de erro) traduzida num ResultadoApi.
    private static async Task<ResultadoApi<T>> LerRespostaAsync<T>(HttpResponseMessage resposta)
    {
        if (!resposta.IsSuccessStatusCode)
            return await FalhaDaRespostaAsync<T>(resposta);

        // 204 No Content: correu bem, mas não há corpo para ler.
        if (resposta.StatusCode == HttpStatusCode.NoContent)
            return ResultadoApi<T>.Ok(default!);

        // ReadFromJsonAsync: lê o JSON para um T. Usa as regras da Web: "nome" no JSON → Nome no C#.
        var dados = await resposta.Content.ReadFromJsonAsync<T>();
        return ResultadoApi<T>.Ok(dados!);
    }

    // Uma resposta de erro da API: lê o ProblemDetails e fica com o "codigo" e o "detail".
    private static async Task<ResultadoApi<T>> FalhaDaRespostaAsync<T>(HttpResponseMessage resposta)
    {
        ErroDaApi? erro = null;
        try
        {
            erro = await resposta.Content.ReadFromJsonAsync<ErroDaApi>();
        }
        catch (Exception)
        {
            // O corpo não era um ProblemDetails (por exemplo, a página de erro do Dev Tunnel).
        }

        // Sem "codigo" (não era a nossa API a responder): um código a partir do status.
        var codigo = erro?.Codigo ?? CodigoDoStatus(resposta.StatusCode);

        // Aula B: num 400 de validação, as frases de cada campo ("errors": { "nif": ["O NIF é inválido."] })
        // explicam melhor do que o "detail" geral ("Corrija os campos assinalados...").
        var detalhe = erro?.Errors is { Count: > 0 } erros
            ? string.Join(" ", erros.Values.SelectMany(frases => frases))
            : erro?.Detail;

        return ResultadoApi<T>.Falha(codigo, MensagensErro.Traduzir(codigo, detalhe));
    }

    private static ResultadoApi<T> Falha<T>(string codigo) =>
        ResultadoApi<T>.Falha(codigo, MensagensErro.Traduzir(codigo));

    private static string CodigoDoStatus(HttpStatusCode status) => status switch
    {
        HttpStatusCode.Unauthorized => "NAO_AUTENTICADO",
        HttpStatusCode.Forbidden => "SEM_PERMISSAO",
        HttpStatusCode.NotFound => "NAO_ENCONTRADO",
        >= HttpStatusCode.InternalServerError => "ERRO_INTERNO",
        _ => MensagensErro.RespostaInvalida
    };

    // Os campos do ProblemDetails da API (ficha 6) que nos interessam.
    private class ErroDaApi
    {
        public string? Codigo { get; set; }
        public string? Detail { get; set; }
        public Dictionary<string, string[]>? Errors { get; set; }
    }
}
