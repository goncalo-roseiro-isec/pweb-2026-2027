using Microsoft.AspNetCore.Identity;
using RESTfulAPI.Entities;
using System.ComponentModel.DataAnnotations;

namespace RESTfulAPI.Data;

// Os valores possíveis do estado de um utilizador (extra da ficha 5).
// A classe é static: não se criam objetos dela, usa-se diretamente, como em
// EstadoUtilizador.Pendente. Assim o texto "Pendente" fica escrito num só sítio.
public static class EstadoUtilizador
{
    public const string Pendente = "Pendente";
    public const string Activo = "Activo";
}

// O utilizador: a tabela AspNetUsers. Igual à classe da Gestão de Loja.
// A API ainda não o usa (o login é na próxima ficha), mas o AppDbContext precisa dele
// para conhecer as tabelas do Identity que estão na mesma base de dados.
// Herda de IdentityUser, que já traz o Id, o email, o hash da palavra-passe, ...
// Cada propriedade escrita aqui é mais uma coluna da tabela AspNetUsers.
public class ApplicationUser : IdentityUser
{
    // Nome próprio, até 100 caracteres.
    [StringLength(100)]
    public string? Nome { get; set; }

    // Apelido, até 100 caracteres.
    [StringLength(100)]
    public string? Apelido { get; set; }

    // Morada (extra da ficha 5): chave estrangeira int? (o utilizador pode não ter morada)
    // e a navegação para o objeto Morada.
    public int? MoradaId { get; set; }
    public Morada? morada { get; set; }

    // Telemóvel português: 9 dígitos, o primeiro é 9.
    [RegularExpression(@"^9\d{8}$", ErrorMessage = "O número de telemóvel deve ter 9 dígitos e começar com '9'.")]
    public string? Telemovel { get; set; }

    // NIF, validado pelo atributo validarNIF (no fim deste ficheiro).
    [validarNIF(ErrorMessage = "O NIF é inválido.")]
    public long? NIF { get; set; }

    // Fotografia do utilizador, em bytes.
    public byte[]? Fotografia { get; set; }

    // Estado da conta. Um utilizador novo começa como Pendente.
    public string Estado { get; set; } = EstadoUtilizador.Pendente;

    // Data de registo, preenchida quando o objeto é criado (hora UTC).
    public DateTime DataRegisto { get; set; } = DateTime.UtcNow;
}

// Validação do NIF (módulo 11), igual à da Gestão de Loja.
// Um atributo de validação escrito por nós: herda de ValidationAttribute e reescreve o IsValid,
// que recebe o valor do campo e devolve sucesso ou uma mensagem de erro.
public class validarNIF : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value == null)
            return new ValidationResult("O NIF é obrigatório.");

        // "is not long nif": se o valor não for um long, erro; se for, fica na variável nif.
        if (value is not long nif || nif.ToString().Length != 9)
            return new ValidationResult("O NIF deve conter exatamente 9 dígitos.");

        // Soma dos 8 primeiros dígitos, multiplicados por 9, 8, 7, ..., 2.
        // (s[i] - '0') converte o carácter '7' no número 7.
        string s = nif.ToString();
        int total = 0;
        for (int i = 0; i < 8; i++)
            total += (s[i] - '0') * (9 - i);

        // O dígito de controlo é 11 menos o resto da divisão por 11 (10 ou 11 contam como 0).
        int controlo = 11 - (total % 11);
        if (controlo >= 10) controlo = 0;

        // O NIF é válido se o último dígito for igual ao dígito de controlo.
        return controlo == s[8] - '0'
            ? ValidationResult.Success
            : new ValidationResult("O NIF é inválido.");
    }
}
