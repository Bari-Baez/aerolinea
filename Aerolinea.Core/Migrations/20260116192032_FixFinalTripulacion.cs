using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Aerolinea.Core.Migrations
{
    /// <inheritdoc />
    public partial class FixFinalTripulacion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<bool>(
                name: "Estado",
                table: "Tripulacion",
                type: "bit",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "IdEmpleado",
                table: "Tripulacion",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IdEmpleado",
                table: "Tripulacion");

            migrationBuilder.AlterColumn<string>(
                name: "Estado",
                table: "Tripulacion",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit");
        }
    }
}
