using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AlterarTabelaUsuarios : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "usuarios",
                keyColumn: "IdUsuario",
                keyValue: 1);

            migrationBuilder.AlterColumn<int>(
                name: "Role",
                table: "usuarios",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Role",
                table: "usuarios",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.InsertData(
                table: "usuarios",
                columns: new[] { "IdUsuario", "Email", "Nome", "Role", "SenhaHash" },
                values: new object[] { 1, "alvim36@yahoo.com.br", "Alexandre Eletricista", "Eletricista", "$2a$11$u12hEmpedoMcmNJxdSgGfuq8Sb8ojBe366EwBPXAPl3GA3NFKUvEG" });
        }
    }
}
