using System.ComponentModel.DataAnnotations;

namespace RESTfulAPI.Entities;

// Copiada da Gestão de Loja (ficha 8): o esquema é dela; aqui só se descreve. Só muda o namespace.
// Uma ação sobre uma encomenda (aula C): uma linha da tabela AcoesEncomenda.
// Todas juntas são o histórico da encomenda: quem a criou, pagou, confirmou, preparou, expediu,
// cancelou... e quando. Também guarda cópias (o nome e o perfil de quem fez): se a pessoa
// mudar de nome ou a conta for apagada, o histórico não muda.
public class AcaoEncomenda
{
    public int Id { get; set; }

    public int EncomendaId { get; set; }
    public Encomenda encomenda { get; set; } = null!;

    // Quando (UTC).
    public DateTime Data { get; set; } = DateTime.UtcNow;

    // O estado antes e depois. Na criação, EstadoAnterior é null.
    [StringLength(20)]
    public string? EstadoAnterior { get; set; }

    [StringLength(20)]
    public string EstadoNovo { get; set; } = "";

    // O que aconteceu, em texto: "Pagamento simulado (SIM-48213907).", "Cancelada pelo cliente.".
    [StringLength(300)]
    public string Descricao { get; set; } = "";

    // Quem: o Id (sem chave estrangeira, de propósito: o registo fica mesmo que a conta seja apagada),
    // o nome e o perfil (Cliente, Gestor ou Admin) nesse momento.
    [StringLength(450)]
    public string UtilizadorId { get; set; } = "";

    [StringLength(200)]
    public string NomeUtilizador { get; set; } = "";

    [StringLength(20)]
    public string Perfil { get; set; } = "";
}
