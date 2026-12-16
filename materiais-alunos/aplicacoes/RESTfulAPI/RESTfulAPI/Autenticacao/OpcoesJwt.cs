namespace RESTfulAPI.Autenticacao;

// A secção "Jwt" do appsettings.json, lida para um objeto (em vez de textos soltos pelo código).
// Mudar a validade dos tokens é mudar o appsettings.json: não se mexe no C#.
// O Program.cs lê-a uma vez, e regista-a para o TokenService e o AuthService a receberem.
public class OpcoesJwt
{
    // Quem emite o token: a claim "iss" (issuer). A API só aceita tokens com este emissor.
    public string Emissor { get; set; } = "";

    // Para quem é o token: a claim "aud" (audience), as apps FrutiLândia.
    // Um token feito para outra aplicação, mesmo que assinado por nós, é recusado.
    public string Audiencia { get; set; } = "";

    // Quantos minutos vale um token de acesso.
    // Curto de propósito: um token emitido não se pode "desligar" (vale até expirar).
    // Se for roubado, o ladrão só o pode usar durante estes minutos.
    public int MinutosAcesso { get; set; } = 5;

    // Quantos dias vale um refresh token (o que serve para pedir tokens de acesso novos).
    // É ele que faz o cliente não ter de escrever a palavra-passe de 5 em 5 minutos.
    public int DiasRefresh { get; set; } = 7;

    // A tolerância ao ver se o token expirou (ClockSkew): os relógios dos computadores
    // nunca estão certos ao segundo. ATENÇÃO: se não se disser nada, o .NET dá 5 MINUTOS,
    // e um token de 5 minutos passava a ser aceite durante 10.
    public int SegundosTolerancia { get; set; } = 30;

    // A pasta, dentro do projeto da API, onde ficam as duas chaves (ficheiros .pem).
    public string PastaChaves { get; set; } = "Chaves";
}
