using RESTfulAPI.DTOs;
using RESTfulAPI.Entities;

namespace RESTfulAPI.Mappers;

// Converte entre a entidade Produto e os seus DTOs.
// O mesmo desenho do CategoriaMapper: ToDto (GET), ToEntity (POST), AplicarEm (PUT).
// Não valida nada e não vai à base de dados: isso é com o Service e o Repository.
public static class ProdutoMapper
{
    // Entidade → DTO de saída (GET).
    // Precisa da categoria e do modo de entrega carregados (o Include no Repository):
    // sem o Include, p.categoria seria null e esta linha rebentava.
    public static ProdutoDto ToDto(this Produto p) => new()
    {
        Id = p.Id,
        Nome = p.Nome ?? "",
        Detalhe = p.Detalhe ?? "",
        Preco = p.Preco,
        EmStock = p.EmStock,
        Disponivel = p.Disponivel,
        Promocao = p.Promocao,
        MaisVendido = p.MaisVendido,
        TaxaIva = p.TaxaIva,
        Origem = p.Origem,
        // A categoria vai aninhada, só com o id e o nome.
        Categoria = new ReferenciaDto { Id = p.categoria.Id, Nome = p.categoria.Nome ?? "" },
        // O modo de entrega é opcional: se não houver, fica null no JSON.
        ModoEntrega = p.modoentrega is null
            ? null
            : new ReferenciaDto { Id = p.modoentrega.Id, Nome = p.modoentrega.Nome ?? "" },
        // A imagem: os bytes, que no JSON viram Base64 (ver o comentário no ProdutoDto).
        Imagem = p.Imagem
    };

    // DTO de entrada → entidade nova (POST).
    // Só preenche as chaves estrangeiras (CategoriaId, ModoEntregaId): para gravar, chegam.
    // O Service verifica antes que a categoria e o modo existem.
    public static Produto ToEntity(this CriarProdutoDto d) => new()
    {
        Nome = d.Nome.Trim(),
        Detalhe = d.Detalhe.Trim(),
        Preco = d.Preco,
        EmStock = d.EmStock,
        Disponivel = d.Disponivel,
        Promocao = d.Promocao,
        MaisVendido = d.MaisVendido,
        TaxaIva = d.TaxaIva,
        // Texto opcional: só espaços (ou nada) fica null; senão, sem os espaços nas pontas.
        Origem = string.IsNullOrWhiteSpace(d.Origem) ? null : d.Origem.Trim(),
        CategoriaId = d.CategoriaId,
        ModoEntregaId = d.ModoEntregaId,
        // Os bytes da imagem (ou null). O nome do ficheiro (UrlImagem) é o Service que o põe.
        Imagem = d.Imagem
    };

    // DTO de entrada → entidade que já existe (PUT).
    // A entidade veio do Repository com tracking: o EF Core compara-a com a cópia
    // que guardou e o UPDATE só leva as colunas que mudaram.
    // A imagem também é substituída: se vier null, o produto fica sem imagem.
    public static void AplicarEm(this AtualizarProdutoDto d, Produto p)
    {
        p.Nome = d.Nome.Trim();
        p.Detalhe = d.Detalhe.Trim();
        p.Preco = d.Preco;
        p.EmStock = d.EmStock;
        p.Disponivel = d.Disponivel;
        p.Promocao = d.Promocao;
        p.MaisVendido = d.MaisVendido;
        p.TaxaIva = d.TaxaIva;
        p.Origem = string.IsNullOrWhiteSpace(d.Origem) ? null : d.Origem.Trim();
        p.CategoriaId = d.CategoriaId;
        p.ModoEntregaId = d.ModoEntregaId;
        p.Imagem = d.Imagem;
    }
}
