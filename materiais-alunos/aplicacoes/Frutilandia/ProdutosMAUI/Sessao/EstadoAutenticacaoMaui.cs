using Microsoft.AspNetCore.Components.Authorization;
using RCLAPI.Servicos;

namespace ProdutosMAUI.Sessao;

// Quem é o utilizador, para o <AuthorizeView> e o <AuthorizeRouteView> (B.7).
// Na Web, o ASP.NET Core já tem um AuthenticationStateProvider, que lê o cookie.
// No MAUI não há cookie: este diz "é a Ana" se a SessaoMaui tiver tokens, ou "ninguém" se não tiver.
// Assim, o mesmo TopBar (RCLComum) funciona nas duas apps sem saber a diferença.
public class EstadoAutenticacaoMaui : AuthenticationStateProvider, IDisposable
{
    private readonly SessaoMaui sessao;

    public EstadoAutenticacaoMaui(SessaoMaui sessao)
    {
        this.sessao = sessao;
        // Alguém entrou ou saiu: avisa os componentes (o <AuthorizeView> desenha-se outra vez).
        sessao.Mudou += Avisar;
    }

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        var utilizador = await sessao.ObterUtilizadorAsync();
        var principal = utilizador is null ? Identidade.Anonimo() : Identidade.De(utilizador, "MAUI");
        return new AuthenticationState(principal);
    }

    private void Avisar() => NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());

    public void Dispose() => sessao.Mudou -= Avisar;
}
