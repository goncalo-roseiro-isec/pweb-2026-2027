using System.ComponentModel.DataAnnotations;

namespace RESTfulAPI.DTOs;

// O que entra no PUT /api/categorias/{id}. Sem Id: o id vem só no URL.
// Assim não há dúvida sobre qual categoria se altera (se viesse no body, podia ser diferente do URL).
// PUT substitui tudo, também a imagem: "imagem": null tira a imagem à categoria.
// Para a manter, a app volta a mandar a que recebeu no GET.
// Hoje tem os mesmos campos do CriarCategoriaDto, mas é outra classe: se um dia o PUT
// tiver regras diferentes do POST, muda-se só esta.
/// <summary>O que se envia no PUT /api/categorias/{id}: a categoria inteira (o id vai no URL).</summary>
public class AtualizarCategoriaDto
{
    // O novo nome: obrigatório, até 100 caracteres.
    /// <summary>O nome: obrigatório, até 100 caracteres, único.</summary>
    /// <example>Fruta Fresca</example>
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(100, ErrorMessage = "O nome tem no máximo 100 caracteres.")]
    public string Nome { get; set; } = "";

    // A nova posição nas listagens.
    /// <summary>A posição nas listagens, de 0 a 1000.</summary>
    /// <example>1</example>
    [Range(0, 1000, ErrorMessage = "A ordem tem de estar entre 0 e 1000.")]
    public int Ordem { get; set; }

    // A nova imagem, em Base64 (como no CriarCategoriaDto). null = a categoria fica sem imagem.
    /// <summary>A imagem em Base64; null tira a imagem (o PUT substitui tudo).</summary>
    /// <example>iVBORw0KGgoAAAANSUhEUgAAABAAAAAQCAYAAAAf8/9hAAAAVElEQVR42mNgoBAw4pL40KPxH5kvUHKDkSgD0DWiA3SDmEjRjE0NEymasallojQQmUi1Hd0V1HHBwBuAK5EQkx6o5wVSXIGslomY9I5PDcWZiWIAABVAJBrTNt3kAAAAAElFTkSuQmCC</example>
    public byte[]? Imagem { get; set; }
}
