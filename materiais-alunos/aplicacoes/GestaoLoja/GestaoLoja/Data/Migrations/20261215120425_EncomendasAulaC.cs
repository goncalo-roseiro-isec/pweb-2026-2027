using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestaoLoja.Data.Migrations
{
    /// <inheritdoc />
    public partial class EncomendasAulaC : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_LinhasEncomenda_Quantidade",
                table: "LinhasEncomenda");

            migrationBuilder.RenameColumn(
                name: "Quantidade",
                table: "LinhasEncomenda",
                newName: "QuantidadePedida");

            migrationBuilder.AddColumn<int>(
                name: "QuantidadeConfirmada",
                table: "LinhasEncomenda",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "CodigoExpedicao",
                table: "Encomendas",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmailCliente",
                table: "Encomendas",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "TelemovelCliente",
                table: "Encomendas",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "AcoesEncomenda",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EncomendaId = table.Column<int>(type: "int", nullable: false),
                    Data = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EstadoAnterior = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    EstadoNovo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Descricao = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    UtilizadorId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    NomeUtilizador = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Perfil = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AcoesEncomenda", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AcoesEncomenda_Encomendas_EncomendaId",
                        column: x => x.EncomendaId,
                        principalTable: "Encomendas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.AddCheckConstraint(
                name: "CK_LinhasEncomenda_QuantidadeConfirmada",
                table: "LinhasEncomenda",
                sql: "[QuantidadeConfirmada] >= 0 AND [QuantidadeConfirmada] <= [QuantidadePedida]");

            migrationBuilder.AddCheckConstraint(
                name: "CK_LinhasEncomenda_QuantidadePedida",
                table: "LinhasEncomenda",
                sql: "[QuantidadePedida] > 0");

            migrationBuilder.CreateIndex(
                name: "IX_AcoesEncomenda_EncomendaId",
                table: "AcoesEncomenda",
                column: "EncomendaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AcoesEncomenda");

            migrationBuilder.DropCheckConstraint(
                name: "CK_LinhasEncomenda_QuantidadeConfirmada",
                table: "LinhasEncomenda");

            migrationBuilder.DropCheckConstraint(
                name: "CK_LinhasEncomenda_QuantidadePedida",
                table: "LinhasEncomenda");

            migrationBuilder.DropColumn(
                name: "QuantidadeConfirmada",
                table: "LinhasEncomenda");

            migrationBuilder.DropColumn(
                name: "CodigoExpedicao",
                table: "Encomendas");

            migrationBuilder.DropColumn(
                name: "EmailCliente",
                table: "Encomendas");

            migrationBuilder.DropColumn(
                name: "TelemovelCliente",
                table: "Encomendas");

            migrationBuilder.RenameColumn(
                name: "QuantidadePedida",
                table: "LinhasEncomenda",
                newName: "Quantidade");

            migrationBuilder.AddCheckConstraint(
                name: "CK_LinhasEncomenda_Quantidade",
                table: "LinhasEncomenda",
                sql: "[Quantidade] > 0");
        }
    }
}
