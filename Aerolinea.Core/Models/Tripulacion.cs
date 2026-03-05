using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aerolinea.Core.Models
{
    public class Tripulacion
    {
        [Key]
        public int Id { get; set; }
        public string CodigoEmpleado { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El cargo es obligatorio")]
        public string Cargo { get; set; } // "Piloto", "Copiloto", "Tripulante", "Sobrecargo"

        public string? IdEmpleado { get; set; }

        public bool Estado { get; set; }
    }
}
