using System.ComponentModel.DataAnnotations;

namespace Aerolinea.Core.Models
{
    public class Ruta
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Origen { get; set; }      // Ej: SDQ - Santo Domingo

        [Required]
        public string Destino { get; set; }     // Ej: JFK - New York

        public decimal PrecioBase { get; set; }

        public int DuracionMinutos { get; set; }
    }
}