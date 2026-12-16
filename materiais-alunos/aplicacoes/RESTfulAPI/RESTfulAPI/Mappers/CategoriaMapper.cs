using RESTfulAPI.DTOs;
using RESTfulAPI.Entities;

namespace RESTfulAPI.Mappers;

// Converte entre a entidade Categoria e os seus DTOs. Só copia: sem regras nem base de dados.
// Os métodos são de extensão (o "this" no primeiro parâmetro): escreve-se categoria.ToDto(),
// como se ToDto fosse um método da classe Categoria, sem mexer nela.
// A classe é static porque só tem métodos: não se criam objetos CategoriaMapper.
public static class CategoriaMapper
{
    // Entidade → DTO de saída (GET).
    // "=> new() { ... }" cria e devolve um CategoriaDto com estes valores.
    public static CategoriaDto ToDto(this Categoria c) => new()
    {
        Id = c.Id,
        // "?? """: se o nome for null, usa texto vazio (o DTO não aceita null).
        Nome = c.Nome ?? "",
        Ordem = c.Ordem,
        // A imagem: os bytes, que no JSON viram texto Base64. Sem imagem, fica null.
        Imagem = c.Imagem
    };

    // DTO de entrada → entidade nova (POST). O Id fica 0: é a base de dados que o dá.
    // Trim() tira os espaços no início e no fim: " Fruta " fica "Fruta".
    public static Categoria ToEntity(this CriarCategoriaDto d) => new()
    {
        Nome = d.Nome.Trim(),
        Ordem = d.Ordem,
        // Os bytes da imagem (ou null). O nome do ficheiro (UrlImagem) é o Service que o põe.
        Imagem = d.Imagem
    };

    // DTO de entrada → entidade que já existe (PUT). Muda os campos que o DTO traz,
    // incluindo a imagem: se vier null, a categoria fica sem imagem.
    // Não devolve nada (void): altera o objeto c que recebe, e o EF Core repara na mudança.
    public static void AplicarEm(this AtualizarCategoriaDto d, Categoria c)
    {
        c.Nome = d.Nome.Trim();
        c.Ordem = d.Ordem;
        c.Imagem = d.Imagem;
    }
}
