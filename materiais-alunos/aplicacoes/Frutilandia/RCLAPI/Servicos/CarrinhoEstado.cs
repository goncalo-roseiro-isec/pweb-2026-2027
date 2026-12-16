using RCLAPI.DTOs;

namespace RCLAPI.Servicos;

// O carrinho, com dois destinos possíveis (B.10), como os favoritos:
//   sem sessão → no dispositivo (CarrinhoLocal, a classe da aula A);
//   com sessão → na conta (ICarrinhoApi, /api/carrinho).
// Na conta, as regras de stock são verificadas pela API (409 STOCK_INSUFICIENTE): a mensagem
// que o cliente vê é a que a API mandar ("Só temos 3 Kg de Kiwi.").
//
// A reconciliação: o visitante pôs 2 Kg de Kiwi no carrinho e entrou. Ao carregar com sessão,
// as linhas do dispositivo vão para POST /api/carrinho/sincronizar: a API soma-as às da conta
// (até ao stock, com avisos), e o dispositivo é limpo.
public class CarrinhoEstado : ICarrinhoEstado, IDisposable
{
    private readonly CarrinhoLocal local;
    private readonly ICarrinhoApi api;
    private readonly ISessaoUtilizador sessao;

    private bool naConta;
    // As linhas da conta, com o produto (e por isso o preço): chegam prontas da API.
    private List<ItemCarrinho> itens = [];
    private Task? carregamento;
    private readonly List<string> avisos = [];

    public event Action? Mudou;

    public CarrinhoEstado(CarrinhoLocal local, ICarrinhoApi api, ISessaoUtilizador sessao)
    {
        this.local = local;
        this.api = api;
        this.sessao = sessao;
        local.Mudou += AvisarSeLocal;
        sessao.Mudou += Recarregar;
    }

    public int Total => naConta ? itens.Count : local.Total;

    public decimal? Valor => naConta ? itens.Sum(i => i.Subtotal) : local.Valor;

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

        // Com sessão: havia um carrinho no dispositivo? Junta-se ao da conta (reconciliação).
        var doDispositivo = await local.LerLinhasAsync();
        var resultado = doDispositivo.Count > 0
            ? await api.SincronizarAsync(doDispositivo)
            : await api.ObterAsync();

        if (resultado.Sucesso)
        {
            itens = resultado.Dados!.Itens;
            if (doDispositivo.Count > 0)
            {
                // Só se limpa o dispositivo depois de a API ter guardado: se falhar, nada se perde.
                await local.LimparAsync();
                avisos.Add("O carrinho deste dispositivo juntou-se ao da tua conta.");
            }
            avisos.AddRange(resultado.Dados!.Avisos);
        }
        else
        {
            avisos.Add(resultado.Mensagem!);
        }

        Mudou?.Invoke();
    }

    public int QuantidadeDe(int produtoId) =>
        naConta
            ? itens.FirstOrDefault(i => i.Produto.Id == produtoId)?.Quantidade ?? 0
            : local.QuantidadeDe(produtoId);

    public async Task<ResultadoApi> DefinirAsync(ProdutoDto produto, int quantidade)
    {
        await CarregarAsync();
        if (!naConta)
            return await local.DefinirAsync(produto, quantidade);

        var resultado = await api.DefinirAsync(produto.Id, quantidade);
        if (!resultado.Sucesso)
            return resultado;

        // A API aceitou: atualiza a cópia em memória (sem pedir o carrinho todo outra vez).
        var posicao = itens.FindIndex(i => i.Produto.Id == produto.Id);
        if (posicao >= 0)
            itens[posicao] = new ItemCarrinho(produto, quantidade);
        else
            itens.Add(new ItemCarrinho(produto, quantidade));

        Mudou?.Invoke();
        return resultado;
    }

    public async Task RemoverAsync(int produtoId)
    {
        await CarregarAsync();
        if (!naConta)
        {
            await local.RemoverAsync(produtoId);
            return;
        }

        var resultado = await api.RemoverAsync(produtoId);
        if (resultado.Sucesso && itens.RemoveAll(i => i.Produto.Id == produtoId) > 0)
            Mudou?.Invoke();
    }

    public async Task<ResultadoApi<CarrinhoDetalhe>> ObterDetalheAsync()
    {
        await CarregarAsync();
        if (!naConta)
            return await local.ObterDetalheAsync();

        // A API já corrige o carrinho ao stock atual e manda os avisos.
        var resultado = await api.ObterAsync();
        if (resultado.Sucesso)
        {
            itens = resultado.Dados!.Itens;
            Mudou?.Invoke();
        }
        return resultado;
    }

    public List<string> RetirarAvisos()
    {
        var copia = avisos.ToList();
        avisos.Clear();
        return copia;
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
