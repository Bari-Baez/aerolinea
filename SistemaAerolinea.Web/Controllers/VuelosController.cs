using Aerolinea.Core.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SistemaAerolinea.Web.Services;

namespace SistemaAerolinea.Web.Controllers
{
    [Authorize(Roles = "ADMIN")]
    [Route("Vuelo")]
    public class VuelosController : Controller
    {
        private readonly ApiService _api;
        private readonly ILogger<VuelosController> _logger;

        public VuelosController(ApiService api, ILogger<VuelosController> logger)
        {
            _api = api;
            _logger = logger;
        }

        // URL: /Vuelo
        [HttpGet("")]
        public async Task<IActionResult> Index()
        {
            var vuelos = await _api.GetVuelos();
            return View(vuelos);
        }

        // URL: /Vuelo/Manifiesto/{id}
        [HttpGet("Manifiesto/{id}")]
        public async Task<IActionResult> Manifiesto(int id)
        {
            var vuelo = await _api.GetVueloById(id);
            if (vuelo == null) return NotFound();

            ViewBag.CapacidadTotal = vuelo.Avion?.CapacidadPasajeros ?? 0;
            ViewBag.Ocupados = vuelo.Ventas?.Count ?? 0;

            return View(vuelo);
        }

        // URL: /Vuelo/CrearVuelo
        [HttpGet("CrearVuelo")]
        public async Task<IActionResult> CrearVuelo()
        {
            await CargarDatosParaFormulario();
            return View();
        }

        [HttpPost("CrearVuelo")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CrearVuelo(Vuelo vuelo)
        {
            if (ModelState.IsValid)
            {
                if (await _api.CrearVuelo(vuelo))
                {
                    TempData["Mensaje"] = "✅ Vuelo programado con éxito.";
                    return RedirectToAction("Index", "Admin");
                }
                ModelState.AddModelError("", "Error al conectar con la API central.");
            }

            await CargarDatosParaFormulario(vuelo);
            return View(vuelo);
        }

        [HttpGet("Editar/{id}")]
        public async Task<IActionResult> Editar(int id)
        {
            var vuelo = await _api.GetVueloById(id);
            if (vuelo == null) return NotFound();

            await CargarDatosParaFormulario(vuelo);
            return View(vuelo);
        }

        [HttpPost("Editar/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(Vuelo vuelo)
        {
            if (ModelState.IsValid)
            {
                if (await _api.ActualizarVuelo(vuelo))
                {
                    TempData["Success"] = "✅ Vuelo actualizado exitosamente.";
                    return RedirectToAction("Index", "Admin");
                }
                ModelState.AddModelError("", "No se pudieron guardar los cambios.");
            }

            await CargarDatosParaFormulario(vuelo);
            return View(vuelo);
        }

        // ==========================================
        //  MÉTODOS PRIVADOS
        // ==========================================

        private async Task CargarDatosParaFormulario(Vuelo? vuelo = null)
        {
            // 1. Destinos
            var destinos = new List<string>
            {
                "SDQ - Santo Domingo", "PUJ - Punta Cana", "STI - Santiago",
                "MIA - Miami", "JFK - New York", "MAD - Madrid",
                "BOG - Bogotá", "MEX - México DF", "PTY - Panamá"
            };
            ViewBag.ListaLugares = new SelectList(destinos, vuelo?.Origen);

            // 2. Tripulación
            var personal = await _api.GetTripulacion() ?? new List<Tripulacion>();

            var pilotos = personal.Where(t => t.Cargo == "Piloto" && t.Estado)
                .Select(t => new { t.Id, Nombre = $"{t.Nombre} ({t.CodigoEmpleado})" });
            var tripulantes = personal.Where(t => t.Cargo != "Piloto" && t.Estado)
                .Select(t => new { t.Id, Nombre = $"{t.Nombre} ({t.Cargo})" });

            ViewBag.Pilotos = new SelectList(pilotos, "Id", "Nombre", vuelo?.PilotoId);
            ViewBag.Tripulantes = new SelectList(tripulantes, "Id", "Nombre", vuelo?.Tripulante1Id);
            ViewBag.Tripulantes2 = new SelectList(tripulantes, "Id", "Nombre", vuelo?.Tripulante2Id);

            // 3. Aviones
            var aviones = await _api.GetAviones();

            _logger.LogInformation($"CargarDatosParaFormulario: Se obtuvieron {aviones?.Count ?? 0} aviones");

            if (aviones == null || !aviones.Any())
            {
                _logger.LogWarning("⚠️ No hay aviones disponibles para asignar");
                ViewBag.Aviones = new SelectList(new List<object>());
                return;
            }

            // ✅ CORRECCIÓN CRÍTICA: Formato seguro con null-safe navigation
            var listaAviones = aviones.Select(a => new
            {
                a.Id,
                Descripcion = $"{(a.Aerolinea?.Nombre ?? "Sin Aerolínea")} - {a.Modelo ?? "N/A"} ({a.Matricula ?? "N/A"}) | Cap: {a.CapacidadPasajeros}"
            }).ToList();

            _logger.LogInformation($"✅ Lista de aviones formateada: {listaAviones.Count} items");

            foreach (var item in listaAviones)
            {
                _logger.LogInformation($"   - Avión ID {item.Id}: {item.Descripcion}");
            }

            ViewBag.Aviones = new SelectList(listaAviones, "Id", "Descripcion", vuelo?.AvionId);
        }
    }
}