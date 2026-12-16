using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using RCLAPI.Servicos;

namespace ProdutosBlazor.Sessao;

// A sessão na Web (B.6). Os tokens estão no cofre (ArmazemSessoes), na memória deste servidor;
// o número da gaveta está no cookie, e o ASP.NET Core já o pôs nas claims do utilizador.
// Scoped: uma por ligação do browser (separador). A lógica da renovação vem da SessaoBase (RCLAPI).
public class SessaoWeb(
    AuthenticationStateProvider estadoAutenticacao,
    ArmazemSessoes armazem,
    NavigationManager navegacao,
    IAutenticacaoApi autenticacao,
    ILogger<SessaoWeb> logger) : SessaoBase(autenticacao, logger)
{
    // O número da gaveta, lido das claims do cookie (null: é um visitante).
    private async Task<string?> NumeroAsync()
    {
        var estado = await estadoAutenticacao.GetAuthenticationStateAsync();
        return estado.User.FindFirst(Identidade.ClaimSessao)?.Value;
    }

    protected override async Task<SessaoGuardada?> LerAsync()
    {
        var numero = await NumeroAsync();
        return numero is null ? null : armazem.Obter(numero);
    }

    // Os tokens novos já foram escritos no objeto que está no cofre (é o mesmo objeto): nada a fazer.
    protected override Task GuardarAsync(SessaoGuardada sessao) => Task.CompletedTask;

    protected override async Task ApagarAsync()
    {
        var numero = await NumeroAsync();
        if (numero is not null)
            armazem.Remover(numero);

        // Neste separador passa a não haver ninguém: o topo volta a mostrar "Entrar".
        // O cookie ainda está no browser, mas no próximo pedido HTTP o ArmazemSessoes.ValidarCookieAsync
        // vê que a gaveta já não existe e apaga-o.
        if (estadoAutenticacao is IHostEnvironmentAuthenticationStateProvider anfitriao)
            anfitriao.SetAuthenticationState(Task.FromResult(new AuthenticationState(Identidade.Anonimo())));

        // Os favoritos e o carrinho deste separador passam a ser os do dispositivo.
        AvisarMudanca();
    }

    // Sair: um pedido HTTP normal para /conta/sair (forceLoad: true), porque o cookie só se apaga
    // na resposta a um pedido HTTP. Um clique numa página interativa viaja pelo SignalR, sem resposta HTTP.
    public override Task SairAsync()
    {
        navegacao.NavigateTo("conta/sair", forceLoad: true);
        return Task.CompletedTask;
    }
}
