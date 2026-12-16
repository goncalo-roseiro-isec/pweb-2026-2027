namespace RCLAPI.Servicos;

// O catálogo das mensagens de erro: o código (da API ou nosso) → a frase para o cliente.
// Um só sítio para todos os textos de erro da app: o cliente nunca vê "Error 409".
public static class MensagensErro
{
    // Os nossos códigos: problemas que acontecem antes de haver uma resposta da API.
    public const string SemLigacao = "SEM_LIGACAO";
    public const string SemResposta = "SEM_RESPOSTA";
    public const string RespostaInvalida = "RESPOSTA_INVALIDA";

    // Os códigos que merecem uma frase nossa. Os que não estão aqui usam o "detail" da API
    // (que já vem em português, ficha 6) ou, em último caso, a frase genérica.
    private static readonly Dictionary<string, string> Frases = new()
    {
        [SemLigacao] = "Não foi possível contactar a loja. Verifica a ligação à internet.",
        [SemResposta] = "A loja está a demorar a responder. Tenta outra vez daqui a pouco.",
        [RespostaInvalida] = "A loja respondeu de forma inesperada. Tenta outra vez.",
        ["NAO_AUTENTICADO"] = "A sessão terminou. Entra outra vez.",
        // Ficha 8 (aula B): os outros 401 da API querem dizer o mesmo, para o cliente.
        ["SESSAO_EXPIRADA"] = "A sessão terminou. Entra outra vez.",
        ["TOKEN_EXPIRADO"] = "A sessão terminou. Entra outra vez.",
        ["TOKEN_INVALIDO"] = "A sessão terminou. Entra outra vez.",
        ["SEM_PERMISSAO"] = "Não tens permissão para fazer isto.",
        ["NAO_ENCONTRADO"] = "Não encontrámos o que procuravas.",
        ["PRODUTO_NAO_ENCONTRADO"] = "Este produto já não existe na loja.",
        ["CATEGORIA_NAO_ENCONTRADA"] = "Esta categoria já não existe na loja.",
        ["ERRO_INTERNO"] = "Aconteceu um erro na loja. Tenta outra vez daqui a pouco."
    };

    private const string Generica = "Não foi possível concluir o pedido. Tenta outra vez.";

    // A frase para um código. detalheDaApi: o "detail" que a API mandou (pode ser null).
    public static string Traduzir(string codigo, string? detalheDaApi = null)
    {
        if (Frases.TryGetValue(codigo, out var frase))
            return frase;

        return string.IsNullOrWhiteSpace(detalheDaApi) ? Generica : detalheDaApi;
    }
}
