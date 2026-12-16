using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace RCLAPI.DTOs;

// O que vai no POST /api/auth/registar, e o modelo do formulário Registar (B.9).
// As validações avisam o cliente no formulário; a API volta a verificar tudo
// (por exemplo, o dígito de controlo do NIF e as regras da palavra-passe).
public class RegistarDto
{
    [Required(ErrorMessage = "Escreve o nome.")]
    [StringLength(100, ErrorMessage = "O nome tem no máximo 100 carateres.")]
    public string Nome { get; set; } = "";

    [Required(ErrorMessage = "Escreve o apelido.")]
    [StringLength(100, ErrorMessage = "O apelido tem no máximo 100 carateres.")]
    public string Apelido { get; set; } = "";

    [Required(ErrorMessage = "Escreve o email.")]
    [EmailAddress(ErrorMessage = "O email não é válido.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Escreve a palavra-passe.")]
    [MinLength(6, ErrorMessage = "A palavra-passe tem de ter pelo menos 6 carateres.")]
    public string Password { get; set; } = "";

    // Só existe no formulário: [JsonIgnore] não a deixa ir para a API.
    [Compare(nameof(Password), ErrorMessage = "As duas palavras-passe não são iguais.")]
    [JsonIgnore]
    public string ConfirmarPassword { get; set; } = "";

    [Required(ErrorMessage = "Escreve o telemóvel.")]
    [RegularExpression(@"^9\d{8}$", ErrorMessage = "O telemóvel tem 9 algarismos e começa por 9.")]
    public string Telemovel { get; set; } = "";

    [Required(ErrorMessage = "Escreve o NIF.")]
    [Range(100000000, 999999999, ErrorMessage = "O NIF tem 9 algarismos.")]
    public long? NIF { get; set; }

    // A morada obrigatória (validada pelo componente FormMorada).
    public MoradaDto Morada { get; set; } = new();
}
