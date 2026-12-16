using System.Security.Cryptography;
using Microsoft.IdentityModel.Tokens;

namespace RESTfulAPI.Autenticacao;

// O par de chaves RSA da API. As duas chaves nascem juntas e só funcionam juntas:
//   - a chave PRIVADA assina os tokens. Só a API a tem: quem a tivesse conseguia fabricar tokens
//     (por exemplo, um token de Admin para si próprio). Nunca sai do servidor, nunca vai para o GitHub.
//   - a chave PÚBLICA verifica as assinaturas. Pode ser dada a toda a gente (jwt.io, outra API...):
//     com ela só se consegue VERIFICAR, nunca assinar.
// No primeiro arranque, as chaves são criadas e gravadas na pasta Chaves; nos seguintes, são lidas.
// Assim, os tokens que já foram emitidos continuam válidos depois de reiniciar a API.
// "sealed": ninguém herda desta classe. É criada uma vez, no Program.cs, e registada como Singleton.
public sealed class ChavesJwt
{
    // A chave que assina (usada pelo TokenService).
    public RsaSecurityKey Privada { get; }

    // A chave que verifica (usada pelo JwtBearer, no Program.cs).
    public RsaSecurityKey Publica { get; }

    // A chave pública em texto (formato PEM), para o GET /api/auth/chave-publica.
    public string PublicaPem { get; }

    // private: só o método CarregarOuCriar, abaixo, cria objetos desta classe.
    private ChavesJwt(RSA rsa)
    {
        PublicaPem = rsa.ExportSubjectPublicKeyInfoPem();

        // Um objeto RSA só com a parte pública: com ele não há maneira de assinar.
        var rsaPublica = RSA.Create();
        rsaPublica.ImportFromPem(PublicaPem);

        // O "kid" (key id) vai no header de cada token e diz com que chave foi assinado.
        // Aqui são os primeiros 16 carateres do hash da chave pública.
        var kid = Convert.ToHexString(SHA256.HashData(rsaPublica.ExportSubjectPublicKeyInfo()))[..16].ToLowerInvariant();

        Privada = new RsaSecurityKey(rsa) { KeyId = kid };
        Publica = new RsaSecurityKey(rsaPublica) { KeyId = kid };
    }

    public static ChavesJwt CarregarOuCriar(string pasta)
    {
        var ficheiroPrivada = Path.Combine(pasta, "chave-privada.pem");
        var ficheiroPublica = Path.Combine(pasta, "chave-publica.pem");

        // RSA com 2048 bits: o tamanho mínimo recomendado hoje.
        var rsa = RSA.Create(2048);

        if (File.Exists(ficheiroPrivada))
        {
            // Já havia chaves: lê-se a privada (a pública calcula-se a partir dela).
            rsa.ImportFromPem(File.ReadAllText(ficheiroPrivada));
        }
        else
        {
            // Primeiro arranque: grava as chaves que o RSA.Create acabou de gerar.
            Directory.CreateDirectory(pasta);
            File.WriteAllText(ficheiroPrivada, rsa.ExportPkcs8PrivateKeyPem());

            // Um .gitignore com "*" dentro da pasta: o git ignora tudo o que lá está.
            // Quem fizer push do projeto para o GitHub não leva a chave privada.
            File.WriteAllText(Path.Combine(pasta, ".gitignore"), "*\n");
        }

        var chaves = new ChavesJwt(rsa);

        // A pública também fica num ficheiro, só para se poder abrir e ver.
        if (!File.Exists(ficheiroPublica))
            File.WriteAllText(ficheiroPublica, chaves.PublicaPem);

        return chaves;
    }
}
