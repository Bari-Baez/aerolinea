using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aerolinea.Caja.Services
{
    /// <summary>
    /// Gestiona la sesión del cajero logueado en la aplicación de Caja
    /// </summary>
    internal class CajeroSession
    {
        public static int? CajeroId { get; private set; }
        public static string CajeroEmail { get; private set; }
        public static string CajeroNombre { get; private set; }
        public static bool IsAuthenticated => CajeroId.HasValue;

        /// <summary>
        /// Inicia la sesión del cajero después de autenticarse
        /// </summary>
        public static void Iniciar(int id, string email, string nombre)
        {
            CajeroId = id;
            CajeroEmail = email;
            CajeroNombre = nombre;
        }

        /// <summary>
        /// Cierra la sesión del cajero
        /// </summary>
        public static void Cerrar()
        {
            CajeroId = null;
            CajeroEmail = null;
            CajeroNombre = null;
        }

        /// <summary>
        /// Reinicia la sesión (equivalente a cerrar)
        /// </summary>
        public static void ReiniciarSesion()
        {
            Cerrar();
        }
    }
}
