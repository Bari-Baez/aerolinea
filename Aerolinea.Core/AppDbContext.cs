using Aerolinea.Core.Models;
using Microsoft.EntityFrameworkCore;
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
                // Conexión centralizada a la base de datos de Somee
                optionsBuilder.UseSqlServer("workstation id=AerolineaDB_INTEC.mssql.somee.com;packet size=4096;user id=Miguelg1223_SQLLogin_1;pwd=l2vyvmj4dl;data source=AerolineaDB_INTEC.mssql.somee.com;persist security info=False;initial catalog=AerolineaDB_INTEC;TrustServerCertificate=True");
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