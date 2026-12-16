using System.ComponentModel.DataAnnotations;

namespace RCLAPI.DTOs;

// O que vai no POST /api/auth/entrar, e o modelo do formulário Entrar (Web e MAUI).
// As validações são as mesmas da API: aqui servem para avisar o cliente logo no formulário,
// antes de qualquer pedido; a API volta a verificar tudo (o cliente pode ser enganado, a API não).
public class EntrarDto
{
    [Required(ErrorMessage = "Escreve o email.")]
    [EmailAddress(ErrorMessage = "O email não é válido.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Escreve a palavra-passe.")]
    public string Password { get; set; } = "";

    // "Web" ou "MAUI": quem preenche é a página Entrar de cada app, não o cliente.
    // A API guarda um refresh token por aplicação.
    public string Aplicacao { get; set; } = "";
}
