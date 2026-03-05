using System.ComponentModel.DataAnnotations;

namespace Aerolinea.Core.Models
{
    public class AerolineaEntity
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre de la aerolínea es requerido")]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder 100 caracteres")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El código IATA es requerido")]
        [StringLength(3, MinimumLength = 2, ErrorMessage = "El código IATA debe tener entre 2 y 3 caracteres")]
        public string CodigoIATA { get; set; } = string.Empty;

        // ✅ NAVEGACIÓN: Lista de aviones que pertenecen a esta aerolínea
        // NO debe ser [Required] porque se carga dinámicamente con Include()
        public List<Avion>? Aviones { get; set; }
    }
}