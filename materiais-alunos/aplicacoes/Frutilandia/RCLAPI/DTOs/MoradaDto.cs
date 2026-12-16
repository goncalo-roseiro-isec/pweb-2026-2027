using System.ComponentModel.DataAnnotations;

namespace RCLAPI.DTOs;

// Uma morada, como vai e vem da API (registo, perfil e, na aula C, as encomendas).
// É também o modelo do componente FormMorada: as validações avisam junto a cada campo.
// class com { get; set; } (e não record): os campos do formulário escrevem nas propriedades.
public class MoradaDto
{
    [Required(ErrorMessage = "Escreve a rua e o número.")]
    [StringLength(100, ErrorMessage = "A rua tem no máximo 100 carateres.")]
    public string Rua { get; set; } = "";

    [StringLength(100, ErrorMessage = "A localidade tem no máximo 100 carateres.")]
    public string? Localidade { get; set; }

    [Required(ErrorMessage = "Escreve a cidade.")]
    [StringLength(100, ErrorMessage = "A cidade tem no máximo 100 carateres.")]
    public string Cidade { get; set; } = "";

    [Required(ErrorMessage = "Escreve o código postal.")]
    [RegularExpression(@"^\d{4}-\d{3}$", ErrorMessage = "O código postal é assim: 3000-123.")]
    public string CodigoPostal { get; set; } = "";

    [StringLength(100, ErrorMessage = "O país tem no máximo 100 carateres.")]
    public string Pais { get; set; } = "Portugal";
}
