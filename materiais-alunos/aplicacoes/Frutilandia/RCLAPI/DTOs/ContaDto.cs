using System.ComponentModel.DataAnnotations;

namespace RCLAPI.DTOs;

// O que chega do GET /api/auth/me: a conta de quem tem a sessão iniciada.
public record ContaDto(string Id, string Email, string? Nome, string? Apelido,
    string? Telemovel, long? NIF, MoradaDto? Morada, List<string> Roles);

// O que vai no PUT /api/auth/me, e o modelo do formulário Perfil (B.9).
// Não tem id nem email: a conta alterada é sempre a do token.
public class AtualizarContaDto
{
    [Required(ErrorMessage = "Escreve o nome.")]
    [StringLength(100, ErrorMessage = "O nome tem no máximo 100 carateres.")]
    public string Nome { get; set; } = "";

    [Required(ErrorMessage = "Escreve o apelido.")]
    [StringLength(100, ErrorMessage = "O apelido tem no máximo 100 carateres.")]
    public string Apelido { get; set; } = "";

    [Required(ErrorMessage = "Escreve o telemóvel.")]
    [RegularExpression(@"^9\d{8}$", ErrorMessage = "O telemóvel tem 9 algarismos e começa por 9.")]
    public string Telemovel { get; set; } = "";

    [Required(ErrorMessage = "Escreve o NIF.")]
    [Range(100000000, 999999999, ErrorMessage = "O NIF tem 9 algarismos.")]
    public long? NIF { get; set; }

    public MoradaDto Morada { get; set; } = new();
}
