using RCLAPI.DTOs;

namespace RCLAPI.Servicos;

// Os favoritos do cliente, partilhados por toda a app: o ♡ de cada cartão, o contador do topo,
// a página Favoritos. Quando mudam, o evento Mudou avisa quem estiver a mostrar alguma coisa.
// Aula A: guardavam-se só no dispositivo (FavoritosLocais). Aula B: com sessão iniciada, guardam-se
// na conta (FavoritosEstado escolhe o destino), e os componentes continuam a pedir esta interface.
public interface IFavoritosEstado
{
    event Action? Mudou;

    // Quantos favoritos há (para o contador do topo).
    int Total { get; }

    // Lê os favoritos guardados. Pode ser chamado muitas vezes: só lê da primeira.
    Task CarregarAsync();

    bool EFavorito(int produtoId);

    // Marca ou desmarca. Se correu bem, Dados diz se ficou favorito (true) ou não (false).
    // Aula B: passou de bool para ResultadoApi<bool>. No dispositivo nunca falhava; na conta pode falhar
    // (sem rede, sessão terminada), e o componente tem de poder mostrar porquê.
    Task<ResultadoApi<bool>> AlternarAsync(int produtoId);

    // Os produtos favoritos, com os dados atuais da API (preço, stock, imagem).
    Task<ResultadoApi<List<ProdutoDto>>> ObterProdutosAsync();
}
