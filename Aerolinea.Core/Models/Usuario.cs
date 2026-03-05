using System.ComponentModel.DataAnnotations;

namespace Aerolinea.Core.Models
{
    public class Usuario
    {
        [Key]
        public int Id { get; set; }
        public string Email { get; set; }
        public string Password { get; set; } // En la vida real se encripta, por ahora lo haremos simple
        public string NombreCompleto { get; set; }
        public string Rol { get; set; } // "ADMIN" (crea vuelos) o "CLIENTE" (compra)
        public bool Activo { get; set; } = true;
    }
}