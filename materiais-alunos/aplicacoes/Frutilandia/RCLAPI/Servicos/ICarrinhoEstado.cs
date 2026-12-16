using RCLAPI.DTOs;

namespace RCLAPI.Servicos;

// Uma linha do carrinho, como se guarda: só o id do produto e a quantidade.
// (O preço e o nome não se guardam: vêm sempre frescos da API.)
public record LinhaCarrinho(int ProdutoId, int Quantidade);

// Uma linha do carrinho pronta a mostrar: o produto (da API), a quantidade e o subtotal.
public record ItemCarrinho(ProdutoDto Produto, int Quantidade)
{
    public decimal Subtotal => Produto.Preco * Quantidade;
}

// O carrinho completo para a página Carrinho: as linhas e os avisos
// (por exemplo, "Só temos 3 Kg de Kiwi. Ajustámos a quantidade.").
public record CarrinhoDetalhe(List<ItemCarrinho> Itens, List<string> Avisos)
{
    public decimal Total => Itens.Sum(i => i.Subtotal);
}

// O carrinho, partilhado por toda a app (botões, contador do topo, página Carrinho).
// Como nos favoritos: na aula A guardava no dispositivo (CarrinhoLocal); na aula B, com sessão
// iniciada, guarda na conta (CarrinhoEstado escolhe o destino).
public interface ICarrinhoEstado
{
    event Action? Mudou;

    // Quantos produtos diferentes há no carrinho (para o contador do topo).
    int Total { get; }

    // Quanto custa o carrinho, com os preços atuais (para mostrar ao lado do contador).
    // null quando ainda não se sabem os preços (por exemplo, a API não respondeu).
    decimal? Valor { get; }

    Task CarregarAsync();

    // A quantidade deste produto no carrinho (0 se não estiver).
    int QuantidadeDe(int produtoId);

    // A quantidade máxima que se pode pôr no carrinho: o stock, arredondado para baixo.
    static int Maximo(ProdutoDto produto) => produto.Disponivel ? (int)Math.Floor(produto.EmStock) : 0;

    // Põe o produto no carrinho com esta quantidade (ou muda a que lá está).
    // Recusa produtos indisponíveis e quantidades acima do stock, com uma mensagem clara.
    Task<ResultadoApi> DefinirAsync(ProdutoDto produto, int quantidade);

    Task RemoverAsync(int produtoId);

    // As linhas com os dados atuais da API. Se o stock baixou ou o produto deixou de estar
    // à venda, corrige o carrinho e explica porquê (Avisos).
    Task<ResultadoApi<CarrinhoDetalhe>> ObterDetalheAsync();

    // Aula B: avisos para mostrar uma vez (por exemplo, da reconciliação ao entrar:
    // "Só temos 3 Kg de Kiwi: o carrinho ficou com 3."). Quem os lê, tira-os: não se repetem.
    // "=> []": implementação por omissão. O CarrinhoLocal não tem avisos destes e não precisa de a escrever.
    List<string> RetirarAvisos() => [];
}
