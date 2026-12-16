using System.ComponentModel.DataAnnotations;
using RESTfulAPI.Data;

namespace RESTfulAPI.DTOs;

// ---------- Ficha 8 (aula C): os DTOs das encomendas ----------

// O que a app manda para criar uma encomenda (POST /api/encomendas).
// Repara no que NÃO vem: os produtos, as quantidades e os preços. Os produtos e as quantidades
// vêm do carrinho guardado na API; os preços, da tabela Produtos. A app nunca diz quanto custa.
public class CriarEncomendaDto : IValidatableObject
{
    // A morada de entrega. null: usa a morada da conta.
    public MoradaDto? MoradaEntrega { get; set; }

    // A morada de faturação. null: igual à de entrega.
    public MoradaDto? MoradaFaturacao { get; set; }

    // O NIF para a fatura. null: consumidor final (sem NIF).
    public long? Nif { get; set; }

    // O telemóvel para a entrega. null: o da conta.
    [RegularExpression(@"^9\d{8}$", ErrorMessage = "O telemóvel tem 9 algarismos e começa por 9.")]
    public string? Telemovel { get; set; }

    // O NIF é opcional, mas, se vier, tem de ser válido. O atributo validarNIF (do ApplicationUser)
    // diz "obrigatório" quando o valor é null; por isso só se usa quando há NIF.
    public IEnumerable<ValidationResult> Validate(ValidationContext contexto)
    {
        if (Nif is null)
            yield break;

        var resultado = new validarNIF().GetValidationResult(Nif, contexto);
        if (resultado != ValidationResult.Success)
            yield return new ValidationResult(resultado!.ErrorMessage, [nameof(Nif)]);
    }
}

// Os filtros, a ordenação e a página da lista "As minhas encomendas" (GET /api/encomendas?...).
// Vêm no endereço: /api/encomendas?estado=Paga&ordem=antigas&pagina=2&porPagina=5
public class FiltroEncomendasDto
{
    // Um dos estados de EstadoEncomenda. Vazio: todos.
    public string? Estado { get; set; }

    // Desde / até (inclusive), só a data.
    public DateTime? De { get; set; }
    public DateTime? Ate { get; set; }

    // "recentes" (por omissão), "antigas", "maior" (total) ou "menor".
    public string? Ordem { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "A página começa em 1.")]
    public int Pagina { get; set; } = 1;

    [Range(1, 50, ErrorMessage = "Cada página tem de 1 a 50 encomendas.")]
    public int PorPagina { get; set; } = 10;
}

// O pedido para cancelar: o motivo é opcional.
public class CancelarEncomendaDto
{
    [StringLength(200, ErrorMessage = "O motivo tem no máximo 200 carateres.")]
    public string? Motivo { get; set; }
}

// Uma página de resultados: os itens desta página e o total de todas (para os botões das páginas).
public record PaginaDto<T>(List<T> Itens, int Total, int Pagina, int PorPagina)
{
    public int Paginas => (Total + PorPagina - 1) / PorPagina;
}

// Uma linha da lista "As minhas encomendas".
public record EncomendaResumoDto(int Id, string Numero, DateTime Data, string Estado, string EstadoNome,
    int Produtos, bool Incompleta, decimal Total);

// Uma linha da encomenda: a cópia do produto, o pedido e o confirmado.
public record LinhaEncomendaDto(int? ProdutoId, string Nome, string Detalhe, string? ModoEntrega,
    decimal PrecoUnitario, int TaxaIva, int QuantidadePedida, int QuantidadeConfirmada, decimal TotalLinha);

// Uma ação do histórico.
public record AcaoEncomendaDto(DateTime Data, string? EstadoAnterior, string EstadoNovo, string Descricao,
    string NomeUtilizador, string Perfil);

// A encomenda completa (detalhe). PodePagar e PodeCancelar: a API diz à app que botões mostrar,
// para a regra estar num só sítio (EstadoEncomenda).
public record EncomendaDto(int Id, string Numero, DateTime Data, string Estado, string EstadoNome,
    string NomeCliente, string EmailCliente, string? TelemovelCliente, long? Nif,
    MoradaDto MoradaEntrega, MoradaDto MoradaFaturacao, List<LinhaEncomendaDto> Linhas,
    decimal TotalSemIva, decimal TotalIva, decimal Total,
    DateTime? DataPagamento, string? ReferenciaPagamento, string? CodigoExpedicao,
    List<AcaoEncomendaDto> Acoes, bool PodePagar, bool PodeCancelar);
