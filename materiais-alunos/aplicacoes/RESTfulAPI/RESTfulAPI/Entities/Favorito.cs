using System.ComponentModel.DataAnnotations;

namespace RESTfulAPI.Entities;

// Copiada da Gestão de Loja (ficha 8, A.7): o esquema é dela; aqui só se descreve. Só muda o namespace.
// Um produto marcado como favorito por um cliente (ficha 8): uma linha da tabela Favoritos.
// Não tem Id próprio: a chave é o par (UtilizadorId, ProdutoId), definido no ApplicationDbContext.
// Assim, a base de dados não deixa o mesmo cliente marcar o mesmo produto duas vezes.
public class Favorito
{
    // O cliente (chave estrangeira para AspNetUsers). O Id do Identity é texto (um GUID).
    [StringLength(450)]
    public string UtilizadorId { get; set; } = "";

    // O produto.
    public int ProdutoId { get; set; }
    public Produto produto { get; set; } = null!;

    // Quando foi marcado (para mostrar os mais recentes primeiro).
    public DateTime DataAdicao { get; set; } = DateTime.UtcNow;
}
