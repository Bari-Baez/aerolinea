using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aerolinea.Core.Models
{
    public class AsignacionTripulacion
    {
        [Key]
        public int Id { get; set; }

        // Conexión con el Vuelo
        public int VueloId { get; set; }
        [ForeignKey("VueloId")]
        public Vuelo Vuelo { get; set; }

        // Conexión con el Tripulante
        public int TripulacionId { get; set; }
        [ForeignKey("TripulacionId")]
        public Tripulacion Tripulante { get; set; }
    }

}
