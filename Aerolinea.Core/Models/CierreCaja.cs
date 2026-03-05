using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aerolinea.Core.Models
{
    public class CierreCaja
    {
        [Key]
        public int Id { get; set; }

        public DateTime FechaCierre { get; set; }

        public int UsuarioCajeroId { get; set; } // El ID del usuario que cerró caja

        public decimal TotalVendidoSistema { get; set; } // Lo que la computadora dice
        public decimal TotalDineroFisico { get; set; }   // Lo que el cajero contó en billetes
        public decimal Diferencia { get; set; }          // Si sobra o falta dinero

        public string? Comentarios { get; set; }
    }

}
