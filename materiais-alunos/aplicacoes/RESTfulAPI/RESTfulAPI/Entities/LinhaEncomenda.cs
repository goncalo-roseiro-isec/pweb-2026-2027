using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RESTfulAPI.Entities;

// Copiada da Gestão de Loja (ficha 8): o esquema é dela; aqui só se descreve. Só muda o namespace.
// Uma linha de uma encomenda (ficha 8): um produto, a quantidade e o preço NAQUELE MOMENTO.
// É um "snapshot": copia o nome, o detalhe, o modo de entrega, o preço e a taxa de IVA.
// Se a loja mudar o preço amanhã, ou apagar o produto, esta linha não muda.
public class LinhaEncomenda
{
    public int Id { get; set; }

    public int EncomendaId { get; set; }
    public Encomenda encomenda { get; set; } = null!;

    // O produto original, se ainda existir. int?: se o produto for apagado,
    // a base de dados põe NULL aqui (SetNull) e a linha continua com a cópia dos dados.
    public int? ProdutoId { get; set; }
    public Produto? produto { get; set; }

    // A cópia dos dados do produto.
    [StringLength(100)]
    public string NomeProduto { get; set; } = "";

    [StringLength(200)]
    public string DetalheProduto { get; set; } = "";

    [StringLength(100)]
    public string? ModoEntregaNome { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal PrecoUnitario { get; set; }

    public int TaxaIva { get; set; }

    // Aula C: o que o cliente pediu e o que a loja conseguiu confirmar (o stock que havia).
    // Pediu 5 Kg e só havia 3: QuantidadePedida = 5, QuantidadeConfirmada = 3.
    // Sem stock nenhum: QuantidadeConfirmada = 0. A linha fica, para o cliente ver o que faltou.
    public int QuantidadePedida { get; set; }

    public int QuantidadeConfirmada { get; set; }

    // PrecoUnitario × QuantidadeConfirmada (com IVA): só se paga o que foi confirmado.
    [Column(TypeName = "decimal(10,2)")]
    public decimal TotalLinha { get; set; }
}
