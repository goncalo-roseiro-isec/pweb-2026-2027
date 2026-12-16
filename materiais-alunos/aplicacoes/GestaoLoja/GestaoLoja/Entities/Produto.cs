using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace GestaoLoja.Entities;

// Um produto da loja.
// Cada objeto desta classe corresponde a uma linha da tabela Produtos.
// IValidatableObject (extra da ficha 5): a classe tem um método Validate com as regras
// que envolvem mais de um campo. O formulário e a API chamam-no ao validar.
public class Produto : IValidatableObject
{
    // Chave primária, atribuída pela base de dados.
    public int Id { get; set; }

    // Nome do produto: obrigatório, até 100 caracteres.
    [StringLength(100)]
    [Required]
    public string? Nome { get; set; }

    // Descrição do produto: obrigatória, até 200 caracteres.
    [StringLength(200)]
    [Required]
    public string? Detalhe { get; set; }

    // Nome do ficheiro da imagem, até 200 caracteres.
    [StringLength(200)]
    public string? UrlImagem { get; set; }

    // A imagem em si, guardada na base de dados como bytes (varbinary).
    public byte[]? Imagem { get; set; }

    // Preço. [Column] fixa o tipo da coluna: 10 dígitos no total, 2 decimais.
    // Para dinheiro usa-se decimal, e não double, para não haver erros de arredondamento.
    // [Range] (extra da ficha 5): o preço tem de ser maior do que zero.
    [Required]
    [Column(TypeName = "decimal(10,2)")]
    [Range(0.01, 99999999.99, ErrorMessage = "O preço tem de ser maior do que zero.")]
    public decimal Preco { get; set; }

    // O produto está em promoção?
    public bool Promocao { get; set; }

    // O produto está entre os mais vendidos?
    public bool MaisVendido { get; set; }

    // Quantidade em stock. Sem [Column], o EF Core usa decimal(18,2).
    // [Range] (extra da ficha 5): o stock não pode ser negativo.
    [Range(0, 9999999, ErrorMessage = "O stock não pode ser negativo.")]
    public decimal EmStock { get; set; }

    // O produto está disponível para venda?
    public bool Disponivel { get; set; }

    // Ficha 8: a taxa de IVA do produto, em percentagem: um dos valores da classe TaxasIva.
    // O Preco já inclui o IVA; a taxa serve para a encomenda calcular o resumo fiscal
    // (quanto é base e quanto é imposto). Começa na Reduzida. A regra está no Validate, mais abaixo.
    public int TaxaIva { get; set; } = TaxasIva.Reduzida;

    // Origem do produto. Opcional.
    public string? Origem { get; set; }

    // Relação com Categoria (obrigatória).
    // É obrigatória porque a chave estrangeira é int, que não aceita NULL:
    // um produto não pode ser gravado sem categoria. Na loja, todo o produto
    // pertence a uma categoria. Apagar uma categoria apaga os seus produtos.
    public int CategoriaId { get; set; }
    // Navegação de referência: o objeto Categoria a que o produto pertence.
    public Categoria categoria { get; set; }

    // Relação com ModoEntrega (opcional).
    // É opcional porque a chave estrangeira é int?, que aceita NULL:
    // um produto pode ser gravado sem modo de entrega e recebê-lo mais tarde.
    // Apagar um modo de entrega não apaga os produtos.
    // [JsonIgnore]: a chave fica de fora quando o produto é convertido em JSON.
    [JsonIgnore]
    public int? ModoEntregaId { get; set; }
    // Navegação de referência: o objeto ModoEntrega do produto.
    public ModoEntrega modoentrega { get; set; }

    // Regras que envolvem mais de um campo (extra da ficha 5).
    // Corre depois das regras de cada campo ([Required], [Range], ...), se essas passarem.
    // Cada yield return é um erro: o texto e o campo onde o formulário o mostra.
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        // Não faz sentido estar disponível para venda sem stock.
        if (Disponivel && EmStock <= 0)
        {
            yield return new ValidationResult(
                "Um produto sem stock não pode estar disponível para venda.",
                [nameof(Disponivel)]);
        }

        // Ficha 8: só as taxas da classe TaxasIva (um [Range] deixava passar 10).
        if (!TaxasIva.Todas.Contains(TaxaIva))
        {
            yield return new ValidationResult(
                $"A taxa de IVA tem de ser uma destas: {string.Join(", ", TaxasIva.Todas)} %.",
                [nameof(TaxaIva)]);
        }
    }
}