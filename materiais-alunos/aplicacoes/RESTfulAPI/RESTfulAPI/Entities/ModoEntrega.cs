using System.ComponentModel.DataAnnotations;

namespace RESTfulAPI.Entities;

// A forma como um produto é vendido: ao quilo, ao litro, à unidade, em pack.
// Uma linha da tabela ModosEntrega.
// Igual à classe da Gestão de Loja, sem o [JsonIgnore]: na API, as entidades
// nunca são convertidas em JSON (quem viaja são os DTOs).
public class ModoEntrega
{
    // Chave primária, atribuída pela base de dados.
    public int Id { get; set; }

    // Nome do modo de entrega (por exemplo "Ao quilo"): obrigatório, até 100 caracteres, único.
    [StringLength(100)]
    [Required]
    public string? Nome { get; set; }

    // Texto opcional com mais informação (por exemplo "Preço por kg").
    [StringLength(200)]
    public string? Detalhe { get; set; }

    // Navegação de coleção: os produtos que usam este modo de entrega.
    // Não é uma coluna: o EF Core preenche-a com um Include, a partir da chave estrangeira
    // ModoEntregaId que está na tabela Produtos.
    public ICollection<Produto>? produtos { get; set; }
}
