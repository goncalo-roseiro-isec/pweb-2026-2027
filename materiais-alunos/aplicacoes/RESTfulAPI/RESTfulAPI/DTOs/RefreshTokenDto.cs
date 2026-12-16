using System.ComponentModel.DataAnnotations;

namespace RESTfulAPI.DTOs;

// O que entra no POST /api/auth/renovar e no POST /api/auth/sair: só o refresh token.
// Não precisa do token de acesso: quando se renova, o de acesso normalmente já expirou.
/// <summary>O refresh token recebido no entrar (ou na última renovação).</summary>
public class RefreshTokenDto
{
    /// <summary>O refresh token, tal como veio no "refreshToken" da resposta.</summary>
    /// <example>cole aqui o refreshToken</example>
    [Required(ErrorMessage = "O refresh token é obrigatório.")]
    public string RefreshToken { get; set; } = "";
}
