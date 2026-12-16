namespace RCLAPI.DTOs;

// O que chega do POST /api/auth/entrar e do POST /api/auth/renovar (iguais aos da RESTfulAPI).
//   TokenAcesso:  o JWT, que vai no header "Authorization: Bearer ..." dos pedidos. Dura minutos.
//   ExpiraEm:     quando o TokenAcesso deixa de valer (UTC).
//   RefreshToken: serve para pedir um par novo quando o TokenAcesso expirar. Dura dias; só serve uma vez.
//   Utilizador:   quem entrou (para o "Olá, Ana" do topo, sem ter de abrir o token).
// Os dois tokens são segredos: nunca vão para o localStorage nem para o ecrã.
public record SessaoDto(string TokenAcesso, DateTime ExpiraEm, string RefreshToken, UtilizadorDto Utilizador);

public record UtilizadorDto(string Id, string Nome, string Email, List<string> Roles);
