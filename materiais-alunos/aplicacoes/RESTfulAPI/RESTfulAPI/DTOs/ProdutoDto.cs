namespace RESTfulAPI.DTOs;

// O que sai: a resposta de GET /api/produtos e GET /api/produtos/{id}.
// Comparado com a entidade Produto: em vez do CategoriaId, a categoria e o modo de entrega
// vêm aninhados, já com o nome; e não tem o UrlImagem (o nome do ficheiro).
// Não tem validações: é a API que o preenche, a partir da entidade (ProdutoMapper.ToDto).
/// <summary>Um produto, como sai nos GET (e no 201 do POST), com a categoria e o modo de entrega aninhados.</summary>
public class ProdutoDto
{
    // O id, para a app pedir, alterar ou apagar este produto.
    /// <summary>O id do produto.</summary>
    /// <example>1</example>
    public int Id { get; set; }

    // Os campos que a app mostra, iguais aos da entidade.
    /// <summary>O nome do produto.</summary>
    /// <example>Laranja</example>
    public string Nome { get; set; } = "";
    /// <summary>A descrição curta.</summary>
    /// <example>Laranja do Algarve, doce e sumarenta</example>
    public string Detalhe { get; set; } = "";
    /// <summary>O preço, em euros.</summary>
    /// <example>1.49</example>
    public decimal Preco { get; set; }
    /// <summary>A quantidade em stock.</summary>
    /// <example>120</example>
    public decimal EmStock { get; set; }
    /// <summary>Está à venda?</summary>
    /// <example>true</example>
    public bool Disponivel { get; set; }
    /// <summary>Está em promoção?</summary>
    /// <example>true</example>
    public bool Promocao { get; set; }
    /// <summary>Aparece nos mais vendidos?</summary>
    /// <example>false</example>
    public bool MaisVendido { get; set; }
    // Ficha 8: a taxa de IVA (o preço já a inclui).
    /// <summary>A taxa de IVA, em percentagem: 6, 13 ou 23. O preço já inclui o IVA.</summary>
    /// <example>6</example>
    public int TaxaIva { get; set; }

    /// <summary>O país ou a região de origem, ou null.</summary>
    /// <example>Portugal</example>
    public string? Origem { get; set; }

    // Objeto aninhado: { "id": 1, "nome": "Fruta Fresca" }.
    // Em vez do CategoriaId da entidade: a app recebe já o nome, sem outro pedido.
    // "= new()": começa com um ReferenciaDto vazio, para nunca ser null.
    /// <summary>A categoria: o id e o nome.</summary>
    public ReferenciaDto Categoria { get; set; } = new();

    // Opcional: null quando o produto não tem modo de entrega.
    /// <summary>O modo de entrega (o id e o nome), ou null.</summary>
    public ReferenciaDto? ModoEntrega { get; set; }

    // A imagem em bytes. No JSON vai como texto Base64 ("iVBORw0KGgo..."), ou null se não tiver.
    // É o mesmo campo que a app manda no POST e no PUT: a imagem entra e sai da mesma maneira.
    // ATENÇÃO: não é a forma mais correta. A imagem vai em TODOS os produtos de cada listagem,
    // e o Base64 ocupa mais um terço do que os bytes: as respostas ficam pesadas.
    // Fica assim porque as apps (Blazor, MAUI) mostram listagens com a imagem de cada produto,
    // e com os bytes no JSON basta um pedido. Numa API a sério, a imagem teria um endpoint
    // seu (/api/produtos/{id}/imagem), e o JSON levaria só o endereço.
    /// <summary>A imagem em Base64, ou null se o produto não tiver imagem.</summary>
    public byte[]? Imagem { get; set; }
}
