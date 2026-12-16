namespace RCLAPI.Servicos;

// A sessão do cliente, vista pelo resto da app (ficha 8, aula B).
// Uma interface, duas implementações, uma em cada app anfitriã:
//   SessaoWeb  (ProdutosBlazor): os tokens ficam na memória do SERVIDOR do frontend;
//                                o browser só tem um cookie HttpOnly com o número da sessão.
//   SessaoMaui (ProdutosMAUI):   os tokens ficam no SecureStorage do telemóvel/PC
//                                (Keystore no Android, Keychain no iOS, DPAPI no Windows).
// O ApiClienteBase, os estados e os componentes só conhecem esta interface:
// não sabem (nem precisam de saber) onde e como cada plataforma guarda os tokens.
public interface ISessaoUtilizador
{
    // Alguém entrou ou a sessão acabou (no MAUI; na Web, entrar e sair recarregam a página).
    // Os estados dos favoritos e do carrinho ouvem-no para mudar de destino (dispositivo ↔ conta).
    event Action? Mudou;

    // O token de acesso desta sessão, ou null se ninguém tiver entrado.
    Task<string?> ObterTokenAsync();

    // A API respondeu 401 a um pedido que levava este token: pede um par novo com o refresh token.
    // Correu mal → Falha: "A sessão terminou. Entra outra vez." (e a sessão é apagada),
    // ou SEM_LIGACAO / SEM_RESPOSTA (a sessão fica: o problema é a rede, não o token).
    Task<ResultadoApi> RenovarAsync(string tokenQueFalhou);

    // O cliente carregou em Sair.
    Task SairAsync();
}
