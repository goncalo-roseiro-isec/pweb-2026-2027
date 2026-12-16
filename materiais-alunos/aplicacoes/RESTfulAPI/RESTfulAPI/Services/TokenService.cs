using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using RESTfulAPI.Autenticacao;
using RESTfulAPI.Data;

namespace RESTfulAPI.Services;

// Fabrica e assina os tokens. É aqui, e só aqui, que a chave privada é usada.
// (ChavesJwt chaves, IOptions<OpcoesJwt> opcoes): registados no Program.cs.
// IOptions<T> é a forma do .NET entregar uma secção do appsettings.json já lida para um objeto.
public class TokenService(ChavesJwt chaves, IOptions<OpcoesJwt> opcoes) : ITokenService
{
    private readonly OpcoesJwt jwt = opcoes.Value;

    public (string Token, DateTime ExpiraEm) CriarTokenAcesso(ApplicationUser utilizador, IList<string> roles)
    {
        var agora = DateTime.UtcNow;
        var expiraEm = agora.AddMinutes(jwt.MinutosAcesso);

        // O nome para mostrar: "Ana Silva" (ou o email, se não houver nome).
        var nome = $"{utilizador.Nome} {utilizador.Apelido}".Trim();
        if (nome == "")
            nome = utilizador.Email ?? "";

        // As claims: as "afirmações" que o token faz sobre o utilizador.
        // Quem lê o token (a API, ou qualquer pessoa no jwt.io) vê-as todas: NUNCA pôr aqui segredos
        // (palavra-passe, NIF, morada). O token está assinado, não está cifrado.
        var claims = new List<Claim>
        {
            new(NomesClaims.Id, utilizador.Id),
            new(NomesClaims.Email, utilizador.Email ?? ""),
            new(NomesClaims.Nome, nome),
            new(NomesClaims.IdToken, Guid.NewGuid().ToString())
        };
        // Uma claim "role" por role do utilizador (no JSON fica "role": "Cliente", ou uma lista).
        claims.AddRange(roles.Select(role => new Claim(NomesClaims.Role, role)));

        // A descrição do token: as claims, mais as claims "registadas" do padrão JWT,
        // que o .NET escreve a partir destas propriedades:
        //   Issuer → "iss", Audience → "aud", IssuedAt → "iat", NotBefore → "nbf", Expires → "exp".
        var descricao = new SecurityTokenDescriptor
        {
            Issuer = jwt.Emissor,
            Audience = jwt.Audiencia,
            Subject = new ClaimsIdentity(claims),
            IssuedAt = agora,
            NotBefore = agora,
            Expires = expiraEm,
            // Assinar com a chave PRIVADA, com o algoritmo RS256 (RSA + SHA-256).
            // O header do token fica { "alg": "RS256", "kid": "...", "typ": "JWT" }.
            SigningCredentials = new SigningCredentials(chaves.Privada, SecurityAlgorithms.RsaSha256)
        };

        // CreateToken junta as três partes: header.payload.assinatura (cada uma em Base64Url).
        var token = new JsonWebTokenHandler().CreateToken(descricao);
        return (token, expiraEm);
    }

    // RandomNumberGenerator: números aleatórios próprios para segurança (o Random normal é previsível).
    // Base64Url: o texto só tem letras, algarismos, "-" e "_" (pode ir num JSON ou num URL sem problemas).
    public string CriarRefreshToken() =>
        Base64UrlEncoder.Encode(RandomNumberGenerator.GetBytes(64));

    // SHA-256 dá sempre 32 bytes (64 carateres em hexadecimal), seja qual for o texto.
    // É de sentido único: do resumo não se volta ao refresh token.
    public string Resumo(string refreshToken) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(refreshToken)));
}
