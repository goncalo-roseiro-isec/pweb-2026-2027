using System.ComponentModel.DataAnnotations;

namespace RESTfulAPI.DTOs;

// Uma morada, como entra e sai da API (registo, "a minha conta" e, na aula C, as encomendas).
// Sem Id: o cliente não escolhe ids, só os dados.
/// <summary>Uma morada.</summary>
public class MoradaDto
{
    /// <summary>Rua e número da porta.</summary>
    /// <example>Rua da Sofia, 12</example>
    [Required(ErrorMessage = "A rua é obrigatória.")]
    [StringLength(100, ErrorMessage = "A rua tem no máximo 100 carateres.")]
    public string Rua { get; set; } = "";

    /// <summary>Localidade (freguesia ou lugar).</summary>
    /// <example>Santa Cruz</example>
    [StringLength(100, ErrorMessage = "A localidade tem no máximo 100 carateres.")]
    public string? Localidade { get; set; }

    /// <summary>Cidade.</summary>
    /// <example>Coimbra</example>
    [Required(ErrorMessage = "A cidade é obrigatória.")]
    [StringLength(100, ErrorMessage = "A cidade tem no máximo 100 carateres.")]
    public string Cidade { get; set; } = "";

    /// <summary>Código postal, no formato 1234-567.</summary>
    /// <example>3000-123</example>
    [Required(ErrorMessage = "O código postal é obrigatório.")]
    [RegularExpression(@"^\d{4}-\d{3}$", ErrorMessage = "O código postal deve estar no formato '1234-567'.")]
    public string CodigoPostal { get; set; } = "";

    /// <summary>País.</summary>
    /// <example>Portugal</example>
    [StringLength(100, ErrorMessage = "O país tem no máximo 100 carateres.")]
    public string Pais { get; set; } = "Portugal";
}
