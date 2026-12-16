using System.ComponentModel.DataAnnotations;

namespace RESTfulAPI.Entities;

// Uma morada (extra da ficha 5), numa tabela própria: Moradas.
// Cada ApplicationUser pode ter uma (MoradaId). A API ainda não a usa:
// está aqui porque o AppDbContext tem de descrever todas as tabelas que existem.
public class Morada
{
    // Chave primária, atribuída pela base de dados.
    public int Id { get; set; }

    // Rua e número da porta, até 100 caracteres.
    [StringLength(100)]
    public string? Rua { get; set; }

    // Localidade (freguesia ou lugar), até 100 caracteres.
    [StringLength(100)]
    public string? Localidade { get; set; }

    // Cidade, até 100 caracteres.
    [StringLength(100)]
    public string? Cidade { get; set; }

    // Código postal português: quatro dígitos, hífen, três dígitos (por exemplo 3030-199).
    [StringLength(8)]
    [RegularExpression(@"^\d{4}-\d{3}$", ErrorMessage = "O código postal deve estar no formato '1234-567'.")]
    public string? CodigoPostal { get; set; }

    // País, até 100 caracteres.
    [StringLength(100)]
    public string? Pais { get; set; }
}
