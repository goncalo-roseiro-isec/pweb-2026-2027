namespace RESTfulAPI.Entities;

// Copiada da Gestão de Loja (ficha 8): o esquema é dela; aqui só se descreve. Só muda o namespace.
// Os estados por que passa uma encomenda (ficha 8), com nome, e as regras de passagem (aula C).
// Mesma ideia do EstadoUtilizador: o texto fica escrito num só sítio,
// e um engano no nome dá erro de compilação.
//
//   AguardaPagamento → AguardaConfirmacao → Paga → EmPreparacao → Enviada → Entregue
//     (o cliente paga)   (um funcionário confirma)   (prepara)      (expede)   (entrega)
//
//   Cancelada: o cliente cancela até Paga (inclusive); um funcionário, até EmPreparacao.
//   Depois de Enviada, já não se cancela.
//
// Este ficheiro é copiado para a API (só muda o namespace): as regras têm de ser as mesmas nos dois lados.
public static class EstadoEncomenda
{
    public const string AguardaPagamento = "AguardaPagamento";
    // Aula C: o cliente pagou (pagamento simulado); falta um funcionário confirmar que o dinheiro chegou.
    public const string AguardaConfirmacao = "AguardaConfirmacao";
    public const string Paga = "Paga";
    public const string EmPreparacao = "EmPreparacao";
    public const string Enviada = "Enviada";
    public const string Entregue = "Entregue";
    public const string Cancelada = "Cancelada";

    // Todos, pela ordem do percurso (para as caixas de filtro).
    public static readonly string[] Todos = [AguardaPagamento, AguardaConfirmacao, Paga, EmPreparacao, Enviada, Entregue, Cancelada];

    // O nome para mostrar: "AguardaConfirmacao" → "Pagamento por confirmar".
    public static string Nome(string estado) => estado switch
    {
        AguardaPagamento => "A aguardar pagamento",
        AguardaConfirmacao => "Pagamento por confirmar",
        Paga => "Paga",
        EmPreparacao => "Em preparação",
        Enviada => "Enviada",
        Entregue => "Entregue",
        Cancelada => "Cancelada",
        _ => estado
    };

    // O cliente pode cancelar enquanto a loja não começar a preparar.
    public static bool ClientePodeCancelar(string estado) =>
        estado is AguardaPagamento or AguardaConfirmacao or Paga;

    // Um funcionário pode cancelar até à expedição.
    public static bool FuncionarioPodeCancelar(string estado) =>
        estado is AguardaPagamento or AguardaConfirmacao or Paga or EmPreparacao;

    // O cliente já pagou? (ao cancelar, o histórico regista um reembolso, também simulado).
    public static bool JaPaga(string estado) =>
        estado is AguardaConfirmacao or Paga or EmPreparacao;

    // O passo seguinte que um funcionário pode dar, com o texto do botão. null: não há.
    // Repara: não há passo a partir de AguardaPagamento. Primeiro o cliente paga.
    public static (string Novo, string Botao)? Seguinte(string estado) => estado switch
    {
        AguardaConfirmacao => (Paga, "Confirmar pagamento"),
        Paga => (EmPreparacao, "Começar a preparar"),
        EmPreparacao => (Enviada, "Expedir"),
        Enviada => (Entregue, "Marcar como entregue"),
        _ => null
    };
}
