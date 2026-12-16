using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.Logging;
using ProdutosMAUI.Sessao;
using RCLAPI;
using RCLAPI.Servicos;
using RCLComum.Servicos;

namespace ProdutosMAUI
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                });

            builder.Services.AddMauiBlazorWebView();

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

            // As notificações (RCLComum). No MAUI, um objeto para a app inteira.
            builder.Services.AddScoped<INotificacoes, ServicoNotificacoes>();

            // ---------- Ficha 8 (aula B): a sessão no MAUI ----------
            // Sem servidor do frontend: a app fala diretamente com a API e guarda os tokens no SecureStorage.

            // Os pedidos de /api/auth: entrar, renovar, sair e registar (sem token); a minha conta (com token).
            builder.Services.AddScoped<IAutenticacaoApi, AutenticacaoApi>();
            builder.Services.AddScoped<IContaApi, ContaApi>();
            // Ficha 8 (aula C): as encomendas.
            builder.Services.AddScoped<IEncomendasApi, EncomendasApi>();

            // A sessão: um só objeto, pedido por dois nomes. A página Entrar pede SessaoMaui (para o EntrarAsync);
            // o ApiClienteBase e o TopBar pedem ISessaoUtilizador. As duas linhas dão o MESMO objeto.
            builder.Services.AddScoped<SessaoMaui>();
            builder.Services.AddScoped<ISessaoUtilizador>(servicos => servicos.GetRequiredService<SessaoMaui>());

            // Quem é o utilizador, para o <AuthorizeView> (na Web, o ASP.NET Core já traz um; aqui é o nosso).
            builder.Services.AddScoped<AuthenticationStateProvider, EstadoAutenticacaoMaui>();
            builder.Services.AddAuthorizationCore();
            builder.Services.AddCascadingAuthenticationState();

#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
