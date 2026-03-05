using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Aerolinea.Core.Models
{
    public class Venta
    {
        [Key]
        public int Id { get; set; }

        public Guid CodigoReserva { get; set; }

        public int VueloId { get; set; }

        [ForeignKey("VueloId")]
        public virtual Vuelo? InfoVuelo { get; set; } // Propiedad única de navegación

        public string PasajeroNombre { get; set; }
        public string PasajeroDocumento { get; set; }
        public DateTime FechaVenta { get; set; }
        public decimal MontoTotal { get; set; }
        public decimal Impuestos { get; set; }
        public string Canal { get; set; }
        public string EstadoPago { get; set; }

        public string NumeroAsiento { get; set; }

        public bool Sincronizado { get; set; } = false;

        public Guid CodigoTicket { get; set; }
    }
}