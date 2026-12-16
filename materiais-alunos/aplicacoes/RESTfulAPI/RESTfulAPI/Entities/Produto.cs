using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RESTfulAPI.Entities;

// Um produto da loja: uma linha da tabela Produtos.
// Igual à classe da Gestão de Loja (ficha 5, com o extra), sem o [JsonIgnore].
// Implementa IValidatableObject para poder ter uma regra que envolve dois campos (ver Validate, no fim).
public class Produto : IValidatableObject
{
    // Chave primária, atribuída pela base de dados.
    public int Id { get; set; }

    // Nome do produto: obrigatório, até 100 caracteres, único (índice no AppDbContext).
    [StringLength(100)]
    [Required]
    public string? Nome { get; set; }

    // Descrição curta, obrigatória, até 200 caracteres.
    [StringLength(200)]
    [Required]
    public string? Detalhe { get; set; }

    // Nome do ficheiro da imagem (por exemplo "manga.png"). Não vai no JSON.
    [StringLength(200)]
    public string? UrlImagem { get; set; }

    // A imagem em si, em bytes (varbinary). Nos DTOs vai no JSON, em Base64.
    public byte[]? Imagem { get; set; }

    // Preço: decimal(10,2) na base de dados (dez dígitos, dois depois da vírgula), maior do que zero.
    // Usa-se decimal, e não double, para dinheiro: o double tem erros de arredondamento.
    [Required]
    [Column(TypeName = "decimal(10,2)")]
    [Range(0.01, 99999999.99, ErrorMessage = "O preço tem de ser maior do que zero.")]
    public decimal Preco { get; set; }

    // Está em promoção? (sim ou não; na base de dados, bit 1 ou 0)
    public bool Promocao { get; set; }

    // Aparece na lista dos mais vendidos?
    public bool MaisVendido { get; set; }

    // Quantidade em stock (pode ter casas decimais: 2,5 kg).
    // A coluna já é decimal(18,2) na base de dados (o tipo que o EF Core usou na Gestão de Loja).
    // Dizê-lo aqui evita o aviso "No store type was specified for the decimal property".
    [Column(TypeName = "decimal(18,2)")]
    [Range(0, 9999999, ErrorMessage = "O stock não pode ser negativo.")]
    public decimal EmStock { get; set; }

    // Está à venda? Só pode estar se houver stock (regra no Validate, mais abaixo).
    public bool Disponivel { get; set; }

    // Ficha 8: a taxa de IVA, em percentagem: um dos valores da classe TaxasIva. O Preco já a inclui.
    // Igual à Gestão de Loja (onde a coluna foi criada, na migration FavoritosCarrinhoEncomendas).
    public int TaxaIva { get; set; } = TaxasIva.Reduzida;

    // País ou região de origem (texto livre, opcional).
    public string? Origem { get; set; }

    // Relação com Categoria (obrigatória): chave estrangeira int, que nunca fica vazia.
    public int CategoriaId { get; set; }
    // Navegação de referência: o objeto Categoria. Só vem preenchido com um Include no Repository.
    // O "= null!" diz ao compilador: confia, o EF Core preenche isto.
    public Categoria categoria { get; set; } = null!;

    // Relação com ModoEntrega (opcional): chave estrangeira int?, que pode ficar vazia (null).
    public int? ModoEntregaId { get; set; }
    // Navegação de referência: o objeto ModoEntrega, ou null se o produto não tiver modo.
    public ModoEntrega? modoentrega { get; set; }

    // Regra que envolve dois campos (extra da ficha 5): um atributo como [Range] só vê um campo,
    // por isso esta regra escreve-se aqui. A validação só chama este método se os atributos passarem todos.
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Disponivel && EmStock <= 0)
        {
            // yield return: devolve um erro e continua (podia haver mais regras a seguir).
            // [nameof(Disponivel)] diz a que campo pertence o erro.
            yield return new ValidationResult(
                "Um produto sem stock não pode estar disponível para venda.",
                [nameof(Disponivel)]);
        }
    }
}
