using System.Globalization;
using RCLAPI.DTOs;

namespace RCLAPI.Servicos;

// O carrinho de quem ainda não tem conta: ids e quantidades no localStorage.
// As regras de stock aplicam-se aqui para o cliente perceber logo o que se passa;
// a validação a sério é na API, quando o carrinho for para a conta (aula B) e na encomenda (aula C).
public class CarrinhoLocal(IArmazenamentoLocal armazenamento, IProdutosApi produtosApi) : ICarrinhoEstado
{
    private const string Chave = "frutilandia.carrinho";
    private static readonly CultureInfo Portugues = CultureInfo.GetCultureInfo("pt-PT");

    private List<LinhaCarrinho> linhas = [];
    private Task? carregamento;

    // Os preços que já conhecemos (id do produto → preço). Ficam só em memória:
    // no localStorage continua a guardar-se apenas o id e a quantidade.
    private Dictionary<int, decimal> precos = [];

    public event Action? Mudou;

    public int Total => linhas.Count;

    // Só dá para somar se soubermos o preço de TODAS as linhas.
    public decimal? Valor =>
        linhas.All(l => precos.ContainsKey(l.ProdutoId))
            ? linhas.Sum(l => precos[l.ProdutoId] * l.Quantidade)
            : null;

    public Task CarregarAsync() => carregamento ??= LerAsync();

    private async Task LerAsync()
    {
        linhas = await armazenamento.LerAsync<List<LinhaCarrinho>>(Chave) ?? [];
        Mudou?.Invoke();

        // Havia coisas no carrinho: pede os preços atuais à API (um só pedido).
        // Se a API não responder, o Valor fica null e o topo mostra só o contador.
        if (linhas.Count > 0)
        {
            var resultado = await produtosApi.ObterTodosAsync();
            if (resultado.Sucesso)
            {
                precos = resultado.Dados!.ToDictionary(p => p.Id, p => p.Preco);
                Mudou?.Invoke();
            }
        }
    }

    public int QuantidadeDe(int produtoId) =>
        linhas.FirstOrDefault(l => l.ProdutoId == produtoId)?.Quantidade ?? 0;

    public async Task<ResultadoApi> DefinirAsync(ProdutoDto produto, int quantidade)
    {
        await CarregarAsync();

        var maximo = ICarrinhoEstado.Maximo(produto);
        if (maximo == 0)
            return ResultadoApi.Falha("PRODUTO_INDISPONIVEL", $"{produto.Nome}: de momento não está à venda.");
        if (quantidade < 1)
            return ResultadoApi.Falha("QUANTIDADE_INVALIDA", "A quantidade tem de ser pelo menos 1.");
        if (quantidade > maximo)
            return ResultadoApi.Falha("STOCK_INSUFICIENTE", $"Só temos {maximo} {produto.ModoEntrega?.Nome ?? "unidades"} de {produto.Nome}.");

        // Tira a linha antiga (se houver) e põe a nova. O preço vem no produto: fica a saber-se.
        linhas.RemoveAll(l => l.ProdutoId == produto.Id);
        linhas.Add(new LinhaCarrinho(produto.Id, quantidade));
        precos[produto.Id] = produto.Preco;
        await GuardarAsync();
        return ResultadoApi.Ok();
    }

    public async Task RemoverAsync(int produtoId)
    {
        await CarregarAsync();
        if (linhas.RemoveAll(l => l.ProdutoId == produtoId) > 0)
            await GuardarAsync();
    }

    public async Task<ResultadoApi<CarrinhoDetalhe>> ObterDetalheAsync()
    {
        await CarregarAsync();

        if (linhas.Count == 0)
            return ResultadoApi<CarrinhoDetalhe>.Ok(new CarrinhoDetalhe([], []));

        var resultado = await produtosApi.ObterTodosAsync();
        if (!resultado.Sucesso)
            return ResultadoApi<CarrinhoDetalhe>.Falha(resultado.Codigo!, resultado.Mensagem!);

        var produtos = resultado.Dados!.ToDictionary(p => p.Id);
        precos = resultado.Dados!.ToDictionary(p => p.Id, p => p.Preco);
        var itens = new List<ItemCarrinho>();
        var avisos = new List<string>();
        var corrigidas = new List<LinhaCarrinho>();

        foreach (var linha in linhas)
        {
            // O produto foi apagado na Gestão de Loja.
            if (!produtos.TryGetValue(linha.ProdutoId, out var produto))
            {
                avisos.Add("Um produto do teu carrinho já não existe na loja e foi retirado.");
                continue;
            }

            var maximo = ICarrinhoEstado.Maximo(produto);
            if (maximo == 0)
            {
                avisos.Add($"{produto.Nome} deixou de estar à venda e foi retirado do carrinho.");
                continue;
            }

            var quantidade = linha.Quantidade;
            if (quantidade > maximo)
            {
                avisos.Add($"Só temos {maximo.ToString(Portugues)} {produto.ModoEntrega?.Nome ?? "unidades"} de {produto.Nome}. Ajustámos a quantidade.");
                quantidade = maximo;
            }

            itens.Add(new ItemCarrinho(produto, quantidade));
            corrigidas.Add(new LinhaCarrinho(produto.Id, quantidade));
        }

        // Se alguma coisa foi corrigida, o carrinho guardado também é corrigido.
        // Se não, avisa na mesma: os preços podem ter mudado e o valor do topo tem de acompanhar.
        if (avisos.Count > 0)
        {
            linhas = corrigidas;
            await GuardarAsync();
        }
        else
        {
            Mudou?.Invoke();
        }

        return ResultadoApi<CarrinhoDetalhe>.Ok(new CarrinhoDetalhe(itens, avisos));
    }

    // Aula B (reconciliação): as linhas guardadas no dispositivo, para as juntar ao carrinho da conta...
    public async Task<List<LinhaCarrinho>> LerLinhasAsync()
    {
        await CarregarAsync();
        return linhas.ToList();
    }

    // ...e, depois de juntas, o dispositivo fica limpo.
    public async Task LimparAsync()
    {
        linhas = [];
        precos = [];
        await armazenamento.ApagarAsync(Chave);
        Mudou?.Invoke();
    }

    private async Task GuardarAsync()
    {
        await armazenamento.GuardarAsync(Chave, linhas);
        Mudou?.Invoke();
    }
}
