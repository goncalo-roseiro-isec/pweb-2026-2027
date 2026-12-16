using System.ComponentModel.DataAnnotations;
using RESTfulAPI.Entities;

namespace RESTfulAPI.DTOs;

// O que entra no POST /api/produtos. Sem Id: quem o dá é a base de dados.
// A imagem vem no mesmo JSON, em Base64 (o campo "imagem"), ou null.
// Tem as mesmas regras da entidade Produto, com mensagens em português para a app mostrar.
// O [ApiController] valida tudo antes de o método do controller começar:
// se alguma regra falhar, a resposta é 400 com "errors", e o controller nem é chamado.
/// <summary>O que se envia no POST /api/produtos.</summary>
public class CriarProdutoDto : IValidatableObject
{
    // Obrigatório, até 100 caracteres. Se faltar no JSON, fica "" e o [Required] recusa.
    /// <summary>O nome: obrigatório, até 100 caracteres, único.</summary>
    /// <example>Papaia</example>
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(100, ErrorMessage = "O nome tem no máximo 100 caracteres.")]
    public string Nome { get; set; } = "";

    // Obrigatório, até 200 caracteres.
    /// <summary>A descrição curta: obrigatória, até 200 caracteres.</summary>
    /// <example>Papaia madura, à unidade</example>
    [Required(ErrorMessage = "O detalhe é obrigatório.")]
    [StringLength(200, ErrorMessage = "O detalhe tem no máximo 200 caracteres.")]
    public string Detalhe { get; set; } = "";

    // Maior do que zero. Se não vier no JSON, fica 0 e o [Range] recusa.
    /// <summary>O preço, maior do que zero, com duas casas decimais no máximo (com ponto: 2.99).</summary>
    /// <example>2.99</example>
    [Range(0.01, 99999999.99, ErrorMessage = "O preço tem de ser maior do que zero.")]
    public decimal Preco { get; set; }

    // Zero ou mais.
    /// <summary>A quantidade em stock: zero ou mais, com duas casas decimais no máximo.</summary>
    /// <example>10</example>
    [Range(0, 9999999, ErrorMessage = "O stock não pode ser negativo.")]
    public decimal EmStock { get; set; }

    // Sim ou não; se não vierem no JSON, ficam false.
    /// <summary>Está à venda? Só pode ser true se houver stock.</summary>
    /// <example>true</example>
    public bool Disponivel { get; set; }
    /// <summary>Está em promoção?</summary>
    /// <example>false</example>
    public bool Promocao { get; set; }
    /// <summary>Aparece nos mais vendidos?</summary>
    /// <example>false</example>
    public bool MaisVendido { get; set; }

    // Ficha 8: só os valores da classe TaxasIva ([AllowedValues], .NET 8). Se não vier no JSON, fica a Reduzida.
    /// <summary>A taxa de IVA, em percentagem: 6, 13 ou 23 (por omissão, 6). O preço já inclui o IVA.</summary>
    /// <example>6</example>
    [AllowedValues(TaxasIva.Reduzida, TaxasIva.Intermedia, TaxasIva.Normal, ErrorMessage = "A taxa de IVA tem de ser 6, 13 ou 23.")]
    public int TaxaIva { get; set; } = TaxasIva.Reduzida;

    // Opcional, até 100 caracteres.
    /// <summary>O país ou a região de origem (opcional), até 100 caracteres.</summary>
    /// <example>Brasil</example>
    [StringLength(100, ErrorMessage = "A origem tem no máximo 100 caracteres.")]
    public string? Origem { get; set; }

    // A categoria é obrigatória: 0 quer dizer que não veio no JSON.
    // Um int que falta fica 0, e 0 não é um id válido: daí o Range a começar em 1.
    // Se o id não existir na base de dados, quem o descobre é o ProdutoService (400 CATEGORIA_INEXISTENTE).
    /// <summary>O id da categoria: obrigatório, e tem de existir.</summary>
    /// <example>1</example>
    [Range(1, int.MaxValue, ErrorMessage = "Escolha uma categoria.")]
    public int CategoriaId { get; set; }

    // O modo de entrega é opcional: int? pode ser null.
    /// <summary>O id do modo de entrega (opcional): se vier, tem de existir.</summary>
    /// <example>1</example>
    public int? ModoEntregaId { get; set; }

    // A imagem (opcional). No JSON vem em Base64: "imagem": "iVBORw0KGgo...". Sem imagem: null.
    // Quem converte o ficheiro em Base64 é a app (ou, para testar no Swagger, um site: ver o guia).
    // O ASP.NET Core converte o texto Base64 em bytes; se não for Base64 válido, responde 400.
    // ATENÇÃO: não é a forma mais correta de enviar ficheiros (ver o comentário no ProdutoDto),
    // mas assim o produto e a imagem vão num só pedido, e no mesmo JSON.
    // Que é uma imagem PNG, JPEG, GIF ou WebP, até 2 MB, verifica-o o Service (Imagens.Validar).
    /// <summary>A imagem (PNG, JPEG, GIF ou WebP, até 2 MB) em Base64, sem "data:image/...;base64," à frente; ou null, sem imagem. O exemplo é uma bola laranja de 16 x 16 píxeis.</summary>
    /// <example>iVBORw0KGgoAAAANSUhEUgAAABAAAAAQCAYAAAAf8/9hAAAAVElEQVR42mNgoBAw4pL40KPxH5kvUHKDkSgD0DWiA3SDmEjRjE0NEymasallojQQmUi1Hd0V1HHBwBuAK5EQkx6o5wVSXIGslomY9I5PDcWZiWIAABVAJBrTNt3kAAAAAElFTkSuQmCC</example>
    public byte[]? Imagem { get; set; }

    // Regras que um atributo não consegue escrever: a que envolve dois campos (a mesma da entidade,
    // extra da ficha 5) e a das casas decimais.
    // O [ApiController] só a chama se as regras de cada campo passarem todas;
    // por isso este erro aparece sozinho, depois de corrigidos os outros. Se falhar, responde 400.
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Disponivel && EmStock <= 0)
        {
            // "disponivel": o nome do campo no JSON, para a app pôr o erro junto ao campo certo.
            yield return new ValidationResult(
                "Um produto sem stock não pode estar disponível para venda.",
                ["disponivel"]);
        }

        // Na base de dados, o preço e o stock têm duas casas decimais: 1.999 seria arredondado
        // para 2.00 sem ninguém dar por isso. Mais vale recusar e dizer porquê.
        if (decimal.Round(Preco, 2) != Preco)
            yield return new ValidationResult("O preço tem no máximo duas casas decimais.", ["preco"]);

        if (decimal.Round(EmStock, 2) != EmStock)
            yield return new ValidationResult("O stock tem no máximo duas casas decimais.", ["emStock"]);
    }
}
