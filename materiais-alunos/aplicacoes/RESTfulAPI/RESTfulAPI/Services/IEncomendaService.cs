using RESTfulAPI.DTOs;

namespace RESTfulAPI.Services;

// As encomendas de um cliente (aula C). Quem chama passa sempre o utilizador que vem do token
// (UtilizadorId, nunca do endereço) e o nome, para o histórico.
public interface IEncomendaService
{
    // Cria a encomenda com o carrinho inteiro. Desconta o stock e esvazia o carrinho.
    Task<Resultado<EncomendaDto>> CriarAsync(string utilizadorId, string nome, CriarEncomendaDto dados);

    // As encomendas do cliente, filtradas, ordenadas e uma página de cada vez.
    Task<PaginaDto<EncomendaResumoDto>> ListarAsync(string utilizadorId, FiltroEncomendasDto filtro);

    // Uma encomenda do cliente, completa. De outro cliente: não encontrada.
    Task<Resultado<EncomendaDto>> ObterAsync(string utilizadorId, int id);

    // Pagamento simulado: AguardaPagamento → AguardaConfirmacao.
    Task<Resultado<EncomendaDto>> PagarAsync(string utilizadorId, string nome, int id);

    // Cancelar (só até Paga): repõe o stock.
    Task<Resultado<EncomendaDto>> CancelarAsync(string utilizadorId, string nome, int id, string? motivo);
}
