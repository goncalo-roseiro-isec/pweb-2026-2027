namespace RESTfulAPI.Erros;

// Os códigos de erro da API: fazem parte do contrato com as apps frontend.
// A app decide o que fazer pelo código (que nunca muda); mostra ao utilizador o "detail" (que pode mudar).
// Exemplo: se receber "CATEGORIA_COM_PRODUTOS", a app pode oferecer-se para mostrar os produtos.
// São constantes (const): escreve-se CodigosErro.ProdutoNomeRepetido, e um engano no nome
// dá erro de compilação, em vez de um texto errado que só se descobre na app.
public static class CodigosErro
{
    // Gerais: postos pelo ErrosApi quando o erro não traz um código mais específico.
    // 400: um ou mais campos não passaram nas validações (vem com "errors").
    public const string DadosInvalidos = "DADOS_INVALIDOS";
    // 400: o corpo do pedido nem sequer é JSON válido.
    public const string JsonInvalido = "JSON_INVALIDO";
    // 401: o pedido não traz token (header Authorization: Bearer ...).
    public const string NaoAutenticado = "NAO_AUTENTICADO";
    // 403: o token é válido, mas o utilizador não tem o role que o endpoint pede.
    public const string SemPermissao = "SEM_PERMISSAO";
    // 404: o endereço não existe.
    public const string NaoEncontrado = "NAO_ENCONTRADO";
    // 405: o endereço existe, mas não aceita este verbo (por exemplo, PATCH).
    public const string MetodoNaoPermitido = "METODO_NAO_PERMITIDO";
    // 409: o pedido choca com os dados que já existem.
    public const string Conflito = "CONFLITO";
    // 415: o corpo não vem como JSON (falta o Content-Type: application/json).
    public const string FormatoNaoSuportado = "FORMATO_NAO_SUPORTADO";
    // Outro 4xx sem código próprio.
    public const string PedidoInvalido = "PEDIDO_INVALIDO";
    // 500: um erro inesperado (uma exceção). Os detalhes ficam só na consola da API.
    public const string ErroInterno = "ERRO_INTERNO";

    // Categorias
    // 404: GET, PUT ou DELETE de uma categoria que não existe.
    public const string CategoriaNaoEncontrada = "CATEGORIA_NAO_ENCONTRADA";
    // 409: já há uma categoria com esse nome.
    public const string CategoriaNomeRepetido = "CATEGORIA_NOME_REPETIDO";
    // 409: não se apaga uma categoria que tem produtos.
    public const string CategoriaComProdutos = "CATEGORIA_COM_PRODUTOS";
    // 400: um produto aponta para uma categoria que não existe.
    public const string CategoriaInexistente = "CATEGORIA_INEXISTENTE";

    // Modos de entrega (o mesmo raciocínio das categorias)
    public const string ModoEntregaNaoEncontrado = "MODO_ENTREGA_NAO_ENCONTRADO";
    public const string ModoEntregaNomeRepetido = "MODO_ENTREGA_NOME_REPETIDO";
    // 409: não se apaga um modo de entrega usado por produtos.
    public const string ModoEntregaEmUso = "MODO_ENTREGA_EM_USO";
    public const string ModoEntregaInexistente = "MODO_ENTREGA_INEXISTENTE";

    // Produtos
    public const string ProdutoNaoEncontrado = "PRODUTO_NAO_ENCONTRADO";
    public const string ProdutoNomeRepetido = "PRODUTO_NOME_REPETIDO";

    // Imagens (o campo "imagem" do POST e do PUT de categorias e produtos) e base de dados
    // 400: a imagem não é Base64 válido, ou não é uma imagem PNG, JPEG, GIF ou WebP.
    public const string ImagemInvalida = "IMAGEM_INVALIDA";
    // 400: a imagem tem mais de 2 MB.
    public const string ImagemDemasiadoGrande = "IMAGEM_DEMASIADO_GRANDE";
    // 409: a base de dados recusou a gravação (raro: dois pedidos ao mesmo tempo, por exemplo).
    public const string GravacaoRecusada = "GRAVACAO_RECUSADA";

    // ---------- Ficha 8 (aula B): autenticação ----------
    // 401: o token de acesso passou da validade ("exp"). A app pede outro com o refresh token.
    public const string TokenExpirado = "TOKEN_EXPIRADO";
    // 401: o token não é válido: foi alterado (a assinatura não confere), não foi emitido por esta API,
    // ou não é para esta aplicação. Pedir outro não adianta: é preciso entrar outra vez.
    public const string TokenInvalido = "TOKEN_INVALIDO";
    // 401: email ou palavra-passe errados (de propósito, não se diz qual dos dois).
    public const string CredenciaisInvalidas = "CREDENCIAIS_INVALIDAS";
    // 401: o refresh token já não vale (expirou, já foi usado, ou a sessão foi terminada).
    public const string SessaoExpirada = "SESSAO_EXPIRADA";
    // 403: a conta existe, mas ainda não foi aprovada (funcionários Pendentes, aula A).
    public const string ContaPendente = "CONTA_PENDENTE";
    // 404: o token é válido, mas a conta já foi apagada.
    public const string ContaNaoEncontrada = "CONTA_NAO_ENCONTRADA";
    // 409: já existe uma conta com este email.
    public const string EmailRepetido = "EMAIL_REPETIDO";
    // 400: a palavra-passe não cumpre as regras do Identity.
    public const string PasswordFraca = "PASSWORD_FRACA";

    // ---------- Ficha 8 (aula B): carrinho ----------
    // 409: pede-se mais do que há em stock (a quantidade máxima é o stock, arredondado para baixo).
    public const string StockInsuficiente = "STOCK_INSUFICIENTE";
    // 409: o produto existe, mas não está à venda (Disponivel = false).
    public const string ProdutoIndisponivel = "PRODUTO_INDISPONIVEL";

    // ---------- Ficha 8 (aula C): encomendas ----------
    // 404: a encomenda não existe, ou é de outro cliente (não se diz qual dos dois).
    public const string EncomendaNaoEncontrada = "ENCOMENDA_NAO_ENCONTRADA";
    // 400: não há nada no carrinho para encomendar.
    public const string CarrinhoVazio = "CARRINHO_VAZIO";
    // (409 STOCK_INSUFICIENTE, do carrinho: nenhum produto do carrinho tem stock; não se cria a encomenda.)
    // 400: não veio morada de entrega e a conta também não tem.
    public const string MoradaEmFalta = "MORADA_EM_FALTA";
    // 409: a encomenda não está no estado certo para isto (por exemplo, cancelar uma encomenda já enviada,
    // ou pagar uma que já foi paga). Também acontece se outra pessoa a mudou no mesmo instante.
    public const string EncomendaEstadoInvalido = "ENCOMENDA_ESTADO_INVALIDO";
}
