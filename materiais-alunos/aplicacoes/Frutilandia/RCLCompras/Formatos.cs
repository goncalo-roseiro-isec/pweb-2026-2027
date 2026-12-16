using System.Globalization;
using RCLAPI.DTOs;

namespace RCLCompras;

// Como se mostram valores e datas nas páginas das encomendas (aula C): um só sítio.
public static class Formatos
{
    private static readonly CultureInfo Portugues = CultureInfo.GetCultureInfo("pt-PT");

    // 12.5 → "12,50 €"
    public static string Euros(decimal valor) => valor.ToString("0.00", Portugues) + " €";

    // A API guarda as datas em UTC; aqui mostram-se na hora local.
    public static string Quando(DateTime utc) =>
        DateTime.SpecifyKind(utc, DateTimeKind.Utc).ToLocalTime().ToString("dd/MM/yyyy HH:mm", Portugues);

    // "Rua do Sol, 10, 3000-123 Coimbra, Portugal" (sem os campos vazios).
    public static string Morada(MoradaDto m) => string.Join(", ",
        new[] { m.Rua, m.Localidade, $"{m.CodigoPostal} {m.Cidade}".Trim(), m.Pais }
            .Where(parte => !string.IsNullOrWhiteSpace(parte)));
}
