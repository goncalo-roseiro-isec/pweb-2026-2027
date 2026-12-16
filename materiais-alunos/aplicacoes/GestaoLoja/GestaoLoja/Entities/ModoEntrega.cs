using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace GestaoLoja.Entities;

// A forma como um produto é vendido: ao quilo, ao litro, à unidade, em pack.
// Cada objeto desta classe corresponde a uma linha da tabela ModosEntrega.
public class ModoEntrega
{
    // Chave primária, atribuída pela base de dados.
    public int Id { get; set; }

    // Nome do modo de entrega.
    // [Required]: obrigatório no formulário e NOT NULL na tabela.
    // [StringLength(100)]: no máximo 100 caracteres, nvarchar(100) na tabela.
    [StringLength(100)]
    [Required]
    public string? Nome { get; set; }

    // Descrição, opcional, até 200 caracteres.
    [StringLength(200)]
    public string? Detalhe { get; set; }

    // Navegação de coleção: os produtos que usam este modo de entrega.
    // Não cria nenhuma coluna nesta tabela.
    // [JsonIgnore]: fica de fora quando o objeto é convertido em JSON.
    [JsonIgnore]
    public ICollection<Produto>? produtos { get; set; }
}