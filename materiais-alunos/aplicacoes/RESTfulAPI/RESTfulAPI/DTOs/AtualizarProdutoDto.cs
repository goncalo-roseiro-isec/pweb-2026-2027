using System.ComponentModel.DataAnnotations;
using RESTfulAPI.Entities;

namespace RESTfulAPI.DTOs;

// O que entra no PUT /api/produtos/{id}: o produto inteiro. O id vem só no URL.
// PUT substitui tudo: a app manda todos os campos, mesmo os que não mudaram.
// As regras são as mesmas do CriarProdutoDto.
// A imagem também: PUT substitui tudo, por isso "imagem": null tira a imagem ao produto.
// Para a manter, a app volta a mandar a que recebeu no GET.
/// <summary>O que se envia no PUT /api/produtos/{id}: o produto inteiro (o id vai no URL).</summary>
public class AtualizarProdutoDto : IValidatableObject
{
    // Obrigatório, até 100 caracteres.
    /// <summary>O nome: obrigatório, até 100 caracteres, único.</summary>
    /// <example>Laranja</example>
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(100, ErrorMessage = "O nome tem no máximo 100 caracteres.")]
    public string Nome { get; set; } = "";

    // Obrigatório, até 200 caracteres.
    /// <summary>A descrição curta: obrigatória, até 200 caracteres.</summary>
    /// <example>Laranja do Algarve, doce e sumarenta</example>
    [Required(ErrorMessage = "O detalhe é obrigatório.")]
    [StringLength(200, ErrorMessage = "O detalhe tem no máximo 200 caracteres.")]
    public string Detalhe { get; set; } = "";

    // Maior do que zero.
    /// <summary>O preço, maior do que zero, com duas casas decimais no máximo (com ponto: 2.99).</summary>
    /// <example>1.49</example>
    [Range(0.01, 99999999.99, ErrorMessage = "O preço tem de ser maior do que zero.")]
    public decimal Preco { get; set; }

    // Zero ou mais.
    /// <summary>A quantidade em stock: zero ou mais, com duas casas decimais no máximo.</summary>
    /// <example>120</example>
    [Range(0, 9999999, ErrorMessage = "O stock não pode ser negativo.")]
    public decimal EmStock { get; set; }

    // Sim ou não.
    /// <summary>Está à venda? Só pode ser true se houver stock.</summary>
    /// <example>true</example>
    public bool Disponivel { get; set; }
    /// <summary>Está em promoção?</summary>
    /// <example>true</example>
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
    /// <example>Portugal</example>
    [StringLength(100, ErrorMessage = "A origem tem no máximo 100 caracteres.")]
    public string? Origem { get; set; }

    // A categoria é obrigatória: 0 quer dizer que não veio no JSON.
    /// <summary>O id da categoria: obrigatório, e tem de existir.</summary>
    /// <example>1</example>
    [Range(1, int.MaxValue, ErrorMessage = "Escolha uma categoria.")]
    public int CategoriaId { get; set; }

    // O modo de entrega é opcional.
    /// <summary>O id do modo de entrega (opcional): se vier, tem de existir.</summary>
    /// <example>1</example>
    public int? ModoEntregaId { get; set; }

    // A imagem, em Base64 (como no CriarProdutoDto). null = o produto fica sem imagem.
    /// <summary>A imagem em Base64; null tira a imagem (o PUT substitui tudo).</summary>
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
