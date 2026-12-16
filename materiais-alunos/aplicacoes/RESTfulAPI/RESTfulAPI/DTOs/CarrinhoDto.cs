using System.ComponentModel.DataAnnotations;

namespace RESTfulAPI.DTOs;

// Os DTOs do carrinho (ficha 8, aula B). Os mesmos nomes do lado da FrutiLândia (RCLAPI).

// Uma linha, pronta a mostrar: o produto com os dados ATUAIS (preço, stock), a quantidade e o subtotal.
// O preço não se guarda no carrinho: vem sempre do produto.
/// <summary>Uma linha do carrinho.</summary>
public record ItemCarrinhoDto(ProdutoDto Produto, int Quantidade)
{
    public decimal Subtotal => Produto.Preco * Quantidade;
}

// O carrinho: as linhas, o total, e os avisos de quantidades ajustadas
// (por exemplo, "Só temos 3 Kg de Kiwi. Ajustámos a quantidade.").
/// <summary>O carrinho de quem fez o pedido.</summary>
public record CarrinhoDto(List<ItemCarrinhoDto> Itens, List<string> Avisos)
{
    public decimal Total => Itens.Sum(i => i.Subtotal);
}

// O que entra no PUT /api/carrinho/{produtoId}: a quantidade que se quer (não "mais x").
/// <summary>A quantidade pretendida.</summary>
public class QuantidadeDto
{
    /// <summary>A quantidade (inteira) que fica no carrinho.</summary>
    /// <example>2</example>
    [Range(1, 9999, ErrorMessage = "A quantidade tem de estar entre 1 e 9999.")]
    public int Quantidade { get; set; }
}

// Uma linha do carrinho que estava no dispositivo, para o POST /api/carrinho/sincronizar.
/// <summary>Uma linha do carrinho de visitante.</summary>
public class LinhaCarrinhoDto
{
    /// <example>7</example>
    [Range(1, int.MaxValue, ErrorMessage = "O produto não é válido.")]
    public int ProdutoId { get; set; }

    /// <example>2</example>
    [Range(1, 9999, ErrorMessage = "A quantidade tem de estar entre 1 e 9999.")]
    public int Quantidade { get; set; }
}
