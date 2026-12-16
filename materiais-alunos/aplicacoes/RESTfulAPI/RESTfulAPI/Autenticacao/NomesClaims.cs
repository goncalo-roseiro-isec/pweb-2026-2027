namespace RESTfulAPI.Autenticacao;

// Os nomes das claims que a API escreve nos tokens: os nomes curtos do padrão JWT,
// os mesmos que se veem no jwt.io. Escritos num só sítio, para não haver enganos.
// (No Program.cs, MapInboundClaims = false faz o .NET usar estes nomes tal como estão,
// em vez de os trocar pelos nomes longos do Windows, "http://schemas.xmlsoap.org/...".)
public static class NomesClaims
{
    // "subject": de quem é o token, o id do utilizador (a coluna Id da tabela AspNetUsers).
    public const string Id = "sub";

    public const string Email = "email";

    // O nome para mostrar ("Ana Silva").
    public const string Nome = "name";

    // Um por role: um Admin que também fosse Gestor tinha duas.
    public const string Role = "role";

    // "JWT id": um identificador único, diferente em cada token emitido.
    public const string IdToken = "jti";
}
