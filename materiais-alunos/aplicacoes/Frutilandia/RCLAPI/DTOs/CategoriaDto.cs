namespace RCLAPI.DTOs;

// Uma categoria, como chega de GET /api/categorias.
// Igual ao CategoriaDto da RESTfulAPI (ficha 6).
public class CategoriaDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";

    // A posição nas listagens: a mais baixa aparece primeiro.
    public int Ordem { get; set; }

    // A imagem: no JSON vem em Base64; o .NET converte-a sozinho para byte[].
    public byte[]? Imagem { get; set; }
}
