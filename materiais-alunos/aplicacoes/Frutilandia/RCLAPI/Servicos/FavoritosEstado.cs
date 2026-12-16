using RCLAPI.DTOs;

namespace RCLAPI.Servicos;

// Os favoritos, com dois destinos possíveis (B.10):
//   sem sessão → no dispositivo (FavoritosLocais, a classe da aula A);
//   com sessão → na conta (IFavoritosApi, /api/favoritos), iguais em todos os dispositivos.
// Os componentes (BotaoFavorito, TopBar, página Favoritos) pedem IFavoritosEstado e não sabem qual é.
//
// A reconciliação: um visitante marcou 3 favoritos e depois entrou. Ao carregar com sessão,
// os 3 do dispositivo são enviados para POST /api/favoritos/sincronizar (a API junta-os aos da conta),
// e o dispositivo é limpo. A partir daí, a conta é a única verdade.
public class FavoritosEstado : IFavoritosEstado, IDisposable
{
    private readonly FavoritosLocais local;
    private readonly IFavoritosApi api;
    private readonly ISessaoUtilizador sessao;

    // true: há sessão, os favoritos estão na conta.
    private bool naConta;
    // Os ids dos favoritos da conta (com sessão).
    private HashSet<int> ids = [];
    private Task? carregamento;

    public event Action? Mudou;

    public FavoritosEstado(FavoritosLocais local, IFavoritosApi api, ISessaoUtilizador sessao)
    {
        this.local = local;
        this.api = api;
        this.sessao = sessao;

        // O dispositivo mudou (sem sessão): passa o aviso a quem estiver a ouvir.
        local.Mudou += AvisarSeLocal;
        // Alguém entrou ou saiu (no MAUI): lê tudo outra vez, do destino certo.
        sessao.Mudou += Recarregar;
    }

    public int Total => naConta ? ids.Count : local.Total;

    public Task CarregarAsync() => carregamento ??= LerAsync();

    private async Task LerAsync()
    {
        naConta = await sessao.ObterTokenAsync() is not null;

        if (!naConta)
        {
            await local.CarregarAsync();
            Mudou?.Invoke();
            return;
        }

        // Com sessão: havia favoritos no dispositivo? Juntam-se aos da conta (reconciliação).
        var doDispositivo = await local.LerIdsAsync();
        var resultado = doDispositivo.Count > 0
            ? await api.SincronizarAsync(doDispositivo)
            : await api.ObterAsync();

        if (resultado.Sucesso)
        {
            ids = resultado.Dados!.Select(p => p.Id).ToHashSet();
            // Só se limpa o dispositivo depois de a API ter guardado: se falhar, nada se perde.
            if (doDispositivo.Count > 0)
                await local.LimparAsync();
        }

        Mudou?.Invoke();
    }

    public bool EFavorito(int produtoId) => naConta ? ids.Contains(produtoId) : local.EFavorito(produtoId);

    public async Task<ResultadoApi<bool>> AlternarAsync(int produtoId)
    {
        await CarregarAsync();
        if (!naConta)
            return await local.AlternarAsync(produtoId);

        var ficaFavorito = !ids.Contains(produtoId);
        var resultado = ficaFavorito ? await api.AdicionarAsync(produtoId) : await api.RemoverAsync(produtoId);
        if (!resultado.Sucesso)
            return ResultadoApi<bool>.Falha(resultado.Codigo!, resultado.Mensagem!);

        if (ficaFavorito)
            ids.Add(produtoId);
        else
            ids.Remove(produtoId);

        Mudou?.Invoke();
        return ResultadoApi<bool>.Ok(ficaFavorito);
    }

    public async Task<ResultadoApi<List<ProdutoDto>>> ObterProdutosAsync()
    {
        await CarregarAsync();
        if (!naConta)
            return await local.ObterProdutosAsync();

        // Na conta, a API já devolve os produtos (com os dados atuais).
        var resultado = await api.ObterAsync();
        if (resultado.Sucesso)
            ids = resultado.Dados!.Select(p => p.Id).ToHashSet();
        return resultado;
    }

    private void AvisarSeLocal()
    {
        if (!naConta)
            Mudou?.Invoke();
    }

    private void Recarregar()
    {
        carregamento = null;
        _ = CarregarAsync();
    }

    public void Dispose()
    {
        local.Mudou -= AvisarSeLocal;
        sessao.Mudou -= Recarregar;
    }
}
