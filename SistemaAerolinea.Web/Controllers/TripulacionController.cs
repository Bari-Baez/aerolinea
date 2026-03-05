using Aerolinea.Core.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaAerolinea.Web.Services;
using Microsoft.Extensions.Logging;

namespace SistemaAerolinea.Web.Controllers
{
    [Authorize(Roles = "ADMIN")]
    [Route("Tripulacion")]
    public class TripulacionController : Controller
    {
        private readonly ApiService _api;
        private readonly ILogger<TripulacionController> _logger;

        public TripulacionController(ApiService api, ILogger<TripulacionController> logger)
        {
            _api = api;
            _logger = logger;
        }

        // GET: /Tripulacion
        [HttpGet("")]
        public async Task<IActionResult> Index()
        {
            var lista = await _api.GetTripulacion();
            return View(lista);
        }

        // GET: /Tripulacion/Crear
        [HttpGet("Crear")]
        public IActionResult Crear()
        {
            _logger.LogInformation("Mostrando formulario de creación de tripulante");
            return View();
        }

        // POST: /Tripulacion/Crear
        [HttpPost("Crear")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(Tripulacion tripulacion)
        {
            _logger.LogInformation($"Intentando crear tripulante: {tripulacion?.Nombre ?? "NULL"}");
            
            // ✅ SOLUCIÓN: Remover validación de CodigoEmpleado
            ModelState.Remove("CodigoEmpleado");
            
            // Log del estado del modelo
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("ModelState inválido:");
                foreach (var key in ModelState.Keys)
                {
                    var errors = ModelState[key].Errors;
                    foreach (var error in errors)
                    {
                        _logger.LogWarning($"  - {key}: {error.ErrorMessage}");
                    }
                }
                
                TempData["Error"] = "Por favor, corrija los errores en el formulario.";
                return View(tripulacion);
            }

            try
            {
                // Preparar datos
                tripulacion.Estado = true;
                tripulacion.CodigoEmpleado = string.Empty; // La API lo generará
                
                _logger.LogInformation($"Llamando a API para crear: Nombre={tripulacion.Nombre}, Cargo={tripulacion.Cargo}");

                bool exito = await _api.CrearTripulacion(tripulacion);

                if (exito)
                {
                    _logger.LogInformation($"✅ Tripulante {tripulacion.Nombre} creado exitosamente");
                    TempData["Success"] = $"¡Registro exitoso! {tripulacion.Nombre} ha sido guardado correctamente.";
                    return RedirectToAction("Index");
                }
                else
                {
                    _logger.LogError($"❌ La API retornó false al crear tripulante {tripulacion.Nombre}");
                    TempData["Error"] = "Error: La API rechazó el registro. Verifica los logs del servidor.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Excepción al crear tripulante: {ex.Message}\n{ex.StackTrace}");
                TempData["Error"] = $"Error inesperado: {ex.Message}";
            }

            return View(tripulacion);
        }

        // GET: /Tripulacion/Editar/5
        [HttpGet("Editar/{id}")]
        public async Task<IActionResult> Editar(int id)
        {
            var tripulante = await _api.GetTripulacionById(id);
            
            if (tripulante == null)
            {
                TempData["Error"] = "Tripulante no encontrado.";
                return RedirectToAction("Index");
            }

            // ✅ Retornar vista "Edit" (en inglés)
            return View("Edit", tripulante);
        }

        // POST: /Tripulacion/Editar/5
        [HttpPost("Editar/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, Tripulacion tripulacion)
        {
            if (id != tripulacion.Id)
            {
                return BadRequest();
            }

            if (ModelState.IsValid)
            {
                bool exito = await _api.ActualizarTripulacion(tripulacion);

                if (exito)
                {
                    TempData["Success"] = $"Tripulante {tripulacion.Nombre} actualizado correctamente.";
                    return RedirectToAction("Index");
                }

                ModelState.AddModelError("", "Error al actualizar el tripulante.");
            }

            // ✅ Retornar vista "Edit" en caso de error
            return View("Edit", tripulacion);
        }

        // GET: /Tripulacion/Detalles/5
        [HttpGet("Detalles/{id}")]
        public async Task<IActionResult> Detalles(int id)
        {
            var tripulante = await _api.GetTripulacionById(id);
            
            if (tripulante == null)
            {
                TempData["Error"] = "Tripulante no encontrado.";
                return RedirectToAction("Index");
            }

            // ✅ Retornar vista "Details" (en inglés)
            return View("Details", tripulante);
        }

        // POST: /Tripulacion/CambiarEstado/5
        [HttpPost("CambiarEstado/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarEstado(int id)
        {
            bool exito = await _api.CambiarEstadoTripulacion(id);

            if (exito)
            {
                TempData["Success"] = "Estado actualizado correctamente.";
            }
            else
            {
                TempData["Error"] = "Error al cambiar el estado.";
            }

            return RedirectToAction("Index");
        }

        // GET: /Tripulacion/Eliminar/5
        [HttpGet("Eliminar/{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var tripulante = await _api.GetTripulacionById(id);
            
            if (tripulante == null)
            {
                TempData["Error"] = "Tripulante no encontrado.";
                return RedirectToAction("Index");
            }

            // ✅ Retornar vista "Delete" (en inglés)
            return View("Delete", tripulante);
        }

        // POST: /Tripulacion/Eliminar/5
        [HttpPost("Eliminar/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarConfirmado(int id)
        {
            var (exito, mensaje) = await _api.EliminarTripulacion(id);

            if (exito)
            {
                TempData["Success"] = mensaje;
            }
            else
            {
                TempData["Error"] = mensaje;
            }

            return RedirectToAction("Index");
        }
    }
}