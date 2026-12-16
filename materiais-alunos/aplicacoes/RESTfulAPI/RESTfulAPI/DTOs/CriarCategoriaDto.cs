using System.ComponentModel.DataAnnotations;

namespace RESTfulAPI.DTOs;

// O que entra no POST /api/categorias. Sem Id: quem o dá é a base de dados.
// Só tem os campos que a app pode escolher: o nome, a ordem e a imagem (em Base64, ou null).
// As validações são feitas pelo [ApiController] antes de o método do controller começar:
// se alguma falhar, a resposta é logo 400, com o erro em "errors".
/// <summary>O que se envia no POST /api/categorias.</summary>
public class CriarCategoriaDto
{
    // Obrigatório. string (e não string?) com "= """: se a app não mandar o nome,
    // fica a string vazia, e o [Required] recusa-a.
    /// <summary>O nome: obrigatório, até 100 caracteres, único.</summary>
    /// <example>Frutos Vermelhos</example>
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(100, ErrorMessage = "O nome tem no máximo 100 caracteres.")]
    public string Nome { get; set; } = "";

    // Posição nas listagens; se não vier no JSON, fica 0.
    /// <summary>A posição nas listagens, de 0 a 1000.</summary>
    /// <example>5</example>
    [Range(0, 1000, ErrorMessage = "A ordem tem de estar entre 0 e 1000.")]
    public int Ordem { get; set; }

    // A imagem (opcional). No JSON vem em Base64: "imagem": "iVBORw0KGgo...". Sem imagem: null.
    // Quem converte o ficheiro em Base64 é a app (ou, para testar no Swagger, um site: ver o guia).
    // O ASP.NET Core converte o texto Base64 em bytes; se não for Base64 válido, responde 400.
    // ATENÇÃO: não é a forma mais correta de enviar ficheiros (ver o comentário no ProdutoDto),
    // mas assim a categoria e a imagem vão num só pedido, e no mesmo JSON.
    // Que é uma imagem PNG, JPEG, GIF ou WebP, até 2 MB, verifica-o o Service (Imagens.Validar).
    /// <summary>A imagem (PNG, JPEG, GIF ou WebP, até 2 MB) em Base64, sem "data:image/...;base64," à frente; ou null, sem imagem. O exemplo é uma bola laranja de 16 x 16 píxeis.</summary>
    /// <example>iVBORw0KGgoAAAANSUhEUgAAABAAAAAQCAYAAAAf8/9hAAAAVElEQVR42mNgoBAw4pL40KPxH5kvUHKDkSgD0DWiA3SDmEjRjE0NEymasallojQQmUi1Hd0V1HHBwBuAK5EQkx6o5wVSXIGslomY9I5PDcWZiWIAABVAJBrTNt3kAAAAAElFTkSuQmCC</example>
    public byte[]? Imagem { get; set; }
}
