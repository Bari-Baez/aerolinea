using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Aerolinea.Core.Migrations
{
    /// <inheritdoc />
    public partial class AgregarFlotaAviones : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AvionId",
                table: "Vuelos",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Sincronizado",
                table: "Ventas",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "Aerolineas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CodigoIATA = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LogoUrl = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Aerolineas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Aviones",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Modelo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Matricula = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CapacidadPasajeros = table.Column<int>(type: "int", nullable: false),
                    AerolineaId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Aviones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Aviones_Aerolineas_AerolineaId",
                        column: x => x.AerolineaId,
                        principalTable: "Aerolineas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Vuelos_AvionId",
                table: "Vuelos",
                column: "AvionId");

            migrationBuilder.CreateIndex(
                name: "IX_Aviones_AerolineaId",
                table: "Aviones",
                column: "AerolineaId");

            migrationBuilder.AddForeignKey(
                name: "FK_Vuelos_Aviones_AvionId",
                table: "Vuelos",
                column: "AvionId",
                principalTable: "Aviones",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Vuelos_Aviones_AvionId",
                table: "Vuelos");

            migrationBuilder.DropTable(
                name: "Aviones");

            migrationBuilder.DropTable(
                name: "Aerolineas");

            migrationBuilder.DropIndex(
                name: "IX_Vuelos_AvionId",
                table: "Vuelos");

            migrationBuilder.DropColumn(
                name: "AvionId",
                table: "Vuelos");

            migrationBuilder.DropColumn(
                name: "Sincronizado",
                table: "Ventas");
        }
    }
}
