using System.ComponentModel.DataAnnotations;

namespace RCLAPI.DTOs;

// ---------- Ficha 8 (aula C): as encomendas, do lado da app ----------
// Os mesmos DTOs da API (RESTfulAPI/DTOs/EncomendaDto.cs), com as validações que o formulário mostra.

// O pedido para criar uma encomenda. Não leva produtos nem preços: a API usa o carrinho e a tabela Produtos.
public class CriarEncomendaDto
{
    // null: a morada da conta.
    public MoradaDto? MoradaEntrega { get; set; }

    // null: igual à de entrega.
    public MoradaDto? MoradaFaturacao { get; set; }

    // Vazio: consumidor final. Aqui só se vê o formato; o algarismo de controlo é a API que verifica.
    [Range(100000000, 999999999, ErrorMessage = "O NIF tem 9 algarismos.")]
    public long? Nif { get; set; }

    [RegularExpression(@"^9\d{8}$", ErrorMessage = "O telemóvel tem 9 algarismos e começa por 9.")]
    public string? Telemovel { get; set; }
}

// Uma página de resultados.
public record PaginaDto<T>(List<T> Itens, int Total, int Pagina, int PorPagina)
{
    public int Paginas => Math.Max(1, (Total + PorPagina - 1) / PorPagina);
}

public record EncomendaResumoDto(int Id, string Numero, DateTime Data, string Estado, string EstadoNome,
    int Produtos, bool Incompleta, decimal Total);

public record LinhaEncomendaDto(int? ProdutoId, string Nome, string Detalhe, string? ModoEntrega,
    decimal PrecoUnitario, int TaxaIva, int QuantidadePedida, int QuantidadeConfirmada, decimal TotalLinha)
{
    // Faltou stock para esta linha?
    public bool Incompleta => QuantidadeConfirmada < QuantidadePedida;
}

public record AcaoEncomendaDto(DateTime Data, string? EstadoAnterior, string EstadoNovo, string Descricao,
    string NomeUtilizador, string Perfil);

public record EncomendaDto(int Id, string Numero, DateTime Data, string Estado, string EstadoNome,
    string NomeCliente, string EmailCliente, string? TelemovelCliente, long? Nif,
    MoradaDto MoradaEntrega, MoradaDto MoradaFaturacao, List<LinhaEncomendaDto> Linhas,
    decimal TotalSemIva, decimal TotalIva, decimal Total,
    DateTime? DataPagamento, string? ReferenciaPagamento, string? CodigoExpedicao,
    List<AcaoEncomendaDto> Acoes, bool PodePagar, bool PodeCancelar);

// Os filtros da lista "As minhas encomendas". Viram um endereço: ?estado=Paga&ordem=antigas&pagina=2&porPagina=5
public class FiltroEncomendas
{
    public string Estado { get; set; } = "";
    public DateTime? De { get; set; }
    public DateTime? Ate { get; set; }
    public string Ordem { get; set; } = "recentes";
    public int Pagina { get; set; } = 1;
    public int PorPagina { get; set; } = 5;

    public string ParaEndereco()
    {
        var partes = new List<string> { $"ordem={Ordem}", $"pagina={Pagina}", $"porPagina={PorPagina}" };
        if (Estado != "")
            partes.Add($"estado={Uri.EscapeDataString(Estado)}");
        if (De is DateTime de)
            partes.Add($"de={de:yyyy-MM-dd}");
        if (Ate is DateTime ate)
            partes.Add($"ate={ate:yyyy-MM-dd}");
        return "?" + string.Join("&", partes);
    }

    // Os estados, para a caixa de filtro (o valor que a API conhece e o nome para mostrar).
    public static readonly (string Valor, string Nome)[] Estados =
    [
        ("AguardaPagamento", "A aguardar pagamento"),
        ("AguardaConfirmacao", "Pagamento por confirmar"),
        ("Paga", "Paga"),
        ("EmPreparacao", "Em preparação"),
        ("Enviada", "Enviada"),
        ("Entregue", "Entregue"),
        ("Cancelada", "Cancelada")
    ];
}
