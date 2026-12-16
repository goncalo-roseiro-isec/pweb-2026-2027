using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RESTfulAPI.Entities;

// Copiada da Gestão de Loja (ficha 8): o esquema é dela; aqui só se descreve. Só muda o namespace.
// Uma encomenda de um cliente (ficha 8): uma linha da tabela Encomendas.
// Guarda uma "fotografia" do momento da compra: o nome, o NIF, as moradas e os totais.
// Se o cliente mudar de casa, ou a loja mudar os preços, as encomendas antigas não mudam.
public class Encomenda
{
    public int Id { get; set; }

    // O número que o cliente vê: FL-2026-000123 (único).
    [StringLength(20)]
    public string Numero { get; set; } = "";

    [StringLength(450)]
    public string UtilizadorId { get; set; } = "";

    public DateTime Data { get; set; } = DateTime.UtcNow;

    // Um dos valores de EstadoEncomenda.
    [StringLength(20)]
    public string Estado { get; set; } = EstadoEncomenda.AguardaPagamento;

    // O nome do cliente no momento da encomenda (cópia).
    [StringLength(200)]
    public string NomeCliente { get; set; } = "";

    // Aula C: os contactos do cliente no momento da encomenda (cópias).
    [StringLength(256)]
    public string EmailCliente { get; set; } = "";

    [StringLength(20)]
    public string? TelemovelCliente { get; set; }

    // O NIF para a fatura (opcional: sem NIF é "consumidor final").
    public long? NifFaturacao { get; set; }

    // As moradas: linhas NOVAS na tabela Moradas, cópias das que o cliente indicou.
    // Não apontam para a morada da conta: se o cliente a mudar, a encomenda não muda.
    public int MoradaEntregaId { get; set; }
    public Morada moradaentrega { get; set; } = null!;

    public int MoradaFaturacaoId { get; set; }
    public Morada moradafaturacao { get; set; } = null!;

    // Os totais. Os preços já incluem IVA: Total = TotalSemIva + TotalIva.
    [Column(TypeName = "decimal(10,2)")]
    public decimal TotalSemIva { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal TotalIva { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal Total { get; set; }

    // Preenchidos quando a encomenda é paga (pagamento simulado, aula C).
    public DateTime? DataPagamento { get; set; }

    [StringLength(50)]
    public string? ReferenciaPagamento { get; set; }

    // Aula C: o código de expedição (fictício), preenchido quando a encomenda é enviada.
    [StringLength(30)]
    public string? CodigoExpedicao { get; set; }

    // Navegação de coleção: as linhas da encomenda.
    public ICollection<LinhaEncomenda> linhas { get; set; } = [];

    // Aula C: o histórico. Quem fez o quê, e quando (criar, pagar, confirmar, preparar, expedir, cancelar...).
    public ICollection<AcaoEncomenda> acoes { get; set; } = [];
}
