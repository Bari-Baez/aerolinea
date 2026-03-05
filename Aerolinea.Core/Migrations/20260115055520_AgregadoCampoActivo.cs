using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Aerolinea.Core.Migrations
{
    /// <inheritdoc />
    public partial class AgregadoCampoActivo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Fecha",
                table: "Vuelos",
                newName: "FechaSalida");

            migrationBuilder.RenameColumn(
                name: "CodigoUnico",
                table: "Ventas",
                newName: "CodigoReserva");

            migrationBuilder.AddColumn<int>(
                name: "AsientosTotales",
                table: "Vuelos",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "CodigoVuelo",
                table: "Vuelos",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Estado",
                table: "Vuelos",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaLlegada",
                table: "Vuelos",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Canal",
                table: "Ventas",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "EstadoPago",
                table: "Ventas",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "Impuestos",
                table: "Ventas",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "PasajeroDocumento",
                table: "Ventas",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "UsuarioVendedorId",
                table: "Ventas",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Activo",
                table: "Usuarios",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "CierresCaja",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FechaCierre = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UsuarioCajeroId = table.Column<int>(type: "int", nullable: false),
                    TotalVendidoSistema = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalDineroFisico = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Diferencia = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Comentarios = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CierresCaja", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Tripulacion",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CodigoEmpleado = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Cargo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tripulacion", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Asignaciones",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VueloId = table.Column<int>(type: "int", nullable: false),
                    TripulacionId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Asignaciones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Asignaciones_Tripulacion_TripulacionId",
                        column: x => x.TripulacionId,
                        principalTable: "Tripulacion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Asignaciones_Vuelos_VueloId",
                        column: x => x.VueloId,
                        principalTable: "Vuelos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Asignaciones_TripulacionId",
                table: "Asignaciones",
                column: "TripulacionId");

            migrationBuilder.CreateIndex(
                name: "IX_Asignaciones_VueloId",
                table: "Asignaciones",
                column: "VueloId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Asignaciones");

            migrationBuilder.DropTable(
                name: "CierresCaja");

            migrationBuilder.DropTable(
                name: "Tripulacion");

            migrationBuilder.DropColumn(
                name: "AsientosTotales",
                table: "Vuelos");

            migrationBuilder.DropColumn(
                name: "CodigoVuelo",
                table: "Vuelos");

            migrationBuilder.DropColumn(
                name: "Estado",
                table: "Vuelos");

            migrationBuilder.DropColumn(
                name: "FechaLlegada",
                table: "Vuelos");

            migrationBuilder.DropColumn(
                name: "Canal",
                table: "Ventas");

            migrationBuilder.DropColumn(
                name: "EstadoPago",
                table: "Ventas");

            migrationBuilder.DropColumn(
                name: "Impuestos",
                table: "Ventas");

            migrationBuilder.DropColumn(
                name: "PasajeroDocumento",
                table: "Ventas");

            migrationBuilder.DropColumn(
                name: "UsuarioVendedorId",
                table: "Ventas");

            migrationBuilder.DropColumn(
                name: "Activo",
                table: "Usuarios");

            migrationBuilder.RenameColumn(
                name: "FechaSalida",
                table: "Vuelos",
                newName: "Fecha");

            migrationBuilder.RenameColumn(
                name: "CodigoReserva",
                table: "Ventas",
                newName: "CodigoUnico");
        }
    }
}
