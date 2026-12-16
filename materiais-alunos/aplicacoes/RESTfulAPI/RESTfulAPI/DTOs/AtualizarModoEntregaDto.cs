using System.ComponentModel.DataAnnotations;

namespace RESTfulAPI.DTOs;

// O que entra no PUT /api/modos-entrega/{id}. O id vem só no URL, não no body.
/// <summary>O que se envia no PUT /api/modos-entrega/{id}: o modo inteiro (o id vai no URL).</summary>
public class AtualizarModoEntregaDto
{
    // O novo nome: obrigatório, até 100 caracteres.
    /// <summary>O nome: obrigatório, até 100 caracteres, único.</summary>
    /// <example>Kg</example>
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(100, ErrorMessage = "O nome tem no máximo 100 caracteres.")]
    public string Nome { get; set; } = "";

    // O novo detalhe: opcional, até 200 caracteres.
    /// <summary>Uma descrição curta (opcional), até 200 caracteres.</summary>
    /// <example>Vendido ao quilo</example>
    [StringLength(200, ErrorMessage = "O detalhe tem no máximo 200 caracteres.")]
    public string? Detalhe { get; set; }
}
