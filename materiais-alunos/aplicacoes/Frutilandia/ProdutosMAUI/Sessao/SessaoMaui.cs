using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Maui.Storage;
using RCLAPI.DTOs;
using RCLAPI.Servicos;

namespace ProdutosMAUI.Sessao;

// A sessão no MAUI (B.7). Aqui não há servidor do frontend nem cookies: a app fala diretamente
// com a API, e guarda os tokens no SecureStorage do sistema operativo, que os cifra:
//   Android: Keystore · iOS: Keychain · Windows: DPAPI (ligado à conta do Windows).
// Outra app, ou alguém que copie os ficheiros da app, não os consegue ler.
// (O localStorage do BlazorWebView NÃO serve para isto: é texto simples, como num browser.)
// A lógica da renovação vem da SessaoBase (RCLAPI): é a mesma da Web.
public class SessaoMaui(IAutenticacaoApi autenticacao, ILogger<SessaoMaui> logger) : SessaoBase(autenticacao, logger)
{
    private const string Chave = "frutilandia.sessao";

    // A sessão em memória, para não ir ao SecureStorage em cada pedido.
    private SessaoGuardada? atual;
    private bool jaLida;

    protected override async Task<SessaoGuardada?> LerAsync()
    {
        // Só da primeira vez: lê o que ficou guardado (a app pode ter sido fechada com a sessão aberta).
        if (!jaLida)
        {
            jaLida = true;
            try
            {
                var json = await SecureStorage.Default.GetAsync(Chave);
                if (!string.IsNullOrEmpty(json) && JsonSerializer.Deserialize<SessaoDto>(json) is { } tokens)
                    atual = new SessaoGuardada(tokens);
            }
            catch (Exception)
            {
                // SecureStorage indisponível, ou dados estragados: começa sem sessão, em vez de rebentar.
                atual = null;
            }
        }
        return atual;
    }

    protected override async Task GuardarAsync(SessaoGuardada sessao)
    {
        // SecureStorage só guarda texto: os tokens vão em JSON.
        await SecureStorage.Default.SetAsync(Chave, JsonSerializer.Serialize(sessao.Tokens));
    }

    protected override Task ApagarAsync()
    {
        SecureStorage.Default.Remove(Chave);
        atual = null;
        AvisarMudanca();
        return Task.CompletedTask;
    }

    // Quem entrou (para o EstadoAutenticacaoMaui construir o "cartão de identidade"), ou null.
    public async Task<UtilizadorDto?> ObterUtilizadorAsync() => (await LerAsync())?.Tokens.Utilizador;

    // Entrar: chamado pela página Entrar do MAUI. Pede os tokens à API e guarda-os.
    public async Task<ResultadoApi> EntrarAsync(EntrarDto dados)
    {
        dados.Aplicacao = "MAUI";
        var resultado = await Autenticacao.EntrarAsync(dados);
        if (!resultado.Sucesso)
            return resultado;

        atual = new SessaoGuardada(resultado.Dados!);
        jaLida = true;
        await GuardarAsync(atual);

        // Avisa quem ouve o Mudou: o EstadoAutenticacaoMaui (o topo passa a "Olá, Ana")
        // e os estados dos favoritos e do carrinho (passam a guardar na conta).
        AvisarMudanca();
        return ResultadoApi.Ok();
    }

    // Sair: avisa a API (o refresh token deixa de valer) e apaga os tokens do dispositivo.
    public override async Task SairAsync()
    {
        var sessao = await LerAsync();
        if (sessao is not null)
            await Autenticacao.SairAsync(sessao.Tokens.RefreshToken);
        await ApagarAsync();
    }
}
