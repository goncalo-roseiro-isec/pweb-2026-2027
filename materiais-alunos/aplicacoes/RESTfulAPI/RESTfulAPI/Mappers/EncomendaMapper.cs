using RESTfulAPI.DTOs;
using RESTfulAPI.Entities;

namespace RESTfulAPI.Mappers;

// Entidade → DTO, para as encomendas (aula C). Só neste sentido: a app nunca manda uma encomenda
// já feita; manda um pedido (CriarEncomendaDto) e a API monta a encomenda.
public static class EncomendaMapper
{
    // Precisa das moradas, das linhas e das ações carregadas (Include).
    public static EncomendaDto ToDto(this Encomenda e) => new(
        e.Id, e.Numero, e.Data, e.Estado, EstadoEncomenda.Nome(e.Estado),
        e.NomeCliente, e.EmailCliente, e.TelemovelCliente, e.NifFaturacao,
        e.moradaentrega.ToDto(), e.moradafaturacao.ToDto(),
        e.linhas.OrderBy(l => l.Id).Select(l => l.ToDto()).ToList(),
        e.TotalSemIva, e.TotalIva, e.Total,
        e.DataPagamento, e.ReferenciaPagamento, e.CodigoExpedicao,
        e.acoes.OrderBy(a => a.Data).Select(a => a.ToDto()).ToList(),
        PodePagar: e.Estado == EstadoEncomenda.AguardaPagamento,
        PodeCancelar: EstadoEncomenda.ClientePodeCancelar(e.Estado));

    public static LinhaEncomendaDto ToDto(this LinhaEncomenda l) => new(
        l.ProdutoId, l.NomeProduto, l.DetalheProduto, l.ModoEntregaNome,
        l.PrecoUnitario, l.TaxaIva, l.QuantidadePedida, l.QuantidadeConfirmada, l.TotalLinha);

    public static AcaoEncomendaDto ToDto(this AcaoEncomenda a) => new(
        a.Data, a.EstadoAnterior, a.EstadoNovo, a.Descricao, a.NomeUtilizador, a.Perfil);
}
