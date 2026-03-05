using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Aerolinea.Core.Models
{
    public class Vuelo
    {
        [Key]
        public int Id { get; set; }
        public string CodigoVuelo { get; set; } = string.Empty;
        public string Origen { get; set; } = string.Empty;
        public string Destino { get; set; } = string.Empty;
        public DateTime FechaSalida { get; set; }
        public DateTime FechaLlegada { get; set; }
        public decimal Precio { get; set; }

        public string Estado { get; set; } = "PROGRAMADO";

        // Relación con Ventas
        public List<Venta> Ventas { get; set; } = new List<Venta>();

        // Tripulación
        public int? PilotoId { get; set; }
        [ForeignKey("PilotoId")]
        public Tripulacion? Piloto { get; set; }

        public int? Tripulante1Id { get; set; }
        [ForeignKey("Tripulante1Id")]
        public Tripulacion? Tripulante1 { get; set; }

        public int? Tripulante2Id { get; set; }
        [ForeignKey("Tripulante2Id")]
        public Tripulacion? Tripulante2 { get; set; }

        // Avión (VITAL: De aquí sacaremos la capacidad)
        public int? AvionId { get; set; }
        [ForeignKey("AvionId")]
        public Avion? Avion { get; set; }

        // Propiedad de lectura para facilitar cálculos (No se guarda en BD)
        [NotMapped]
        public int CapacidadMaxima => Avion?.CapacidadPasajeros ?? 0;
    }
}