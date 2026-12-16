using System.ComponentModel.DataAnnotations;

namespace RESTfulAPI.Entities;

// Copiada da Gestão de Loja (ficha 8, A.7): o esquema é dela; aqui só se descreve. Só muda o namespace.
// Uma linha do carrinho de um cliente (ficha 8): uma linha da tabela CarrinhoItens.
// O carrinho fica na base de dados para o cliente o encontrar em qualquer dispositivo.
// Não guarda o preço: o preço é sempre o atual, lido do produto.
public class CarrinhoItem
{
    public int Id { get; set; }

    [StringLength(450)]
    public string UtilizadorId { get; set; } = "";

    public int ProdutoId { get; set; }
    public Produto produto { get; set; } = null!;

    // Quantidade inteira (2 kg, 3 unidades). Um índice único (no ApplicationDbContext)
    // garante uma só linha por cliente e produto: pôr mais do mesmo produto muda esta quantidade.
    [Range(1, 9999, ErrorMessage = "A quantidade tem de estar entre 1 e 9999.")]
    public int Quantidade { get; set; }

    public DateTime DataAdicao { get; set; } = DateTime.UtcNow;
}
