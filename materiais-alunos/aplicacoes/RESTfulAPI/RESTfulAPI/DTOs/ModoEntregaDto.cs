namespace RESTfulAPI.DTOs;

// O que sai: a resposta de GET /api/modos-entrega e GET /api/modos-entrega/{id}.
// Comparado com a entidade ModoEntrega: não leva a lista de produtos
// (se levasse, cada modo arrastava dezenas de produtos para o JSON).
/// <summary>Um modo de entrega, como sai nos GET (e no 201 do POST).</summary>
public class ModoEntregaDto
{
    // O id, para a app o usar no CriarProdutoDto (ModoEntregaId).
    /// <summary>O id do modo de entrega.</summary>
    /// <example>1</example>
    public int Id { get; set; }

    // O nome (por exemplo "Ao quilo").
    /// <summary>O nome do modo de entrega.</summary>
    /// <example>Kg</example>
    public string Nome { get; set; } = "";

    // Mais informação, opcional.
    /// <summary>Uma descrição curta, ou null.</summary>
    /// <example>Vendido ao quilo</example>
    public string? Detalhe { get; set; }
}
