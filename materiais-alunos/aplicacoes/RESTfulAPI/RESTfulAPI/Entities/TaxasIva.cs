namespace RESTfulAPI.Entities;

// Copiada da Gestão de Loja (ficha 8): só muda o namespace. Se as taxas mudarem lá, copia-se para aqui.
// As taxas de IVA da loja (ficha 8), em percentagem, num só sítio.
// Mesma ideia do EstadoUtilizador e do EstadoEncomenda: os valores ficam escritos aqui,
// e todo o resto (validação, restrição da base de dados, caixa de escolha) lê esta classe.
// Se a lei mudar: muda-se aqui, faz-se Add-Migration (a restrição CHECK é atualizada) e Update-Database.
// As encomendas antigas não mudam: cada linha guarda uma cópia da taxa do momento da compra.
public static class TaxasIva
{
    public const int Reduzida = 6;
    public const int Intermedia = 13;
    public const int Normal = 23;

    // Todas as taxas válidas, da mais baixa para a mais alta.
    public static readonly int[] Todas = [Reduzida, Intermedia, Normal];

    // O nome de uma taxa, para mostrar: 13 → "Intermédia".
    public static string Nome(int taxa) => taxa switch
    {
        Reduzida => "Reduzida",
        Intermedia => "Intermédia",
        Normal => "Normal",
        _ => "Desconhecida"
    };
}
