namespace RCLAPI;

// A configuração da FrutiLândia, num só sítio.
// As duas apps (ProdutosMAUI e ProdutosBlazor) leem daqui.
public static class AppConfig
{
    // Onde está a RESTfulAPI (ficha 6)?
    //   false = localhost: só no PC (Web e Windows Machine). É o mais simples.
    //   true  = Dev Tunnel: funciona em todo o lado, também no emulador Android.
    public const bool UsarTunel = false;

    // localhost: a porta https do launchSettings.json da RESTfulAPI
    public const string ApiUrlLocal = "https://localhost:7000/";

    // Dev Tunnel: o URL do vosso túnel, SEM o /swagger e COM a / no fim
    public const string ApiUrlTunel = "https://jwqpzpdb-7177.uks1.devtunnels.ms/";

    // O endereço que as apps usam (não mexer: muda com o UsarTunel)
    public static string ApiUrl => UsarTunel ? ApiUrlTunel : ApiUrlLocal;

    // Nome do HttpClient que fala com a API (Program.cs e MauiProgram.cs)
    public const string ApiClientName = "RESTfulAPI";

    // Header que salta a página de aviso do Dev Tunnel (ficha 6, secção 3.b);
    // em localhost não faz nada
    public const string DevTunnelHeader = "X-Tunnel-Skip-AntiPhishing-Page";
}
