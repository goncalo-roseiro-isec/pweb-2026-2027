using RESTfulAPI.DTOs;

namespace RESTfulAPI.Services;

// O carrinho de um cliente. Como nos favoritos, o id do utilizador vem sempre do token.
public interface ICarrinhoService
{
    // GET /api/carrinho: as linhas com os dados atuais. Se o stock baixou ou o produto deixou
    // de estar à venda, corrige o carrinho e explica porquê (Avisos).
    Task<CarrinhoDto> ObterAsync(string utilizadorId);

    // PUT /api/carrinho/{produtoId}: fica esta quantidade. NaoEncontrado, ou Conflito
    // (PRODUTO_INDISPONIVEL, STOCK_INSUFICIENTE).
    Task<Resultado> DefinirAsync(string utilizadorId, int produtoId, int quantidade);

    // DELETE /api/carrinho/{produtoId}.
    Task RemoverAsync(string utilizadorId, int produtoId);

    // POST /api/carrinho/sincronizar: junta o carrinho do dispositivo ao da conta.
    // O mesmo produto nos dois: as quantidades somam-se, até ao stock (com aviso).
    Task<CarrinhoDto> SincronizarAsync(string utilizadorId, List<LinhaCarrinhoDto> linhas);
}
