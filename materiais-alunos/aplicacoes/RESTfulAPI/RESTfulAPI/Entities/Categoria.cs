using System.ComponentModel.DataAnnotations;

namespace RESTfulAPI.Entities;

// Uma categoria de produtos (por exemplo, "Fruta Fresca"): uma linha da tabela Categorias.
// Igual à classe da Gestão de Loja (ficha 5, com o extra): as duas aplicações
// usam a mesma base de dados, por isso as classes têm de corresponder às mesmas tabelas.
// Se a Gestão de Loja mudar esta classe (e fizer a migration), copia-se a mudança para aqui.
public class Categoria
{
    // Chave primária, atribuída pela base de dados.
    // O EF Core reconhece-a pelo nome: uma propriedade chamada Id é a chave.
    public int Id { get; set; }

    // Nome: obrigatório, até 100 caracteres, único (índice no AppDbContext).
    // string? porque o C# assim o pede para texto que pode faltar; o [Required] garante que não falta.
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(100, ErrorMessage = "O nome tem no máximo 100 caracteres.")]
    public string? Nome { get; set; }

    // Posição nas listagens: a categoria com Ordem 1 aparece primeiro.
    [Range(0, 1000, ErrorMessage = "A ordem tem de estar entre 0 e 1000.")]
    public int Ordem { get; set; }

    // Nome do ficheiro da imagem (por exemplo "fruta.png"). Não vai no JSON.
    public string? UrlImagem { get; set; }

    // A imagem em si, guardada como bytes (varbinary). Nos DTOs vai no JSON, em Base64.
    public byte[]? Imagem { get; set; }
}
