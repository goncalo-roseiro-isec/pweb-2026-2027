namespace RESTfulAPI.Autenticacao;

// Os roles (perfis) que a Gestão de Loja cria no arranque (Inicializacao.cs).
// Escritos num só sítio: [Authorize(Roles = Perfis.Funcionarios)] em vez de "Admin,Gestor" à mão.
public static class Perfis
{
    public const string Admin = "Admin";
    public const string Gestor = "Gestor";
    public const string Cliente = "Cliente";

    // No [Authorize], a vírgula quer dizer "OU": basta ter um dos roles.
    public const string Funcionarios = Admin + "," + Gestor;
}
