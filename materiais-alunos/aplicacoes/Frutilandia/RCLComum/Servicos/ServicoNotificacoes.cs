namespace RCLComum.Servicos;

// A implementação do INotificacoes. Registada como Scoped no Program.cs e no MauiProgram.cs:
//   na Web, um objeto por separador do browser (cada cliente vê só as suas);
//   no MAUI, um objeto para a app inteira.
public class ServicoNotificacoes : INotificacoes
{
    // Quanto tempo ficam no ecrã as que desaparecem sozinhas.
    private static readonly TimeSpan Duracao = TimeSpan.FromSeconds(4);

    private readonly List<Notificacao> ativas = [];

    public IReadOnlyList<Notificacao> Ativas => ativas;

    public event Action? Mudou;

    public void Sucesso(string texto) => Mostrar(TipoNotificacao.Sucesso, texto, fechaSozinha: true);
    public void Erro(string texto) => Mostrar(TipoNotificacao.Erro, texto, fechaSozinha: false);
    public void Aviso(string texto) => Mostrar(TipoNotificacao.Aviso, texto, fechaSozinha: true);
    public void Info(string texto) => Mostrar(TipoNotificacao.Info, texto, fechaSozinha: true);

    public void Fechar(Guid id)
    {
        // RemoveAll devolve quantas tirou: só avisa se tirou alguma.
        if (ativas.RemoveAll(n => n.Id == id) > 0)
            Mudou?.Invoke();
    }

    private void Mostrar(TipoNotificacao tipo, string texto, bool fechaSozinha)
    {
        var notificacao = new Notificacao(Guid.NewGuid(), tipo, texto);
        ativas.Add(notificacao);
        Mudou?.Invoke();

        // "_ =": arranca a contagem e não espera por ela (quem chamou continua logo).
        if (fechaSozinha)
            _ = FecharDepoisAsync(notificacao.Id);
    }

    private async Task FecharDepoisAsync(Guid id)
    {
        await Task.Delay(Duracao);
        Fechar(id);
    }
}
