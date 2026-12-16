using System.ComponentModel.DataAnnotations;
using RESTfulAPI.Data;

namespace RESTfulAPI.DTOs;

// O que sai do GET /api/auth/me: os dados da conta de quem fez o pedido.
// O email não se muda aqui (é o nome de utilizador).
/// <summary>A conta de quem tem a sessão iniciada.</summary>
public record ContaDto(string Id, string Email, string? Nome, string? Apelido,
    string? Telemovel, long? NIF, MoradaDto? Morada, IList<string> Roles);

// O que entra no PUT /api/auth/me: os dados que o cliente pode mudar.
// Não traz id: a conta a alterar é sempre a do token. Um id no endereço (PUT /api/contas/abc)
// deixava qualquer pessoa tentar alterar a conta de outra.
/// <summary>O que se envia no PUT /api/auth/me.</summary>
public class AtualizarContaDto
{
    /// <example>Ana</example>
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(100, ErrorMessage = "O nome tem no máximo 100 carateres.")]
    public string Nome { get; set; } = "";

    /// <example>Silva</example>
    [Required(ErrorMessage = "O apelido é obrigatório.")]
    [StringLength(100, ErrorMessage = "O apelido tem no máximo 100 carateres.")]
    public string Apelido { get; set; } = "";

    /// <example>912345678</example>
    [Required(ErrorMessage = "O telemóvel é obrigatório.")]
    [RegularExpression(@"^9\d{8}$", ErrorMessage = "O número de telemóvel deve ter 9 dígitos e começar com '9'.")]
    public string Telemovel { get; set; } = "";

    /// <example>123456789</example>
    [validarNIF(ErrorMessage = "O NIF é inválido.")]
    public long? NIF { get; set; }

    [Required(ErrorMessage = "A morada é obrigatória.")]
    public MoradaDto? Morada { get; set; }
}
