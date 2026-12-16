using System.Reflection;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using RESTfulAPI.Autenticacao;
using RESTfulAPI.Data;
using RESTfulAPI.Erros;
using RESTfulAPI.Repositories;
using RESTfulAPI.Services;

// O ponto de partida da API. Tem duas metades:
//   1. antes do builder.Build(): registar os serviços (o que o ASP.NET Core sabe criar);
//   2. depois: o pipeline (por onde passa cada pedido HTTP, e por que ordem).
var builder = WebApplication.CreateBuilder(args);

// ---------- 1. Serviços: o que o contentor de injeção de dependências sabe criar ----------

// A base de dados: a mesma da Gestão de Loja (connection string no appsettings.json).
// "?? throw": se a connection string faltar, a API nem arranca, com uma mensagem clara.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Falta a connection string 'DefaultConnection' no appsettings.json.");
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));

// Repositories e Services: uma interface, uma classe. AddScoped: um objeto por pedido HTTP.
// Quando um controller pede um ICategoriaService, o ASP.NET Core cria um CategoriaService,
// e para isso cria antes os repositories de que ele precisa, e o AppDbContext. Ninguém faz "new".
builder.Services.AddScoped<ICategoriaRepository, CategoriaRepository>();
builder.Services.AddScoped<IProdutoRepository, ProdutoRepository>();
builder.Services.AddScoped<IModoEntregaRepository, ModoEntregaRepository>();

builder.Services.AddScoped<ICategoriaService, CategoriaService>();
builder.Services.AddScoped<IProdutoService, ProdutoService>();
builder.Services.AddScoped<IModoEntregaService, ModoEntregaService>();

// ---------- Ficha 8 (aula B): quem és e o que podes ----------

// 1. As opções dos tokens: a secção "Jwt" do appsettings.json.
//    Lê-se aqui (para configurar o JwtBearer, abaixo) e regista-se (para o TokenService e o AuthService).
var opcoesJwt = builder.Configuration.GetSection("Jwt").Get<OpcoesJwt>()
    ?? throw new InvalidOperationException("Falta a secção 'Jwt' no appsettings.json.");
builder.Services.Configure<OpcoesJwt>(builder.Configuration.GetSection("Jwt"));

// 2. As chaves: lidas da pasta Chaves, ou criadas no primeiro arranque.
//    Singleton: um só objeto para a API inteira (as chaves não mudam enquanto a API corre).
var chaves = ChavesJwt.CarregarOuCriar(Path.Combine(builder.Environment.ContentRootPath, opcoesJwt.PastaChaves));
builder.Services.AddSingleton(chaves);

// 3. O Identity, para a API poder procurar utilizadores e verificar palavras-passe (UserManager).
//    AddIdentityCore (e não AddIdentity): só os serviços, sem os cookies da Gestão de Loja.
//    As regras da palavra-passe são as de omissão, as mesmas da Gestão de Loja.
builder.Services.AddIdentityCore<ApplicationUser>()
    .AddRoles<IdentityRole>()
    .AddErrorDescriber<ErrosIdentityPt>()
    .AddEntityFrameworkStores<AppDbContext>();

// 4. A autenticação: em cada pedido, o JwtBearer lê o header "Authorization: Bearer <token>"
//    e verifica o token. Se estiver tudo certo, as claims passam a ser o "User" do pedido.
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        // Usar os nomes das claims como estão no token ("sub", "role"), sem os trocar pelos nomes longos.
        options.MapInboundClaims = false;

        // O que se verifica em cada token. Basta uma coisa falhar para o pedido levar 401.
        options.TokenValidationParameters = new TokenValidationParameters
        {
            // A assinatura, com a chave PÚBLICA: se alguém mudou uma letra do token, não confere.
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = chaves.Publica,
            // Só RS256: recusa tokens com "alg": "none" ou com outro algoritmo (um truque conhecido).
            ValidAlgorithms = [SecurityAlgorithms.RsaSha256],

            // Quem o emitiu ("iss") e para quem é ("aud").
            ValidateIssuer = true,
            ValidIssuer = opcoesJwt.Emissor,
            ValidateAudience = true,
            ValidAudience = opcoesJwt.Audiencia,

            // A validade ("exp"), com a tolerância do appsettings.json (sem isto seriam 5 minutos).
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(opcoesJwt.SegundosTolerancia),

            // Que claims são o nome e os roles (para User.Identity.Name e para o [Authorize(Roles = ...)]).
            NameClaimType = NomesClaims.Nome,
            RoleClaimType = NomesClaims.Role
        };

        // OnChallenge corre quando um pedido precisa de token e não traz um válido (vai sair um 401).
        // Deixa na "mochila" do pedido o código e a explicação; o ErrosApi põe-nos no ProblemDetails.
        options.Events = new JwtBearerEvents
        {
            OnChallenge = contexto =>
            {
                var (codigo, detalhe) = contexto.AuthenticateFailure switch
                {
                    // Não veio token nenhum.
                    null => (CodigosErro.NaoAutenticado,
                        "É preciso iniciar sessão: o pedido não traz o header Authorization: Bearer <token>."),
                    // Veio, e estava bem, mas passou da hora ("exp").
                    SecurityTokenExpiredException => (CodigosErro.TokenExpirado,
                        "O token de acesso expirou. Peça um novo com o refresh token (POST /api/auth/renovar)."),
                    // Veio, mas não se aceita: assinatura que não confere, outro emissor, mal formado...
                    _ => (CodigosErro.TokenInvalido,
                        "O token não é válido: foi alterado, não foi emitido por esta API, ou não é para esta aplicação.")
                };
                contexto.HttpContext.Items[ErrosApi.ChaveCodigo] = codigo;
                contexto.HttpContext.Items[ErrosApi.ChaveDetalhe] = detalhe;
                return Task.CompletedTask;
            }
        };
    });

// 5. A autorização: o que cada um pode fazer ([Authorize], [Authorize(Roles = ...)]).
builder.Services.AddAuthorization();

// 6. Os nossos serviços de contas e de tokens.
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IAuthService, AuthService>();

// 7. Os favoritos e o carrinho na conta (B.4).
builder.Services.AddScoped<IFavoritoService, FavoritoService>();
builder.Services.AddScoped<ICarrinhoService, CarrinhoService>();
// 8. As encomendas (aula C).
builder.Services.AddScoped<IEncomendaService, EncomendaService>();

// Os controllers. O fornecedor de metadados faz os erros de validação usarem
// os nomes do JSON ("preco") em vez dos nomes do C# ("Preco").
builder.Services.AddControllers(options =>
{
    options.ModelMetadataDetailsProviders.Add(new SystemTextJsonValidationMetadataProvider());

    // As mensagens dos valores que vêm no URL (rota e query string), em português.
    // Por exemplo, GET /api/produtos?categoriaId=abc dava "The value 'abc' is not valid.";
    // assim dá "O valor 'abc' não é válido." (400, com o erro em "errors", na chave "categoriaId").
    // "NonProperty": os parâmetros dos métodos (como o categoriaId); os outros: as propriedades.
    var mensagens = options.ModelBindingMessageProvider;
    mensagens.SetNonPropertyAttemptedValueIsInvalidAccessor(valor => $"O valor '{valor}' não é válido.");
    mensagens.SetAttemptedValueIsInvalidAccessor((valor, campo) => $"O valor '{valor}' não é válido para {campo}.");
    mensagens.SetValueIsInvalidAccessor(valor => $"O valor '{valor}' não é válido.");
    mensagens.SetValueMustBeANumberAccessor(campo => $"{campo} tem de ser um número.");
    mensagens.SetValueMustNotBeNullAccessor(valor => "O valor não pode ser vazio.");
});

// O contrato de erros: todos os erros saem em ProblemDetails, com o formato do ErrosApi.
builder.Services.AddProblemDetails(options => options.CustomizeProblemDetails = ErrosApi.Personalizar);

// O Swagger (vem do template): lê os controllers e gera a documentação e a página de testes.
// SwaggerDoc: o título e a descrição da página.
// IncludeXmlComments: junta as descrições e os exemplos dos comentários /// dos controllers e dos DTOs.
// Esses comentários vão para um ficheiro XML (RESTfulAPI.xml), que o compilador gera por causa do
// <GenerateDocumentationFile> no RESTfulAPI.csproj; AppContext.BaseDirectory é a pasta bin onde fica.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "RESTfulAPI · Frutaria",
        Version = "v1",
        Description = "Categorias, produtos, modos de entrega, contas (com token JWT), favoritos e carrinho, em JSON. Os erros vêm em ProblemDetails, com um \"codigo\"."
    });
    var ficheiroXml = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, ficheiroXml));

    // Ficha 8 (aula B): o botão Authorize. Cola-se lá o tokenAcesso que o POST /api/auth/entrar devolve,
    // e o Swagger passa a mandar "Authorization: Bearer <token>" nos pedidos com cadeado.
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Cole aqui o tokenAcesso (só o token, sem a palavra Bearer)."
    });
    // O cadeado só nos endpoints que pedem token (ver Autenticacao/CadeadoSwagger.cs).
    options.OperationFilter<CadeadoSwagger>();
});

// A partir daqui já não se registam serviços: a aplicação fica montada.
var app = builder.Build();

// ---------- 2. Pipeline: por onde passa cada pedido, por esta ordem ----------

// Uma exceção não tratada vira um 500 em ProblemDetails, sem detalhes internos.
// O erro completo continua a aparecer na consola da API.
// Vem primeiro para apanhar as exceções de tudo o que está depois.
app.UseExceptionHandler();

// Respostas de erro sem corpo (rota inexistente, verbo errado...) ganham um corpo ProblemDetails.
app.UseStatusCodePages();

// O Swagger só em desenvolvimento: num servidor a sério, não se mostra a página de testes.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Um pedido por http:// é reencaminhado para https://.
app.UseHttpsRedirection();

// Ficha 8 (aula B): QUEM és. Lê o token do header Authorization e, se for válido, preenche o User.
// Tem de vir antes do UseAuthorization: primeiro sabe-se quem é, depois o que pode.
app.UseAuthentication();

// O QUE podes. Vê o [Authorize] do endpoint: sem token válido → 401; sem o role pedido → 403.
app.UseAuthorization();

// Liga cada pedido ao método do controller certo, pelas rotas ([Route], [HttpGet]...).
app.MapControllers();

// Antes de aceitar pedidos: a base de dados responde, e tem as tabelas que as entidades esperam?
// Se não, a API não arranca: a consola diz porquê (LogCritical), e o programa termina com o código 1.
if (!await VerificacaoBaseDados.ExecutarAsync(app))
{
    Environment.ExitCode = 1;
    return;
}

// Arranca o servidor (Kestrel) e fica à espera de pedidos.
app.Run();
