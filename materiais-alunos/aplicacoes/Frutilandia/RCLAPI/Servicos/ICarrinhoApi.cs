namespace RCLAPI.Servicos;

// O carrinho guardado na conta (B.10): /api/carrinho. Precisa de sessão.
// A resposta do GET é o CarrinhoDetalhe (o mesmo record da página Carrinho):
// o JSON da API ({ "itens": [...], "avisos": [...] }) lê-se diretamente para ele.
public interface ICarrinhoApi
{
    Task<ResultadoApi<CarrinhoDetalhe>> ObterAsync();

    Task<ResultadoApi> DefinirAsync(int produtoId, int quantidade);

    Task<ResultadoApi> RemoverAsync(int produtoId);

    // Junta o carrinho do dispositivo ao da conta (as quantidades somam-se, até ao stock).
    Task<ResultadoApi<CarrinhoDetalhe>> SincronizarAsync(List<LinhaCarrinho> linhas);
}
