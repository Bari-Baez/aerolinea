using Aerolinea.Core.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Logging;
using SistemaAerolinea.Web.Services;

namespace SistemaAerolinea.Web.Controllers
{
    [Authorize(Roles = "ADMIN")]
    public class AdminController : Controller
    {
        private readonly ApiService _api;
        private readonly ILogger<AdminController> _logger;

        public AdminController(ApiService api, ILogger<AdminController> logger)
        {
            _api = api;
            _logger = logger;
        }

        // ==========================================================
        //  1. DASHBOARD E INDEX
        // ==========================================================

        public async Task<IActionResult> Index()
        {
            _logger.LogInformation("Cargando Dashboard principal");
            
            try
            {
                var stats = await _api.GetDashboard();
                ViewBag.DineroTotal = stats?.IngresosTotales ?? 0;
                ViewBag.BoletosVendidos = stats?.Pasajeros ?? 0;

                var vuelos = await _api.GetVuelos();
                
                _logger.LogInformation($"Dashboard cargado: {vuelos.Count} vuelos, Ingresos: {stats?.IngresosTotales:C}");
                
                return View(vuelos);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error al cargar Dashboard: {ex.Message}");
                TempData["Error"] = "Error al cargar el dashboard. Intenta nuevamente.";
                return View(new List<Vuelo>());
            }
        }

        public async Task<IActionResult> Ventas()
        {
            _logger.LogInformation("Cargando listado de ventas");
            
            try
            {
                var listaVentas = await _api.GetVentas();
                _logger.LogInformation($"Se cargaron {listaVentas.Count} ventas");
                return View(listaVentas);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error al cargar ventas: {ex.Message}");
                TempData["Error"] = "Error al cargar las ventas.";
                return View(new List<Venta>());
            }
        }

        // ==========================================================
        //  2. GESTIÓN DE VUELOS
        // ==========================================================

        [HttpGet]
        public IActionResult CrearVuelo()
        {
            _logger.LogInformation("Redirigiendo a VuelosController.CrearVuelo");
            return RedirectToAction("CrearVuelo", "Vuelos");
        }

        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            _logger.LogInformation($"Cargando vuelo {id} para editar");
            
            try
            {
                var vuelo = await _api.GetVueloById(id);
                
                if (vuelo == null)
                {
                    _logger.LogWarning($"Vuelo {id} no encontrado");
                    TempData["Error"] = "Vuelo no encontrado.";
                    return RedirectToAction(nameof(Index));
                }

                ViewBag.ListaLugares = new SelectList(ObtenerDestinos());
                await CargarListasTripulacion(vuelo.PilotoId, vuelo.Tripulante1Id, vuelo.Tripulante2Id);
                await CargarListaAviones(vuelo.AvionId);

                _logger.LogInformation($"Vuelo {id} cargado exitosamente para edición");
                return View(vuelo);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error al cargar vuelo {id}: {ex.Message}");
                TempData["Error"] = "Error al cargar el vuelo.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(Vuelo vuelo)
        {
            _logger.LogInformation($"Intentando actualizar vuelo {vuelo.Id}");
            
            if (!ModelState.IsValid)
            {
                _logger.LogWarning($"ModelState inválido al actualizar vuelo {vuelo.Id}");
                ViewBag.ListaLugares = new SelectList(ObtenerDestinos());
                await CargarListasTripulacion(vuelo.PilotoId, vuelo.Tripulante1Id, vuelo.Tripulante2Id);
                await CargarListaAviones(vuelo.AvionId);
                return View(vuelo);
            }

            try
            {
                bool exito = await _api.ActualizarVuelo(vuelo);
                
                if (exito)
                {
                    _logger.LogInformation($"✅ Vuelo {vuelo.Id} actualizado exitosamente");
                    TempData["Success"] = "Vuelo actualizado exitosamente.";
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    _logger.LogWarning($"❌ API rechazó actualización de vuelo {vuelo.Id}");
                    ModelState.AddModelError("", "No se pudieron guardar los cambios en la API.");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Excepción al actualizar vuelo {vuelo.Id}: {ex.Message}");
                ModelState.AddModelError("", $"Error: {ex.Message}");
            }

            ViewBag.ListaLugares = new SelectList(ObtenerDestinos());
            await CargarListasTripulacion(vuelo.PilotoId, vuelo.Tripulante1Id, vuelo.Tripulante2Id);
            await CargarListaAviones(vuelo.AvionId);
            return View(vuelo);
        }

        // ==========================================================
        //  3. GESTIÓN DE FLOTA (AEROLÍNEAS Y AVIONES)
        // ==========================================================

        public async Task<IActionResult> GestionarFlota()
        {
            _logger.LogInformation("Cargando gestión de flota");
            
            try
            {
                var aviones = await _api.GetAviones();
                var aerolineas = await _api.GetAerolineas();

                _logger.LogInformation($"Flota cargada: {aviones?.Count ?? 0} aviones, {aerolineas?.Count ?? 0} aerolíneas");

                ViewBag.Aerolineas = new SelectList(aerolineas, "Id", "Nombre");
                return View(aviones ?? new List<Avion>());
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Error al cargar flota: {ex.Message}\n{ex.StackTrace}");
                TempData["Error"] = "Error al cargar la flota. Intenta nuevamente.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GuardarAerolinea([FromForm] string nombreAerolinea)
        {
            _logger.LogInformation($"Intentando guardar aerolínea: {nombreAerolinea}");
            
            if (string.IsNullOrWhiteSpace(nombreAerolinea))
            {
                _logger.LogWarning("Intento de guardar aerolínea sin nombre");
                TempData["Error"] = "❌ El nombre de la aerolínea es requerido.";
                return RedirectToAction(nameof(GestionarFlota));
            }

            try
            {
                var aerolinea = new AerolineaEntity
                {
                    Nombre = nombreAerolinea.Trim(),
                    CodigoIATA = nombreAerolinea.Substring(0, Math.Min(2, nombreAerolinea.Length)).ToUpper()
                };

                var exito = await _api.CrearAerolinea(aerolinea);

                if (exito)
                {
                    _logger.LogInformation($"✅ Aerolínea '{aerolinea.Nombre}' registrada exitosamente");
                    TempData["Success"] = $"✅ Aerolínea '{aerolinea.Nombre}' registrada exitosamente.";
                }
                else
                {
                    _logger.LogWarning($"❌ API rechazó aerolínea '{aerolinea.Nombre}'");
                    TempData["Error"] = "❌ Error al registrar la aerolínea. Intenta de nuevo.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Excepción al guardar aerolínea: {ex.Message}");
                TempData["Error"] = $"❌ Error: {ex.Message}";
            }

            return RedirectToAction(nameof(GestionarFlota));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GuardarAvion([FromForm] Avion avion)
        {
            _logger.LogInformation($"Intentando guardar avión: {avion?.Modelo ?? "NULL"}");
            
            if (avion == null)
            {
                _logger.LogWarning("GuardarAvion: objeto avion es null");
                TempData["Error"] = "❌ Datos inválidos.";
                return RedirectToAction(nameof(GestionarFlota));
            }

            if (avion.AerolineaId <= 0)
            {
                _logger.LogWarning($"GuardarAvion: AerolineaId inválido ({avion.AerolineaId})");
                TempData["Error"] = "❌ Debes seleccionar una aerolínea válida.";
                return RedirectToAction(nameof(GestionarFlota));
            }

            if (string.IsNullOrWhiteSpace(avion.Modelo))
            {
                _logger.LogWarning("GuardarAvion: Modelo vacío");
                TempData["Error"] = "❌ El modelo del avión es requerido.";
                return RedirectToAction(nameof(GestionarFlota));
            }

            if (string.IsNullOrWhiteSpace(avion.Matricula))
            {
                _logger.LogWarning("GuardarAvion: Matrícula vacía");
                TempData["Error"] = "❌ La matrícula del avión es requerida.";
                return RedirectToAction(nameof(GestionarFlota));
            }

            if (avion.CapacidadPasajeros <= 0 || avion.CapacidadPasajeros > 850)
            {
                _logger.LogWarning($"GuardarAvion: Capacidad inválida ({avion.CapacidadPasajeros})");
                TempData["Error"] = "❌ La capacidad debe estar entre 1 y 850 pasajeros.";
                return RedirectToAction(nameof(GestionarFlota));
            }

            try
            {
                _logger.LogInformation($"Enviando avión a API: Modelo={avion.Modelo}, Matrícula={avion.Matricula}, AerolineaId={avion.AerolineaId}, Capacidad={avion.CapacidadPasajeros}");

                var exito = await _api.CrearAvion(avion);

                if (exito)
                {
                    _logger.LogInformation($"✅ Avión {avion.Modelo} ({avion.Matricula}) registrado exitosamente");
                    TempData["Success"] = $"✅ Avión {avion.Modelo} ({avion.Matricula}) registrado exitosamente.";
                }
                else
                {
                    _logger.LogWarning($"❌ API rechazó avión {avion.Modelo}");
                    TempData["Error"] = "❌ Error al registrar el avión en la API. Verifica los datos.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Excepción al guardar avión: {ex.Message}\n{ex.StackTrace}");
                TempData["Error"] = $"❌ Error: {ex.Message}";
            }

            return RedirectToAction(nameof(GestionarFlota));
        }

        // ==========================================================
        //  MÉTODOS PRIVADOS AUXILIARES
        // ==========================================================

        /// <summary>
        /// Obtiene la lista de destinos disponibles
        /// </summary>
        private List<string> ObtenerDestinos()
        {
            return new List<string>
            {
                "SDQ - Santo Domingo",
                "PUJ - Punta Cana",
                "STI - Santiago",
                "MIA - Miami",
                "JFK - New York",
                "MAD - Madrid",
                "BOG - Bogotá",
                "MEX - México DF",
                "PTY - Panamá",
                "CUN - Cancún",
                "LIM - Lima",
                "GUA - Guatemala"
            };
        }

        /// <summary>
        /// Carga las listas de tripulación (pilotos y tripulantes) para los dropdowns
        /// </summary>
        private async Task CargarListasTripulacion(int? pilotoId = null, int? trip1Id = null, int? trip2Id = null)
        {
            try
            {
                _logger.LogInformation("Cargando listas de tripulación");
                
                var todos = await _api.GetTripulacion() ?? new List<Tripulacion>();
                
                var pilotos = todos
                    .Where(t => t.Cargo == "Piloto" && t.Estado)
                    .Select(t => new { t.Id, Nombre = $"{t.Nombre} ({t.CodigoEmpleado})" })
                    .ToList();
                
                var tripulantes = todos
                    .Where(t => t.Cargo != "Piloto" && t.Estado)
                    .Select(t => new { t.Id, Nombre = $"{t.Nombre} ({t.Cargo})" })
                    .ToList();

                ViewBag.Pilotos = new SelectList(pilotos, "Id", "Nombre", pilotoId);
                ViewBag.Tripulantes = new SelectList(tripulantes, "Id", "Nombre", trip1Id);
                ViewBag.Tripulantes2 = new SelectList(tripulantes, "Id", "Nombre", trip2Id);
                
                _logger.LogInformation($"Listas cargadas: {pilotos.Count} pilotos, {tripulantes.Count} tripulantes");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error al cargar tripulación: {ex.Message}");
                ViewBag.Pilotos = new SelectList(new List<object>());
                ViewBag.Tripulantes = new SelectList(new List<object>());
                ViewBag.Tripulantes2 = new SelectList(new List<object>());
            }
        }

        /// <summary>
        /// Carga la lista de aviones disponibles para el dropdown
        /// </summary>
        private async Task CargarListaAviones(int? avionSeleccionadoId = null)
        {
            try
            {
                _logger.LogInformation("Cargando lista de aviones");
                
                var avionesApi = await _api.GetAviones() ?? new List<Avion>();
                
                var lista = avionesApi.Select(a => new
                {
                    a.Id,
                    Desc = $"{(a.Aerolinea?.Nombre ?? "N/A")} - {a.Modelo} ({a.Matricula}) | Cap: {a.CapacidadPasajeros}"
                }).ToList();
                
                ViewBag.Aviones = new SelectList(lista, "Id", "Desc", avionSeleccionadoId);
                
                _logger.LogInformation($"Lista de aviones cargada: {lista.Count} aviones disponibles");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error al cargar aviones: {ex.Message}");
                ViewBag.Aviones = new SelectList(new List<object>());
            }
        }
    }
}