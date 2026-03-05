using Microsoft.EntityFrameworkCore;
using System;

namespace Aerolinea.Caja
{
    public class LocalDbContext : DbContext
    {
        public DbSet<VentaLocal> VentasLocales { get; set; }
        public DbSet<VueloLocal> VuelosLocales { get; set; }
        public DbSet<AsientoOcupadoCache> AsientosOcupados { get; set; } // <--- NUEVA TABLA

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=caja_offline.db");
        }
    }

    public class VentaLocal
    {
        public int Id { get; set; }
        public string Pasajero { get; set; }
        public string PasajeroDocumento { get; set; }
        public decimal Monto { get; set; }
        public decimal Impuestos { get; set; }
        public int VueloId { get; set; }
        public DateTime Fecha { get; set; }
        public string NumeroAsiento { get; set; }
        public Guid CodigoUnico { get; set; }
        public bool Sincronizado { get; set; }
    }

    public class VueloLocal
    {
        public int Id { get; set; }
        public string CodigoVuelo { get; set; }
        public string Origen { get; set; }
        public string Destino { get; set; }
        public DateTime FechaSalida { get; set; }
        public decimal Precio { get; set; }
        public string Descripcion => $"{CodigoVuelo} | {Origen}-{Destino}";
    }

    // --- NUEVA CLASE: Para recordar qué asientos ya se vendieron en la nube ---
    public class AsientoOcupadoCache
    {
        public int Id { get; set; }
        public int VueloId { get; set; }
        public string NumeroAsiento { get; set; } // Ej: "1A"
    }
}