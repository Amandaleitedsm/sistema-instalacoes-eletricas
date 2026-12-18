using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class NovaColunaEnderecos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "IdEndereco",
                table: "agenda_visitas",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_agenda_visitas_IdEndereco",
                table: "agenda_visitas",
                column: "IdEndereco");

            migrationBuilder.AddForeignKey(
                name: "FK_agenda_visitas_enderecos_clientes_IdEndereco",
                table: "agenda_visitas",
                column: "IdEndereco",
                principalTable: "enderecos_clientes",
                principalColumn: "IdEndereco",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_agenda_visitas_enderecos_clientes_IdEndereco",
                table: "agenda_visitas");

            migrationBuilder.DropIndex(
                name: "IX_agenda_visitas_IdEndereco",
                table: "agenda_visitas");

            migrationBuilder.DropColumn(
                name: "IdEndereco",
                table: "agenda_visitas");
        }
    }
}
