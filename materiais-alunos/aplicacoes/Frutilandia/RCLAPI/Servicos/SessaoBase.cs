using Microsoft.Extensions.Logging;
using RCLAPI.DTOs;

namespace RCLAPI.Servicos;

// Uma sessão guardada: os tokens, e um "trinco" (SemaphoreSlim) para as renovações.
// O trinco existe porque podem falhar vários pedidos ao mesmo tempo (a Home pede categorias
// e produtos em paralelo). Sem ele, cada pedido tentava renovar com o MESMO refresh token;
// o primeiro conseguia, e os outros eram recusados, porque cada refresh token só serve uma vez.
// Com ele, só um renova; os outros esperam e depois usam o token novo.
public class SessaoGuardada(SessaoDto tokens)
{
    public SessaoDto Tokens { get; set; } = tokens;

    // SemaphoreSlim(1, 1): só deixa passar um de cada vez.
    public SemaphoreSlim Trinco { get; } = new(1, 1);
}

// O que as duas sessões (Web e MAUI) têm em comum: a lógica da renovação.
// O que muda de plataforma para plataforma (onde se guarda) fica para as classes filhas:
// os três métodos abstract, que cada uma escreve à sua maneira.
public abstract class SessaoBase(IAutenticacaoApi autenticacao, ILogger logger) : ISessaoUtilizador
{
    // Os pedidos de /api/auth. protected: as classes filhas também os usam (o MAUI, para entrar e sair).
    protected IAutenticacaoApi Autenticacao { get; } = autenticacao;

    public event Action? Mudou;

    // As classes filhas chamam isto quando alguém entra ou a sessão acaba.
    // (Um evento só pode ser disparado pela classe que o declara: daí este método.)
    protected void AvisarMudanca() => Mudou?.Invoke();

    // A sessão deste utilizador, onde quer que esteja guardada (null: ninguém entrou).
    protected abstract Task<SessaoGuardada?> LerAsync();

    // Os tokens mudaram (renovação): guardar os novos.
    protected abstract Task GuardarAsync(SessaoGuardada sessao);

    // A sessão acabou (a renovação foi recusada): apagar tudo deste dispositivo.
    protected abstract Task ApagarAsync();

    public abstract Task SairAsync();

    public async Task<string?> ObterTokenAsync() => (await LerAsync())?.Tokens.TokenAcesso;

    public async Task<ResultadoApi> RenovarAsync(string tokenQueFalhou)
    {
        var sessao = await LerAsync();
        if (sessao is null)
            return SessaoTerminou();

        // Espera pela sua vez (se outro pedido estiver a renovar, fica aqui até ele acabar).
        await sessao.Trinco.WaitAsync();
        try
        {
            // Enquanto esperava, outro pedido pode já ter renovado: o token guardado já não é o que falhou.
            if (sessao.Tokens.TokenAcesso != tokenQueFalhou)
                return ResultadoApi.Ok();

            var resultado = await Autenticacao.RenovarAsync(sessao.Tokens.RefreshToken);
            if (resultado.Sucesso)
            {
                sessao.Tokens = resultado.Dados!;
                await GuardarAsync(sessao);
                logger.LogInformation("Token renovado para {Email}; o novo expira às {Hora:HH:mm:ss} (UTC).",
                    sessao.Tokens.Utilizador.Email, sessao.Tokens.ExpiraEm);
                return ResultadoApi.Ok();
            }

            // Sem rede: não se apaga a sessão (o refresh token pode continuar a valer).
            if (resultado.Codigo is MensagensErro.SemLigacao or MensagensErro.SemResposta)
                return resultado;

            // A API recusou o refresh token (expirou, já foi usado, a conta foi suspensa): acabou.
            logger.LogInformation("Renovação recusada ({Codigo}): a sessão de {Email} terminou.",
                resultado.Codigo, sessao.Tokens.Utilizador.Email);
            await ApagarAsync();
            return SessaoTerminou();
        }
        finally
        {
            // finally: o trinco abre-se sempre, mesmo que alguma coisa acima rebente.
            sessao.Trinco.Release();
        }
    }

    private static ResultadoApi SessaoTerminou() =>
        ResultadoApi.Falha("NAO_AUTENTICADO", MensagensErro.Traduzir("NAO_AUTENTICADO"));
}
