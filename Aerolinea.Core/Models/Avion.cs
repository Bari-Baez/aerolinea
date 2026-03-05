using System.ComponentModel.DataAnnotations;

namespace Aerolinea.Core.Models
{
    public class Avion
    {
        public int Id { get; set; }

        [Required]
        public string Modelo { get; set; } // Ej: Boeing 737, Airbus A320

        [Required]
        public string Matricula { get; set; } // Ej: HI-1024

        public int CapacidadPasajeros { get; set; } // Ej: 150

        // ✅ CORRECCIÓN: AerolineaId es Required, NO Aerolinea
        [Required]
        public int AerolineaId { get; set; }
       
        public AerolineaEntity? Aerolinea { get; set; }

        public string NombreCompleto => $"{Aerolinea?.Nombre} - {Modelo} ({Matricula})";
    }
}