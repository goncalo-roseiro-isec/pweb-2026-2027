using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RESTfulAPI.Entities;

namespace RESTfulAPI.Data;

// O contexto da API: a ponte entre o C# e a base de dados FrutariaPWeb (a mesma da Gestão de Loja).
// Herda de IdentityDbContext<ApplicationUser> para conhecer as tabelas AspNetUsers, AspNetRoles, ...
// que já existem na base de dados (criadas pela Gestão de Loja).
// IMPORTANTE: a API não cria migrations. O esquema da base de dados pertence à Gestão de Loja;
// este contexto só tem de o descrever corretamente.
// (options): construtor primário. As opções (que base de dados, que servidor) chegam do
// AddDbContext no Program.cs, e passam para a classe base.
public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    // Cada DbSet é uma tabela. Os nomes dos DbSet são os nomes das tabelas:
    // têm de ser iguais aos da Gestão de Loja.
    public DbSet<Categoria> Categorias { get; set; }
    public DbSet<Produto> Produtos { get; set; }
    public DbSet<ModoEntrega> ModosEntrega { get; set; }
    public DbSet<Morada> Moradas { get; set; }

    // Ficha 8: as tabelas novas da Gestão de Loja (migration FavoritosCarrinhoEncomendas).
    public DbSet<Favorito> Favoritos { get; set; }
    public DbSet<CarrinhoItem> CarrinhoItens { get; set; }
    public DbSet<Encomenda> Encomendas { get; set; }
    public DbSet<LinhaEncomenda> LinhasEncomenda { get; set; }
    // Aula C: o histórico das encomendas.
    public DbSet<AcaoEncomenda> AcoesEncomenda { get; set; }

    // Chamado uma vez, quando o EF Core monta o modelo: aqui descrevem-se as regras
    // que os atributos das classes não conseguem dizer (índices, restrições).
    protected override void OnModelCreating(ModelBuilder builder)
    {
        // Primeiro, as tabelas do Identity (AspNetUsers, ...). Sem esta linha, o EF Core não as conhece.
        base.OnModelCreating(builder);

        // As mesmas regras da Gestão de Loja (extra da ficha 5): nomes únicos.
        // Um índice único faz a base de dados recusar dois produtos com o mesmo nome.
        builder.Entity<Categoria>().HasIndex(c => c.Nome).IsUnique();
        builder.Entity<Produto>().HasIndex(p => p.Nome).IsUnique();
        builder.Entity<ModoEntrega>().HasIndex(m => m.Nome).IsUnique();

        // Restrições CHECK do produto: a base de dados recusa linhas que não as cumpram,
        // mesmo que alguém se esqueça de validar no C#.
        builder.Entity<Produto>().ToTable(t =>
        {
            t.HasCheckConstraint("CK_Produtos_Preco", "[Preco] > 0");
            t.HasCheckConstraint("CK_Produtos_EmStock", "[EmStock] >= 0");
            t.HasCheckConstraint("CK_Produtos_DisponivelComStock", "[Disponivel] = 0 OR [EmStock] > 0");
            t.HasCheckConstraint("CK_Produtos_TaxaIva", $"[TaxaIva] IN ({string.Join(", ", TaxasIva.Todas)})");
        });

        // ---------- Ficha 8: as mesmas regras do ApplicationDbContext da Gestão de Loja ----------
        // A API não cria migrations, mas o EF Core tem de saber as chaves, os índices e as ligações
        // para gerar o SQL certo (por exemplo, o Include das linhas de uma encomenda).
        builder.Entity<Produto>().Property(p => p.TaxaIva).HasDefaultValue(TaxasIva.Reduzida);

        builder.Entity<Favorito>().HasKey(f => new { f.UtilizadorId, f.ProdutoId });
        builder.Entity<Favorito>().HasOne<ApplicationUser>().WithMany()
            .HasForeignKey(f => f.UtilizadorId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<Favorito>().HasOne(f => f.produto).WithMany()
            .HasForeignKey(f => f.ProdutoId).OnDelete(DeleteBehavior.Cascade);

        builder.Entity<CarrinhoItem>().HasIndex(c => new { c.UtilizadorId, c.ProdutoId }).IsUnique();
        builder.Entity<CarrinhoItem>().HasOne<ApplicationUser>().WithMany()
            .HasForeignKey(c => c.UtilizadorId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<CarrinhoItem>().HasOne(c => c.produto).WithMany()
            .HasForeignKey(c => c.ProdutoId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<CarrinhoItem>().ToTable(t => t.HasCheckConstraint("CK_CarrinhoItens_Quantidade", "[Quantidade] > 0"));

        builder.Entity<Encomenda>().HasIndex(e => e.Numero).IsUnique();
        builder.Entity<Encomenda>().HasOne<ApplicationUser>().WithMany()
            .HasForeignKey(e => e.UtilizadorId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<Encomenda>().HasOne(e => e.moradaentrega).WithMany()
            .HasForeignKey(e => e.MoradaEntregaId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<Encomenda>().HasOne(e => e.moradafaturacao).WithMany()
            .HasForeignKey(e => e.MoradaFaturacaoId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<Encomenda>().ToTable(t => t.HasCheckConstraint("CK_Encomendas_Total", "[Total] >= 0"));

        builder.Entity<LinhaEncomenda>().HasOne(l => l.encomenda).WithMany(e => e.linhas)
            .HasForeignKey(l => l.EncomendaId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<LinhaEncomenda>().HasOne(l => l.produto).WithMany()
            .HasForeignKey(l => l.ProdutoId).OnDelete(DeleteBehavior.SetNull);
        // Aula C: as mesmas restrições e relações da Gestão de Loja (o esquema é dela).
        builder.Entity<LinhaEncomenda>().ToTable(t =>
        {
            t.HasCheckConstraint("CK_LinhasEncomenda_QuantidadePedida", "[QuantidadePedida] > 0");
            t.HasCheckConstraint("CK_LinhasEncomenda_QuantidadeConfirmada",
                "[QuantidadeConfirmada] >= 0 AND [QuantidadeConfirmada] <= [QuantidadePedida]");
        });
        builder.Entity<AcaoEncomenda>().HasOne(a => a.encomenda).WithMany(e => e.acoes)
            .HasForeignKey(a => a.EncomendaId).OnDelete(DeleteBehavior.Cascade);
    }
}
