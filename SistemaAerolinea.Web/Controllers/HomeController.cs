using Aerolinea.Core.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SistemaAerolinea.Web.Services;

namespace SistemaAerolinea.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApiService _api;

        public HomeController(ApiService api)
        {
            _api = api;
        }

        // ==========================================
        // 1. BÚSQUEDA DE VUELOS 
        // ==========================================
        public async Task<IActionResult> Index(string origen, string destino, DateTime? fecha)
        {
            var vuelosApi = await _api.GetVuelos();
            var query = vuelosApi.AsQueryable();

            if (!string.IsNullOrEmpty(origen)) query = query.Where(v => v.Origen == origen);
            if (!string.IsNullOrEmpty(destino)) query = query.Where(v => v.Destino == destino);
            if (fecha.HasValue) query = query.Where(v => v.FechaSalida.Date == fecha.Value.Date);

            // Tip de experto: Estos datos deberían venir de una tabla 'Aeropuertos'
            var listaLugares = new List<string> {
                "SDQ - Santo Domingo", "PUJ - Punta Cana", "STI - Santiago",
                "MIA - Miami", "JFK - New York", "MAD - Madrid", "PTY - Panamá"
            };

            ViewBag.ListaOrigenes = new SelectList(listaLugares, origen);
            ViewBag.ListaDestinos = new SelectList(listaLugares, destino);

            return View(query.OrderBy(v => v.FechaSalida).ToList());
        }

        // ==========================================
        // 2. SELECCIÓN DE ASIENTOS
        // ==========================================
        [Authorize]
        public async Task<IActionResult> SeleccionarAsiento(int id)
        {
            var vuelo = await _api.GetVueloById(id);
            if (vuelo == null) return NotFound();

            // ✅ CORRECCIÓN: Cálculo manual de disponibilidad
            // (La propiedad AsientosDisponibles ya no existe en el Vuelo)
            int capacidadTotal = vuelo.Avion?.CapacidadPasajeros ?? 150; // 150 por defecto si falla
            int ocupados = vuelo.Ventas?.Count ?? 0;
            int disponibles = capacidadTotal - ocupados;

            if (disponibles <= 0)
            {
                TempData["Error"] = "No quedan asientos disponibles en este vuelo.";
                return RedirectToAction("Index");
            }

            // Cargamos ocupados para bloquearlos en la vista
            ViewBag.AsientosOcupados = vuelo.Ventas?.Select(v => v.NumeroAsiento).ToList() ?? new List<string>();

            // Enviamos la capacidad a la vista para dibujar el mapa de asientos correcto
            ViewBag.CapacidadAvion = capacidadTotal;

            return View(vuelo);
        }

        // ==========================================
        // 3. CONFIRMACIÓN PRE-PAGO 
        // ==========================================
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> ConfirmarCompra(int id, string asiento)
        {
            if (string.IsNullOrEmpty(asiento)) return RedirectToAction("SeleccionarAsiento", new { id = id });

            var vuelo = await _api.GetVueloById(id);
            if (vuelo == null) return NotFound();

            ViewBag.AsientoSeleccionado = asiento;
            return View(vuelo);
        }

        // ==========================================
        // 4. PROCESAR COMPRA 
        // ==========================================
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProcesarCompra(int VueloId, string NumeroAsiento, string PasajeroNombre, string? PasajeroDocumento)
        {
            // 1. Re-validación de seguridad
            var vueloReal = await _api.GetVueloById(VueloId);
            if (vueloReal == null) return BadRequest("Vuelo inválido.");

            // Calculamos el total real con ITBIS en el servidor
            decimal impuestos = vueloReal.Precio * 0.18m;
            decimal totalReal = vueloReal.Precio + impuestos;

            var solicitud = new Venta
            {
                VueloId = VueloId,
                NumeroAsiento = NumeroAsiento,
                PasajeroNombre = PasajeroNombre,
                PasajeroDocumento = PasajeroDocumento ?? "PENDIENTE", // ✅ Valor por defecto si no viene
                FechaVenta = DateTime.Now,
                MontoTotal = totalReal,
                Impuestos = impuestos,
                Canal = "WEB",
                EstadoPago = "PAGADO",
                CodigoReserva = Guid.NewGuid(),
                CodigoTicket = Guid.NewGuid() // ✅ Generar código de ticket
            };

            try
            {
                // Enviamos al CORE y el CORE se encarga de validar disponibilidad real
                var ventaCreada = await _api.PostVenta(solicitud);
                return RedirectToAction("MiTicket", new { id = ventaCreada.CodigoReserva });
            }
            catch (Exception ex)
            {
                // Si la API devuelve error (ej: asiento ocupado), lo mostramos
                TempData["Error"] = "No se pudo procesar la compra: " + ex.Message;
                return RedirectToAction("ConfirmarCompra", new { id = VueloId, asiento = NumeroAsiento });
            }
        }

        // ==========================================
        // 5. MOSTRAR BOLETO FINAL
        // ==========================================
        [Authorize]
        public async Task<IActionResult> MiTicket(Guid id)
        {
            // Usamos el Guid (CodigoReserva) para buscar el ticket unificado
            var venta = await _api.GetTicket(id);
            if (venta == null) return NotFound("Boleto no encontrado.");

            return View(venta);
        }

        // ==========================================
        // 6. MIS VIAJES - Historial de compras del usuario
        // ==========================================
        [Authorize]
        public async Task<IActionResult> MisVuelos()
        {
            // Obtener el email del usuario logueado
            var userEmail = User.Identity?.Name;
            
            if (string.IsNullOrEmpty(userEmail))
            {
                return RedirectToAction("Login", "Account");
            }

            // Obtener todas las ventas del usuario
            var ventas = await _api.GetVentas();
            
            // Filtrar solo las ventas de este usuario (por email o nombre)
            var misVentas = ventas.Where(v => 
                v.PasajeroNombre.Contains(userEmail, StringComparison.OrdinalIgnoreCase) ||
                v.PasajeroDocumento == userEmail
            ).OrderByDescending(v => v.FechaVenta).ToList();

            return View(misVentas);
        }
    }
}