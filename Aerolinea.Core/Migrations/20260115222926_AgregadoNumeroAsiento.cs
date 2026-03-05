using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Aerolinea.Core.Migrations
{
    /// <inheritdoc />
    public partial class AgregadoNumeroAsiento : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UsuarioVendedorId",
                table: "Ventas");

            migrationBuilder.AddColumn<string>(
                name: "NumeroAsiento",
                table: "Ventas",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NumeroAsiento",
                table: "Ventas");

            migrationBuilder.AddColumn<int>(
                name: "UsuarioVendedorId",
                table: "Ventas",
                type: "int",
                nullable: true);
        }
    }
}
