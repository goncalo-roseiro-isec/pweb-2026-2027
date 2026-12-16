namespace RCLAPI.Servicos;

// O que um serviço da RCLAPI devolve à página: correu bem (e os dados), ou correu mal
// (um código e uma mensagem em português, pronta a mostrar ao cliente).
// A página nunca recebe uma exceção nem um status code: só um ResultadoApi.
// É a mesma ideia do Resultado da RESTfulAPI (ficha 6), agora do lado do cliente.
public class ResultadoApi
{
    public bool Sucesso { get; init; }

    // O código do erro: o da API ("PRODUTO_NAO_ENCONTRADO", ...) ou um nosso ("SEM_LIGACAO", ...).
    // A página pode decidir pelo código (por exemplo, NAO_AUTENTICADO → ir para o login).
    public string? Codigo { get; init; }

    // A frase para o cliente (vem do catálogo MensagensErro).
    public string? Mensagem { get; init; }

    public static ResultadoApi Ok() => new() { Sucesso = true };
    public static ResultadoApi Falha(string codigo, string mensagem) => new() { Codigo = codigo, Mensagem = mensagem };
}

// Com dados: ResultadoApi<List<ProdutoDto>>, ResultadoApi<ProdutoDto>, ...
public class ResultadoApi<T> : ResultadoApi
{
    // Só tem valor se Sucesso for true.
    public T? Dados { get; init; }

    public static ResultadoApi<T> Ok(T dados) => new() { Sucesso = true, Dados = dados };
    public static new ResultadoApi<T> Falha(string codigo, string mensagem) => new() { Codigo = codigo, Mensagem = mensagem };
}
