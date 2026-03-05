using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Aerolinea.Core.Migrations
{
    /// <inheritdoc />
    public partial class QuitarAsientosDeVuelo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Ventas_VueloId",
                table: "Ventas");

            // ✅ ESTOS SÍ SE DEBEN BORRAR (Asientos)
            migrationBuilder.DropColumn(
                name: "AsientosDisponibles",
                table: "Vuelos");

            migrationBuilder.DropColumn(
                name: "AsientosTotales",
                table: "Vuelos");

            migrationBuilder.AlterColumn<string>(
                name: "NumeroAsiento",
                table: "Ventas",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            // Verificamos si la columna CodigoTicket ya existe antes de agregarla (por seguridad)
            // Si es una migración limpia, déjalo así. Si te da error de que ya existe, comenta esto también.
            migrationBuilder.AddColumn<Guid>(
                name: "CodigoTicket",
                table: "Ventas",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateTable(
                name: "Rutas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Origen = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Destino = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PrecioBase = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DuracionMinutos = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rutas", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Ventas_VueloId_NumeroAsiento",
                table: "Ventas",
                columns: new[] { "VueloId", "NumeroAsiento" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Rutas");

            migrationBuilder.DropIndex(
                name: "IX_Ventas_VueloId_NumeroAsiento",
                table: "Ventas");

            migrationBuilder.DropColumn(
                name: "CodigoTicket",
                table: "Ventas");

            migrationBuilder.AddColumn<int>(
                name: "AsientosDisponibles",
                table: "Vuelos",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "AsientosTotales",
                table: "Vuelos",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "NumeroAsiento",
                table: "Ventas",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddColumn<string>(
                name: "LogoUrl",
                table: "Aerolineas",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Ventas_VueloId",
                table: "Ventas",
                column: "VueloId");
        }
    }
}