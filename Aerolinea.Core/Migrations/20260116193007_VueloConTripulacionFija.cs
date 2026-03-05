using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Aerolinea.Core.Migrations
{
    /// <inheritdoc />
    public partial class VueloConTripulacionFija : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PilotoId",
                table: "Vuelos",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Tripulante1Id",
                table: "Vuelos",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Tripulante2Id",
                table: "Vuelos",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Vuelos_PilotoId",
                table: "Vuelos",
                column: "PilotoId");

            migrationBuilder.CreateIndex(
                name: "IX_Vuelos_Tripulante1Id",
                table: "Vuelos",
                column: "Tripulante1Id");

            migrationBuilder.CreateIndex(
                name: "IX_Vuelos_Tripulante2Id",
                table: "Vuelos",
                column: "Tripulante2Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Vuelos_Tripulacion_PilotoId",
                table: "Vuelos",
                column: "PilotoId",
                principalTable: "Tripulacion",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Vuelos_Tripulacion_Tripulante1Id",
                table: "Vuelos",
                column: "Tripulante1Id",
                principalTable: "Tripulacion",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Vuelos_Tripulacion_Tripulante2Id",
                table: "Vuelos",
                column: "Tripulante2Id",
                principalTable: "Tripulacion",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Vuelos_Tripulacion_PilotoId",
                table: "Vuelos");

            migrationBuilder.DropForeignKey(
                name: "FK_Vuelos_Tripulacion_Tripulante1Id",
                table: "Vuelos");

            migrationBuilder.DropForeignKey(
                name: "FK_Vuelos_Tripulacion_Tripulante2Id",
                table: "Vuelos");

            migrationBuilder.DropIndex(
                name: "IX_Vuelos_PilotoId",
                table: "Vuelos");

            migrationBuilder.DropIndex(
                name: "IX_Vuelos_Tripulante1Id",
                table: "Vuelos");

            migrationBuilder.DropIndex(
                name: "IX_Vuelos_Tripulante2Id",
                table: "Vuelos");

            migrationBuilder.DropColumn(
                name: "PilotoId",
                table: "Vuelos");

            migrationBuilder.DropColumn(
                name: "Tripulante1Id",
                table: "Vuelos");

            migrationBuilder.DropColumn(
                name: "Tripulante2Id",
                table: "Vuelos");
        }
    }
}
