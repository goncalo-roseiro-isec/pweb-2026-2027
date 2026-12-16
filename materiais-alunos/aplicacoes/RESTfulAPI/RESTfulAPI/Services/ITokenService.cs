using RESTfulAPI.Data;

namespace RESTfulAPI.Services;

// Quem fabrica os tokens. Não sabe de pedidos HTTP nem de palavras-passe:
// recebe um utilizador (que alguém já confirmou quem é) e devolve tokens.
public interface ITokenService
{
    // O token de acesso: um JWT com as claims do utilizador, assinado com a chave privada.
    // Devolve também quando expira (o mesmo instante que vai na claim "exp").
    (string Token, DateTime ExpiraEm) CriarTokenAcesso(ApplicationUser utilizador, IList<string> roles);

    // Um refresh token novo: 64 bytes aleatórios, em texto. Não é um JWT.
    string CriarRefreshToken();

    // O resumo (hash SHA-256) de um refresh token. É isto que se guarda na base de dados,
    // como se faz com as palavras-passe: quem roubar a tabela não fica com refresh tokens.
    string Resumo(string refreshToken);
}
