# FrutiLândia · Programação Web 2026/27 · Ficha 8 (versão final)

As três aplicações no fim da Ficha 8 (aulas A, B e C):

| Pasta | Solução | O que é |
|---|---|---|
| `GestaoLoja` | `GestaoLoja.sln` | Blazor Server para os funcionários. É a **dona da base de dados**: migrations, roles, administrador e dados de exemplo. |
| `RESTfulAPI` | `RESTfulAPI.sln` | A API (JWT RS256, Swagger) que a FrutiLândia usa. |
| `Frutilandia` | `FrutilandiaFicha7.sln` | A loja: Blazor Web (`ProdutosBlazor`), MAUI (`ProdutosMAUI`) e as RCL (`RCLAPI`, `RCLComum`, `RCLProdutos`, `RCLCompras`). |

> **Nota:** o projeto foi desenvolvido num Mac (Windows no Parallels, com SQL Server Express). Nesta cópia, a ligação à base de dados já vem preparada para o **LocalDB** que o Visual Studio instala nos PCs Windows, como nas fichas anteriores. Se usarem outro SQL Server, vejam o ponto 2.

---

## 1. O que têm de ter instalado

- **Visual Studio 2022** (17.8 ou mais recente) com as cargas de trabalho **ASP.NET e desenvolvimento Web** e **Desenvolvimento .NET Multi-platform App UI** (para o MAUI).
- **.NET 8 SDK** (vem com o Visual Studio).
- **SQL Server LocalDB**: vem com o Visual Studio (carga de trabalho ASP.NET). Também funciona com SQL Server Express (ponto 2).
- O certificado de desenvolvimento HTTPS confiado. Numa consola, uma vez:
  ```
  dotnet dev-certs https --trust
  ```

## 2. A ligação à base de dados

A ligação que vem no projeto usa o **LocalDB** do Visual Studio (o mesmo das fichas anteriores):

```
Server=(localdb)\mssqllocaldb;Database=FrutariaPWebF8;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True
```

Com o LocalDB não é preciso mudar nada. Se usarem outro servidor (por exemplo SQL Server Express, como no Mac onde o projeto foi feito), mudem a `DefaultConnection` em **dois** ficheiros, com **exatamente o mesmo valor** (a Gestão de Loja e a API usam a mesma base de dados):

- `GestaoLoja/GestaoLoja/appsettings.json`
- `RESTfulAPI/RESTfulAPI/appsettings.json`

Com SQL Server Express, por exemplo:

```json
"DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=FrutariaPWebF8;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
```

- No JSON, cada `\` escreve-se `\\`.
- Para saber o nome do vosso servidor: Visual Studio › Exibir › Pesquisador de Objetos do SQL Server.
- A base de dados chama-se `FrutariaPWebF8` para não estragar a das fichas anteriores (`FrutariaPWeb`).

## 3. Como arrancar (por esta ordem)

1. **Gestão de Loja** (`GestaoLoja.sln`)
   - Ferramentas › Gerenciador de Pacotes do NuGet › Console do Gerenciador de Pacotes:
     ```
     Update-Database
     ```
     Cria a base de dados com todas as migrations.
   - Ctrl+F5. No primeiro arranque cria os roles (Admin, Gestor, Cliente), o administrador e os produtos de exemplo.
   - Administrador: `admin@localhost.com`. A palavra-passe está em `GestaoLoja/GestaoLoja/Data/Inicializacao.cs`.
2. **API** (`RESTfulAPI.sln`)
   - Ctrl+F5. Abre o Swagger em `https://localhost:7000/swagger`.
   - No primeiro arranque cria a pasta `Chaves` com as chaves do JWT. **Não a ponham no Git** (o `.gitignore` já a exclui): a chave privada é só vossa.
   - A API **nunca** faz migrations. Se não arrancar com uma mensagem a dizer que falta uma tabela, falta o `Update-Database` do passo 1.
3. **FrutiLândia** (`FrutilandiaFicha7.sln`)
   - Projeto de arranque `ProdutosBlazor` (Web) › Ctrl+F5. Registar um cliente, pôr produtos no carrinho e encomendar.
   - A Gestão de Loja trata as encomendas em **Gerir Encomendas**.

As três aplicações correm **ao mesmo tempo**, cada uma na sua janela do Visual Studio.

## 4. O que podem ter de ajustar do vosso lado

| Situação | O que fazer |
|---|---|
| A porta da API é outra | Ver `RESTfulAPI/RESTfulAPI/Properties/launchSettings.json` (perfil `https`) e acertar `ApiUrlLocal` em `Frutilandia/RCLAPI/AppConfig.cs`. |
| MAUI em **Windows Machine** | Funciona com `localhost`. Em Compilação › Gerenciador de Configurações, confirmar que o `ProdutosMAUI` tem **Implantar** marcado. |
| MAUI em **Android** (emulador ou telemóvel) | O Android não chega ao `localhost` do PC. Criar um **Dev Tunnel** persistente e público para a API (Ficha 6), pôr o vosso URL em `ApiUrlTunel` e `UsarTunel = true` em `Frutilandia/RCLAPI/AppConfig.cs`. O URL que lá está é o do computador do professor e **não funciona** no vosso. |
| O browser diz que a ligação não é segura | Falta o `dotnet dev-certs https --trust` (ponto 1). |
| `Add-Migration`/`Update-Database` não encontra o projeto | No Console do Gerenciador de Pacotes, o "Projeto predefinido" tem de ser `GestaoLoja`. |
| Erro a compilar: não foi possível copiar `...exe` (MSB3027) | A aplicação está a correr. Parar (Shift+F5) e compilar outra vez. |
| A sessão da FrutiLândia Web desaparece | É normal ao reiniciar a `ProdutosBlazor`: as sessões ficam em memória. Entrar outra vez. |

## 5. O que não vem no repositório (e não deve vir)

- `bin/`, `obj/`, `.vs/`: o Visual Studio cria-as ao compilar.
- `RESTfulAPI/RESTfulAPI/Chaves/`: a API cria-as no primeiro arranque.
- A base de dados: é criada pelo `Update-Database`.
