using System.ComponentModel.DataAnnotations;

namespace RESTfulAPI.DTOs;

// O que entra no POST /api/auth/entrar: as credenciais, e de que aplicação vem o pedido.
// A aplicação serve para guardar um refresh token por aplicação: a Ana pode ter
// a sessão aberta na Web e no telemóvel ao mesmo tempo, e sair de uma não a tira da outra.
/// <summary>O que se envia no POST /api/auth/entrar.</summary>
public class EntrarDto
{
    /// <summary>O email da conta.</summary>
    /// <example>admin@localhost.com</example>
    [Required(ErrorMessage = "O email é obrigatório.")]
    [EmailAddress(ErrorMessage = "O email não é válido.")]
    public string Email { get; set; } = "";

    /// <summary>A palavra-passe.</summary>
    /// <example>Is3C..00</example>
    [Required(ErrorMessage = "A palavra-passe é obrigatória.")]
    public string Password { get; set; } = "";

    // [AllowedValues]: só aceita um destes textos (o mesmo atributo da TaxaIva, na aula A).
    /// <summary>A aplicação que pede: "Web" ou "MAUI".</summary>
    /// <example>Web</example>
    [Required(ErrorMessage = "A aplicação é obrigatória.")]
    [AllowedValues("Web", "MAUI", ErrorMessage = "A aplicação tem de ser \"Web\" ou \"MAUI\".")]
    public string Aplicacao { get; set; } = "";
}
