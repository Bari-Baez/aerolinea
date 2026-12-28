using Aerolinea.Core.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;

namespace Aerolinea.Core
{
    public class AppDbContext : DbContext
    {
        // --- CONSTRUCTOR 1: INYECCIÓN DE DEPENDENCIAS ---
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // --- CONSTRUCTOR 2: INSTANCIACIÓN MANUAL (Desktop/Migraciones) ---
        public AppDbContext()
        {
        }

        // ==========================================
        //            TABLAS DE LA BASE DE DATOS
        // ==========================================

        public DbSet<AerolineaEntity> Aerolineas { get; set; }
        public DbSet<Avion> Aviones { get; set; }
        public DbSet<Ruta> Rutas { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Vuelo> Vuelos { get; set; }
        public DbSet<Tripulacion> Tripulacion { get; set; }
        public DbSet<AsignacionTripulacion> Asignaciones { get; set; }
        public DbSet<Venta> Ventas { get; set; }
        public DbSet<CierreCaja> CierresCaja { get; set; }

        // ==========================================
        //            CONFIGURACIÓN DE CONEXIÓN
        // ==========================================
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // La caja de escritorio y las herramientas de EF leen la conexión del entorno (ver README)
                var conexion = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection");
                if (string.IsNullOrWhiteSpace(conexion))
                    throw new InvalidOperationException("Falta la conexión a la base de datos: define ConnectionStrings__DefaultConnection (ver README).");
                optionsBuilder.UseSqlServer(conexion);
            }
        }

        // ==========================================
        //          CONFIGURACIÓN DE REGLAS
        // ==========================================
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Mapeo explícito para evitar errores de pluralización en Somee
            modelBuilder.Entity<Tripulacion>().ToTable("Tripulacion");

            // REGLA DE ORO: Evitar duplicados de asiento en un mismo vuelo.
            modelBuilder.Entity<Venta>()
                .HasIndex(v => new { v.VueloId, v.NumeroAsiento })
                .IsUnique();

            base.OnModelCreating(modelBuilder);
        }
    }
}