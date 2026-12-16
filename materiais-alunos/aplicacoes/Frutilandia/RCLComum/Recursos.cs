namespace RCLComum;

// Os caminhos de todas as imagens da loja, num só sítio.
// As imagens estão em RCLComum/wwwroot/images; as apps veem-nas em "_content/RCLComum/images/...".
// Nenhum componente escreve um caminho à mão: usa Recursos.Icones.Carrinho, Recursos.SemImagem, ...
// Mudar um ficheiro de sítio é mudar uma linha aqui, e muda na Web, no Windows e no Android.
public static class Recursos
{
    // const: o valor fica fixo quando o programa é compilado.
    private const string Pasta = "_content/RCLComum/images/";

    // A imagem que aparece quando um produto ou uma categoria não tem imagem.
    public const string SemImagem = Pasta + "sem-imagem.svg";

    // As imagens da marca.
    public static class Marca
    {
        public const string Logotipo = Pasta + "marca/logotipo.svg";
        public const string Banner = Pasta + "marca/frutilandia.jpg";
    }

    // Os ícones (ficheiros .svg na pasta images/icons).
    // O componente <Icone Nome="carrinho" /> usa o método Caminho; as constantes servem
    // para quem precisar do caminho noutro sítio (por exemplo, num <img>).
    public static class Icones
    {
        public const string Carrinho = Pasta + "icons/carrinho.svg";
        public const string Coracao = Pasta + "icons/coracao.svg";
        public const string CoracaoCheio = Pasta + "icons/coracao-cheio.svg";
        public const string Localizacao = Pasta + "icons/localizacao.svg";
        public const string Lupa = Pasta + "icons/lupa.svg";
        public const string Info = Pasta + "icons/info.svg";

        // "carrinho" → "_content/RCLComum/images/icons/carrinho.svg"
        public static string Caminho(string nome) => $"{Pasta}icons/{nome}.svg";
    }
}
