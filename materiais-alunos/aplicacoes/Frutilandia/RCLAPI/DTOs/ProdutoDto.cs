namespace RCLAPI.DTOs;

// Um produto, como chega de GET /api/produtos e GET /api/produtos/{id}.
// Igual ao ProdutoDto da RESTfulAPI (ficha 6). A categoria e o modo de entrega
// vêm aninhados, já com o nome.
public class ProdutoDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public string Detalhe { get; set; } = "";

    // Preço em euros, com IVA incluído.
    public decimal Preco { get; set; }

    // Quantidade em stock (pode ter casas decimais: 2,5 kg).
    public decimal EmStock { get; set; }

    // Está à venda? Um produto pode existir e não estar à venda.
    public bool Disponivel { get; set; }

    // A taxa de IVA em percentagem (6, 13 ou 23): o preço já a inclui. Usada no resumo fiscal (aula C).
    public int TaxaIva { get; set; }

    public bool Promocao { get; set; }

    public bool MaisVendido { get; set; }
    public string? Origem { get; set; }

    public ReferenciaDto Categoria { get; set; } = new();

    // O modo de entrega ("Kg", "Lt", "Uni", "Pack 6"), ou null.
    // O componente Preco usa o nome para escrever "3,50 €/Kg".
    public ReferenciaDto? ModoEntrega { get; set; }

    public byte[]? Imagem { get; set; }
}
