namespace RESTfulAPI.DTOs;

// O que sai: a resposta de GET /api/categorias e GET /api/categorias/{id}.
// Comparado com a entidade Categoria: não tem o UrlImagem (o nome do ficheiro da imagem).
// No JSON, os nomes ficam em camelCase: Id → "id", Imagem → "imagem".
/// <summary>Uma categoria, como sai nos GET (e no 201 do POST).</summary>
public class CategoriaDto
{
    // O id, para a app poder pedir esta categoria, alterá-la ou apagá-la.
    /// <summary>O id da categoria.</summary>
    /// <example>1</example>
    public int Id { get; set; }

    // "= """: começa com texto vazio em vez de null.
    /// <summary>O nome da categoria.</summary>
    /// <example>Fruta Fresca</example>
    public string Nome { get; set; } = "";

    // Posição nas listagens.
    /// <summary>A posição nas listagens: a mais baixa aparece primeiro.</summary>
    /// <example>1</example>
    public int Ordem { get; set; }

    // A imagem em bytes: no JSON vai como texto Base64, ou null se não tiver.
    // ATENÇÃO: não é a forma mais correta (as listagens ficam pesadas). Fica assim porque
    // as apps mostram listagens com imagens, e assim basta um pedido. Ver o ProdutoDto.
    /// <summary>A imagem em Base64, ou null se a categoria não tiver imagem.</summary>
    public byte[]? Imagem { get; set; }
}
