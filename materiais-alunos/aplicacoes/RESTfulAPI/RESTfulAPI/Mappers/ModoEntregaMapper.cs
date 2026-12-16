using RESTfulAPI.DTOs;
using RESTfulAPI.Entities;

namespace RESTfulAPI.Mappers;

// Converte entre a entidade ModoEntrega e os seus DTOs.
// O mesmo desenho do CategoriaMapper: ToDto (GET), ToEntity (POST), AplicarEm (PUT).
public static class ModoEntregaMapper
{
    // Entidade → DTO de saída (GET). A lista de produtos fica de fora.
    public static ModoEntregaDto ToDto(this ModoEntrega m) => new()
    {
        Id = m.Id,
        Nome = m.Nome ?? "",
        Detalhe = m.Detalhe
    };

    // DTO de entrada → entidade nova (POST). O Id fica 0: é a base de dados que o dá.
    public static ModoEntrega ToEntity(this CriarModoEntregaDto d) => new()
    {
        Nome = d.Nome.Trim(),
        // Texto opcional: só espaços (ou nada) fica null; senão, sem os espaços nas pontas.
        Detalhe = string.IsNullOrWhiteSpace(d.Detalhe) ? null : d.Detalhe.Trim()
    };

    // DTO de entrada → entidade que já existe (PUT): copia os novos valores para m.
    public static void AplicarEm(this AtualizarModoEntregaDto d, ModoEntrega m)
    {
        m.Nome = d.Nome.Trim();
        m.Detalhe = string.IsNullOrWhiteSpace(d.Detalhe) ? null : d.Detalhe.Trim();
    }
}
