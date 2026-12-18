using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AjustarRelacionamentosOrcamento : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "IdEndereco",
                table: "orcamentos",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "DistanciaKm",
                table: "orcamento_custos_adicionais",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "IdDeslocamento",
                table: "orcamento_custos_adicionais",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "ValorAlimentacaoCalculado",
                table: "orcamento_custos_adicionais",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateIndex(
                name: "IX_orcamentos_IdEndereco",
                table: "orcamentos",
                column: "IdEndereco");

            migrationBuilder.CreateIndex(
                name: "IX_orcamento_custos_adicionais_IdDeslocamento",
                table: "orcamento_custos_adicionais",
                column: "IdDeslocamento");

            migrationBuilder.AddForeignKey(
                name: "FK_orcamento_custos_adicionais_regras_deslocamento_IdDeslocamento",
                table: "orcamento_custos_adicionais",
                column: "IdDeslocamento",
                principalTable: "regras_deslocamento",
                principalColumn: "IdRegra",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_orcamentos_enderecos_clientes_IdEndereco",
                table: "orcamentos",
                column: "IdEndereco",
                principalTable: "enderecos_clientes",
                principalColumn: "IdEndereco",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_orcamento_custos_adicionais_regras_deslocamento_IdDeslocamento",
                table: "orcamento_custos_adicionais");

            migrationBuilder.DropForeignKey(
                name: "FK_orcamentos_enderecos_clientes_IdEndereco",
                table: "orcamentos");

            migrationBuilder.DropIndex(
                name: "IX_orcamentos_IdEndereco",
                table: "orcamentos");

            migrationBuilder.DropIndex(
                name: "IX_orcamento_custos_adicionais_IdDeslocamento",
                table: "orcamento_custos_adicionais");

            migrationBuilder.DropColumn(
                name: "IdEndereco",
                table: "orcamentos");

            migrationBuilder.DropColumn(
                name: "DistanciaKm",
                table: "orcamento_custos_adicionais");

            migrationBuilder.DropColumn(
                name: "IdDeslocamento",
                table: "orcamento_custos_adicionais");

            migrationBuilder.DropColumn(
                name: "ValorAlimentacaoCalculado",
                table: "orcamento_custos_adicionais");
        }
    }
}
