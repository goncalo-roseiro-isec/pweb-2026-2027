namespace GestaoLoja.Interfaces;

// O tratamento das encomendas pelos funcionários (aula C).
// Os dois métodos devolvem null se correu bem, ou a frase do erro para mostrar.
// Quem fez a ação (para o histórico) é o funcionário com sessão iniciada: o serviço descobre-o sozinho.
public interface IEncomendasService
{
    // O passo seguinte: confirmar pagamento → preparar → expedir → entregue (EstadoEncomenda.Seguinte).
    Task<string?> AvancarAsync(int id);

    // Cancelar (até EmPreparacao) e repor o stock.
    Task<string?> CancelarAsync(int id, string? motivo);
}
