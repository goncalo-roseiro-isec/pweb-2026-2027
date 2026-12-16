using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestaoLoja.Data.Migrations
{
    /// <inheritdoc />
    public partial class FavoritosCarrinhoEncomendas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TaxaIva",
                table: "Produtos",
                type: "int",
                nullable: false,
                defaultValue: 6);

            migrationBuilder.CreateTable(
                name: "CarrinhoItens",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UtilizadorId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    ProdutoId = table.Column<int>(type: "int", nullable: false),
                    Quantidade = table.Column<int>(type: "int", nullable: false),
                    DataAdicao = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CarrinhoItens", x => x.Id);
                    table.CheckConstraint("CK_CarrinhoItens_Quantidade", "[Quantidade] > 0");
                    table.ForeignKey(
                        name: "FK_CarrinhoItens_AspNetUsers_UtilizadorId",
                        column: x => x.UtilizadorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CarrinhoItens_Produtos_ProdutoId",
                        column: x => x.ProdutoId,
                        principalTable: "Produtos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Encomendas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Numero = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    UtilizadorId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    Data = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    NomeCliente = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    NifFaturacao = table.Column<long>(type: "bigint", nullable: true),
                    MoradaEntregaId = table.Column<int>(type: "int", nullable: false),
                    MoradaFaturacaoId = table.Column<int>(type: "int", nullable: false),
                    TotalSemIva = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    TotalIva = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    Total = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    DataPagamento = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReferenciaPagamento = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Encomendas", x => x.Id);
                    table.CheckConstraint("CK_Encomendas_Total", "[Total] >= 0");
                    table.ForeignKey(
                        name: "FK_Encomendas_AspNetUsers_UtilizadorId",
                        column: x => x.UtilizadorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Encomendas_Moradas_MoradaEntregaId",
                        column: x => x.MoradaEntregaId,
                        principalTable: "Moradas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Encomendas_Moradas_MoradaFaturacaoId",
                        column: x => x.MoradaFaturacaoId,
                        principalTable: "Moradas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Favoritos",
                columns: table => new
                {
                    UtilizadorId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    ProdutoId = table.Column<int>(type: "int", nullable: false),
                    DataAdicao = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Favoritos", x => new { x.UtilizadorId, x.ProdutoId });
                    table.ForeignKey(
                        name: "FK_Favoritos_AspNetUsers_UtilizadorId",
                        column: x => x.UtilizadorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Favoritos_Produtos_ProdutoId",
                        column: x => x.ProdutoId,
                        principalTable: "Produtos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LinhasEncomenda",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EncomendaId = table.Column<int>(type: "int", nullable: false),
                    ProdutoId = table.Column<int>(type: "int", nullable: true),
                    NomeProduto = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DetalheProduto = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ModoEntregaNome = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PrecoUnitario = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    TaxaIva = table.Column<int>(type: "int", nullable: false),
                    Quantidade = table.Column<int>(type: "int", nullable: false),
                    TotalLinha = table.Column<decimal>(type: "decimal(10,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LinhasEncomenda", x => x.Id);
                    table.CheckConstraint("CK_LinhasEncomenda_Quantidade", "[Quantidade] > 0");
                    table.ForeignKey(
                        name: "FK_LinhasEncomenda_Encomendas_EncomendaId",
                        column: x => x.EncomendaId,
                        principalTable: "Encomendas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LinhasEncomenda_Produtos_ProdutoId",
                        column: x => x.ProdutoId,
                        principalTable: "Produtos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.AddCheckConstraint(
                name: "CK_Produtos_TaxaIva",
                table: "Produtos",
                sql: "[TaxaIva] IN (6, 13, 23)");

            migrationBuilder.CreateIndex(
                name: "IX_CarrinhoItens_ProdutoId",
                table: "CarrinhoItens",
                column: "ProdutoId");

            migrationBuilder.CreateIndex(
                name: "IX_CarrinhoItens_UtilizadorId_ProdutoId",
                table: "CarrinhoItens",
                columns: new[] { "UtilizadorId", "ProdutoId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Encomendas_MoradaEntregaId",
                table: "Encomendas",
                column: "MoradaEntregaId");

            migrationBuilder.CreateIndex(
                name: "IX_Encomendas_MoradaFaturacaoId",
                table: "Encomendas",
                column: "MoradaFaturacaoId");

            migrationBuilder.CreateIndex(
                name: "IX_Encomendas_Numero",
                table: "Encomendas",
                column: "Numero",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Encomendas_UtilizadorId",
                table: "Encomendas",
                column: "UtilizadorId");

            migrationBuilder.CreateIndex(
                name: "IX_Favoritos_ProdutoId",
                table: "Favoritos",
                column: "ProdutoId");

            migrationBuilder.CreateIndex(
                name: "IX_LinhasEncomenda_EncomendaId",
                table: "LinhasEncomenda",
                column: "EncomendaId");

            migrationBuilder.CreateIndex(
                name: "IX_LinhasEncomenda_ProdutoId",
                table: "LinhasEncomenda",
                column: "ProdutoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CarrinhoItens");

            migrationBuilder.DropTable(
                name: "Favoritos");

            migrationBuilder.DropTable(
                name: "LinhasEncomenda");

            migrationBuilder.DropTable(
                name: "Encomendas");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Produtos_TaxaIva",
                table: "Produtos");

            migrationBuilder.DropColumn(
                name: "TaxaIva",
                table: "Produtos");
        }
    }
}
