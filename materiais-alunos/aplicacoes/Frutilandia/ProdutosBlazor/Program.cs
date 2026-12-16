using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using ProdutosBlazor.Components;
using ProdutosBlazor.Sessao;
using RCLAPI;
using RCLAPI.Servicos;
using RCLComum.Servicos;

var builder = WebApplication.CreateBuilder(args);

// 1. Serviços: o que o contentor sabe criar
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// HttpClient para a RESTfulAPI: o endereço vem do AppConfig (RCLAPI).
// Só os serviços da RCLAPI o usam (pela ApiClienteBase); as páginas pedem as interfaces.
builder.Services.AddHttpClient(AppConfig.ApiClientName, client =>
{
    client.BaseAddress = new Uri(AppConfig.ApiUrl);
    client.DefaultRequestHeaders.Add(AppConfig.DevTunnelHeader, "true");
    // Sem resposta em 15 segundos: desiste (o cliente vê "A loja está a demorar a responder").
    client.Timeout = TimeSpan.FromSeconds(15);
});

// Os serviços da API (RCLAPI): a página pede a interface, recebe esta classe.
builder.Services.AddScoped<ICategoriasApi, CategoriasApi>();
builder.Services.AddScoped<IProdutosApi, ProdutosApi>();

// O estado dos favoritos e do carrinho. Scoped: na Web, um por separador do browser; no MAUI, um para a app.
// A.6: só no dispositivo (localStorage). B.10: FavoritosEstado e CarrinhoEstado escolhem o destino
// (dispositivo sem sessão, conta com sessão) e usam as classes da A.6 para o dispositivo.
builder.Services.AddScoped<IArmazenamentoLocal, ArmazenamentoLocal>();
builder.Services.AddScoped<FavoritosLocais>();
builder.Services.AddScoped<CarrinhoLocal>();
builder.Services.AddScoped<IFavoritosApi, FavoritosApi>();
builder.Services.AddScoped<ICarrinhoApi, CarrinhoApi>();
builder.Services.AddScoped<IFavoritosEstado, FavoritosEstado>();
builder.Services.AddScoped<ICarrinhoEstado, CarrinhoEstado>();

// As notificações (RCLComum). Scoped: na Web, um objeto por separador do browser.
builder.Services.AddScoped<INotificacoes, ServicoNotificacoes>();

// ---------- Ficha 8 (aula B): a sessão na Web (padrão BFF) ----------
// Este projeto é um SERVIDOR: os componentes correm aqui, e o browser só desenha o que recebe pelo SignalR.
// Por isso é ele que fala com a API e guarda os tokens (na memória); o browser só leva um cookie.

// Os pedidos de /api/auth: entrar, renovar, sair e registar (sem token); a minha conta (com token).
builder.Services.AddScoped<IAutenticacaoApi, AutenticacaoApi>();
builder.Services.AddScoped<IContaApi, ContaApi>();
// Ficha 8 (aula C): as encomendas.
builder.Services.AddScoped<IEncomendasApi, EncomendasApi>();

// O cofre das sessões: Singleton, um para o servidor inteiro.
builder.Services.AddSingleton<ArmazemSessoes>();

// A sessão de cada separador (o ApiClienteBase pede-a para juntar o token aos pedidos).
builder.Services.AddScoped<ISessaoUtilizador, SessaoWeb>();

// O cookie de sessão. Leva só o número da gaveta do cofre e os dados para o "Olá, Ana" (cifrados).
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "FrutiLandia.Sessao";
        // HttpOnly: o JavaScript do browser não o consegue ler (um script malicioso não o rouba).
        options.Cookie.HttpOnly = true;
        // Secure: só viaja por https.
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        // SameSite Lax: não vai em pedidos feitos por outros sites (protege contra CSRF),
        // mas vai quando o cliente chega por um link (por exemplo, de um email).
        options.Cookie.SameSite = SameSiteMode.Lax;
        // Dura o mesmo que o refresh token (7 dias). Depois disso, a sessão já não se podia renovar.
        options.ExpireTimeSpan = TimeSpan.FromDays(7);
        options.LoginPath = "/conta/entrar";
        // Em cada pedido HTTP: o cookie é válido, mas a gaveta ainda existe? (ver ArmazemSessoes)
        options.Events.OnValidatePrincipal = ArmazemSessoes.ValidarCookieAsync;
    });
builder.Services.AddAuthorization();

// O estado de autenticação (quem é o utilizador) passa em cascata a todos os componentes:
// é o que o <AuthorizeView> do TopBar e o <AuthorizeRouteView> do Routes leem.
builder.Services.AddCascadingAuthenticationState();

var app = builder.Build();

// 2. Pipeline: por onde passa cada pedido HTTP
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

// Ficha 8 (aula B): lê o cookie (quem és) e verifica as permissões. Antes do UseAntiforgery.
app.UseAuthentication();
app.UseAuthorization();

app.UseAntiforgery();

// Ficha 8 (aula B): sair. Um endpoint normal (não é uma página): o browser faz GET /conta/sair,
// e a resposta apaga o cookie e manda-o de volta para a loja.
app.MapGet("/conta/sair", async (HttpContext http, ArmazemSessoes armazem, IAutenticacaoApi autenticacao) =>
{
    // 1. Tira a gaveta do cofre e avisa a API (o refresh token deixa de valer).
    var numero = http.User.FindFirst(Identidade.ClaimSessao)?.Value;
    if (numero is not null && armazem.Remover(numero) is { } sessao)
        await autenticacao.SairAsync(sessao.Tokens.RefreshToken);

    // 2. Apaga o cookie (a resposta leva um cookie vazio, já expirado) e volta à Home.
    await http.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    return Results.LocalRedirect("~/");
});

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddAdditionalAssemblies(
        typeof(RCLComum._Imports).Assembly,
        typeof(RCLProdutos._Imports).Assembly,
        typeof(RCLCompras._Imports).Assembly);

app.Run();
