namespace RESTfulAPI.DTOs;

// O que sai do POST /api/auth/entrar e do POST /api/auth/renovar: os dois tokens, e quem entrou.
//   TokenAcesso:  o JWT. Vai no header Authorization: Bearer ... de cada pedido. Dura minutos.
//   ExpiraEm:     quando o TokenAcesso deixa de valer (UTC). Também está dentro do token (claim "exp").
//   RefreshToken: uma senha aleatória, de uso único, para pedir um par novo quando o TokenAcesso expirar.
//                 Não é um JWT: não tem nada lá dentro, só a API o sabe verificar. Dura dias.
//   Utilizador:   os dados que a app mostra ("Olá, Ana"), para não ter de ler o token.
// record: uma classe só com dados, escrita numa linha. O JSON sai em camelCase ("tokenAcesso").
/// <summary>A sessão: os tokens e o utilizador.</summary>
public record SessaoDto(
    string TokenAcesso, 
    DateTime ExpiraEm, 
    string RefreshToken, 
    UtilizadorDto Utilizador
);

/// <summary>Quem tem a sessão iniciada.</summary>
public record UtilizadorDto(
    string Id, 
    string Nome, 
    string Email, 
    IList<string> Roles
);
