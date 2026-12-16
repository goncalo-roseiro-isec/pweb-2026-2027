using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
// O namespace onde estão as nossas entidades: Categoria, Produto e ModoEntrega.
using GestaoLoja.Entities;

namespace GestaoLoja.Data;

// O contexto representa a base de dados no código C#.
// Herda de IdentityDbContext, por isso já traz as tabelas dos utilizadores e dos roles.
public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    // Registo das nossas entidades no contexto. Cada DbSet passa a ser uma tabela
    // da base de dados, com o nome da propriedade: Categorias, Produtos e ModosEntrega.
    // É também por aqui que se leem e gravam os dados, por exemplo context.Produtos.
    public DbSet<Categoria> Categorias { get; set; }
    public DbSet<Produto> Produtos { get; set; }
    public DbSet<ModoEntrega> ModosEntrega { get; set; }

    // Extra da ficha 5: as moradas, numa tabela própria.
    public DbSet<Morada> Moradas { get; set; }

    // Ficha 8: favoritos, carrinho e encomendas dos clientes da FrutiLândia.
    public DbSet<Favorito> Favoritos { get; set; }
    public DbSet<CarrinhoItem> CarrinhoItens { get; set; }
    public DbSet<Encomenda> Encomendas { get; set; }
    public DbSet<LinhaEncomenda> LinhasEncomenda { get; set; }
    // Aula C: o histórico das encomendas.
    public DbSet<AcaoEncomenda> AcoesEncomenda { get; set; }

    // Regras da base de dados (extra da ficha 5). São a última garantia: valem para
    // qualquer código que grave nestas tabelas (as páginas, a API, um script).
    // Ficam aqui, e não nas entidades, porque são regras de armazenamento.
    protected override void OnModelCreating(ModelBuilder builder)
    {
        // Obrigatório: configura as tabelas do Identity (AspNetUsers, AspNetRoles, ...).
        base.OnModelCreating(builder);

        // Nomes únicos: um índice único não deixa gravar dois registos com o mesmo nome.
        // O SQL Server não distingue maiúsculas: "Laranja" e "laranja" contam como iguais.
        builder.Entity<Categoria>().HasIndex(c => c.Nome).IsUnique();
        builder.Entity<Produto>().HasIndex(p => p.Nome).IsUnique();
        builder.Entity<ModoEntrega>().HasIndex(m => m.Nome).IsUnique();

        // Restrições CHECK: a base de dados recusa linhas que não cumpram estas condições.
        builder.Entity<Produto>().ToTable(t =>
        {
            t.HasCheckConstraint("CK_Produtos_Preco", "[Preco] > 0");
            t.HasCheckConstraint("CK_Produtos_EmStock", "[EmStock] >= 0");
            t.HasCheckConstraint("CK_Produtos_DisponivelComStock", "[Disponivel] = 0 OR [EmStock] > 0");
            // Ficha 8: só as taxas da classe TaxasIva. O SQL é montado a partir das constantes:
            // "[TaxaIva] IN (6, 13, 23)". Se as constantes mudarem, o Add-Migration deteta-o
            // e atualiza a restrição. Os valores ficam escritos num só sítio.
            t.HasCheckConstraint("CK_Produtos_TaxaIva", $"[TaxaIva] IN ({string.Join(", ", TaxasIva.Todas)})");
        });

        // Ficha 8: os produtos que já existem ficam com a taxa Reduzida (sem isto, a migration
        // punha 0, e a restrição acima recusava-os).
        builder.Entity<Produto>().Property(p => p.TaxaIva).HasDefaultValue(TaxasIva.Reduzida);

        // ---------- Ficha 8: favoritos ----------
        // Chave composta: o par (cliente, produto). Um favorito não precisa de Id.
        builder.Entity<Favorito>().HasKey(f => new { f.UtilizadorId, f.ProdutoId });
        // Ligação ao utilizador sem navegação (a classe Favorito não precisa do objeto utilizador).
        // Cascade: apagar o utilizador apaga os seus favoritos; apagar o produto também.
        builder.Entity<Favorito>().HasOne<ApplicationUser>().WithMany()
            .HasForeignKey(f => f.UtilizadorId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<Favorito>().HasOne(f => f.produto).WithMany()
            .HasForeignKey(f => f.ProdutoId).OnDelete(DeleteBehavior.Cascade);

        // ---------- Ficha 8: carrinho ----------
        // Uma só linha por cliente e produto.
        builder.Entity<CarrinhoItem>().HasIndex(c => new { c.UtilizadorId, c.ProdutoId }).IsUnique();
        builder.Entity<CarrinhoItem>().HasOne<ApplicationUser>().WithMany()
            .HasForeignKey(c => c.UtilizadorId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<CarrinhoItem>().HasOne(c => c.produto).WithMany()
            .HasForeignKey(c => c.ProdutoId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<CarrinhoItem>().ToTable(t => t.HasCheckConstraint("CK_CarrinhoItens_Quantidade", "[Quantidade] > 0"));

        // ---------- Ficha 8: encomendas ----------
        builder.Entity<Encomenda>().HasIndex(e => e.Numero).IsUnique();
        // Restrict: não se apaga um utilizador que tenha encomendas (são documentos da loja).
        builder.Entity<Encomenda>().HasOne<ApplicationUser>().WithMany()
            .HasForeignKey(e => e.UtilizadorId).OnDelete(DeleteBehavior.Restrict);
        // As duas moradas: Restrict obrigatório. Duas chaves estrangeiras para a mesma tabela
        // com Cascade dão erro no SQL Server ("multiple cascade paths") ao aplicar a migration.
        builder.Entity<Encomenda>().HasOne(e => e.moradaentrega).WithMany()
            .HasForeignKey(e => e.MoradaEntregaId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<Encomenda>().HasOne(e => e.moradafaturacao).WithMany()
            .HasForeignKey(e => e.MoradaFaturacaoId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<Encomenda>().ToTable(t => t.HasCheckConstraint("CK_Encomendas_Total", "[Total] >= 0"));

        // As linhas: apagar a encomenda apaga as linhas; apagar o produto deixa a linha (ProdutoId = NULL).
        builder.Entity<LinhaEncomenda>().HasOne(l => l.encomenda).WithMany(e => e.linhas)
            .HasForeignKey(l => l.EncomendaId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<LinhaEncomenda>().HasOne(l => l.produto).WithMany()
            .HasForeignKey(l => l.ProdutoId).OnDelete(DeleteBehavior.SetNull);
        // Aula C: a quantidade pedida é sempre positiva; a confirmada vai de 0 até à pedida.
        // (Substituem a CK_LinhasEncomenda_Quantidade da aula A: a coluna Quantidade deu lugar a estas duas.)
        builder.Entity<LinhaEncomenda>().ToTable(t =>
        {
            t.HasCheckConstraint("CK_LinhasEncomenda_QuantidadePedida", "[QuantidadePedida] > 0");
            t.HasCheckConstraint("CK_LinhasEncomenda_QuantidadeConfirmada",
                "[QuantidadeConfirmada] >= 0 AND [QuantidadeConfirmada] <= [QuantidadePedida]");
        });

        // ---------- Ficha 8 (aula C): o histórico das encomendas ----------
        // Apagar a encomenda apaga o histórico. Sem ligação ao utilizador (ver AcaoEncomenda).
        builder.Entity<AcaoEncomenda>().HasOne(a => a.encomenda).WithMany(e => e.acoes)
            .HasForeignKey(a => a.EncomendaId).OnDelete(DeleteBehavior.Cascade);
    }
}