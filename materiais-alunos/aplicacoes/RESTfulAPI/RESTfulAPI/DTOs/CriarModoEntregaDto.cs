using System.ComponentModel.DataAnnotations;

namespace RESTfulAPI.DTOs;

// O que entra no POST /api/modos-entrega. Sem Id: quem o dá é a base de dados.
/// <summary>O que se envia no POST /api/modos-entrega.</summary>
public class CriarModoEntregaDto
{
    // Obrigatório, até 100 caracteres. Se faltar no JSON, fica "" e o [Required] recusa.
    /// <summary>O nome: obrigatório, até 100 caracteres, único.</summary>
    /// <example>Caixa</example>
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(100, ErrorMessage = "O nome tem no máximo 100 caracteres.")]
    public string Nome { get; set; } = "";

    // Opcional, até 200 caracteres.
    /// <summary>Uma descrição curta (opcional), até 200 caracteres.</summary>
    /// <example>Caixa de 2 kg</example>
    [StringLength(200, ErrorMessage = "O detalhe tem no máximo 200 caracteres.")]
    public string? Detalhe { get; set; }
}
