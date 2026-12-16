using RCLAPI.DTOs;

namespace RCLAPI.Servicos;

// Os favoritos de quem ainda não tem conta: só os ids, guardados no localStorage.
public class FavoritosLocais(IArmazenamentoLocal armazenamento, IProdutosApi produtosApi) : IFavoritosEstado
{
    private const string Chave = "frutilandia.favoritos";

    // HashSet: uma coleção sem repetidos, rápida a responder "este id está lá?".
    private HashSet<int> ids = [];

    // A leitura do localStorage, feita uma só vez (as chamadas seguintes esperam pela mesma).
    private Task? carregamento;

    public event Action? Mudou;

    public int Total => ids.Count;

    public Task CarregarAsync() => carregamento ??= LerAsync();

    private async Task LerAsync()
    {
        ids = await armazenamento.LerAsync<HashSet<int>>(Chave) ?? [];
        Mudou?.Invoke();
    }

    public bool EFavorito(int produtoId) => ids.Contains(produtoId);

    public async Task<ResultadoApi<bool>> AlternarAsync(int produtoId)
    {
        await CarregarAsync();

        // Remove devolve false se não estava lá: nesse caso, acrescenta.
        var ficouFavorito = !ids.Remove(produtoId);
        if (ficouFavorito)
            ids.Add(produtoId);

        await armazenamento.GuardarAsync(Chave, ids);
        Mudou?.Invoke();
        return ResultadoApi<bool>.Ok(ficouFavorito);
    }

    // Aula B (reconciliação): os ids guardados no dispositivo, para os juntar aos da conta...
    public async Task<List<int>> LerIdsAsync()
    {
        await CarregarAsync();
        return ids.ToList();
    }

    // ...e, depois de juntos, o dispositivo fica limpo: a conta passa a ser a única verdade.
    public async Task LimparAsync()
    {
        ids = [];
        await armazenamento.ApagarAsync(Chave);
        Mudou?.Invoke();
    }

    public async Task<ResultadoApi<List<ProdutoDto>>> ObterProdutosAsync()
    {
        await CarregarAsync();

        if (ids.Count == 0)
            return ResultadoApi<List<ProdutoDto>>.Ok([]);

        // Um só pedido (todos os produtos) e escolhem-se os favoritos.
        var resultado = await produtosApi.ObterTodosAsync();
        if (!resultado.Sucesso)
            return resultado;

        return ResultadoApi<List<ProdutoDto>>.Ok(resultado.Dados!.Where(p => ids.Contains(p.Id)).ToList());
    }
}
