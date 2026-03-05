using Aerolinea.Core;
using Aerolinea.Core.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Aerolinea.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AvionesController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ILogger<AvionesController> _logger;

        public AvionesController(AppDbContext context, ILogger<AvionesController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/Aviones
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Avion>>> GetAviones()
        {
            try
            {
                var aviones = await _context.Aviones
                    .Include(a => a.Aerolinea)
                    .ToListAsync();

                _logger.LogInformation($"GetAviones devolvió {aviones.Count} aviones");
                return Ok(aviones);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error en GetAviones: {ex.Message}");
                return StatusCode(500, new { mensaje = "Error al obtener aviones" });
            }
        }

        // GET: api/Aviones/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Avion>> GetAvion(int id)
        {
            var avion = await _context.Aviones
                .Include(a => a.Aerolinea)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (avion == null) return NotFound();
            return Ok(avion);
        }

        // POST: api/Aviones
        [HttpPost]
        public async Task<ActionResult> CrearAvion([FromBody] Avion avion)
        {
            _logger.LogInformation($"CrearAvion llamado: Modelo={avion?.Modelo}, AerolineaId={avion?.AerolineaId}");

            // Validaciones
            if (avion == null)
            {
                _logger.LogWarning("CrearAvion: avion es null");
                return BadRequest(new { mensaje = "Datos de avión inválidos." });
            }

            if (string.IsNullOrWhiteSpace(avion.Modelo))
            {
                _logger.LogWarning("CrearAvion: Modelo vacío");
                return BadRequest(new { mensaje = "El modelo del avión es requerido." });
            }

            if (string.IsNullOrWhiteSpace(avion.Matricula))
            {
                _logger.LogWarning("CrearAvion: Matrícula vacía");
                return BadRequest(new { mensaje = "La matrícula del avión es requerida." });
            }

            if (avion.AerolineaId <= 0)
            {
                _logger.LogWarning($"CrearAvion: AerolineaId inválido ({avion.AerolineaId})");
                return BadRequest(new { mensaje = "Debe seleccionar una aerolínea válida." });
            }

            if (avion.CapacidadPasajeros <= 0)
            {
                _logger.LogWarning($"CrearAvion: Capacidad inválida ({avion.CapacidadPasajeros})");
                return BadRequest(new { mensaje = "La capacidad debe ser mayor a 0." });
            }

            // Verificar que la aerolínea existe
            var aerolineaExiste = await _context.Aerolineas.AnyAsync(a => a.Id == avion.AerolineaId);
            if (!aerolineaExiste)
            {
                _logger.LogWarning($"CrearAvion: Aerolínea {avion.AerolineaId} no existe");
                return BadRequest(new { mensaje = "La aerolínea seleccionada no existe." });
            }

            try
            {
                // Limpiar la navegación para evitar problemas
                avion.Aerolinea = null;

                _context.Aviones.Add(avion);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"✅ Avión creado exitosamente: Id={avion.Id}, Modelo={avion.Modelo}");

                // ✅ CORRECCIÓN CRÍTICA: Devolver 200 OK en lugar de 201 Created
                // para que el frontend lo interprete correctamente
                return Ok(new
                {
                    success = true,
                    id = avion.Id,
                    modelo = avion.Modelo,
                    matricula = avion.Matricula,
                    capacidadPasajeros = avion.CapacidadPasajeros,
                    aerolineaId = avion.AerolineaId,
                    mensaje = "Avión registrado exitosamente"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Error al crear avión: {ex.Message}\n{ex.StackTrace}");
                return StatusCode(500, new { success = false, mensaje = "Error al crear avión: " + ex.Message });
            }
        }

        // PUT: api/Aviones/5
        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarAvion(int id, [FromBody] Avion avion)
        {
            if (id != avion.Id) return BadRequest();

            _context.Entry(avion).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AvionExists(id)) return NotFound();
                throw;
            }
        }

        // DELETE: api/Aviones/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAvion(int id)
        {
            var avion = await _context.Aviones.FindAsync(id);
            if (avion == null) return NotFound();

            _context.Aviones.Remove(avion);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool AvionExists(int id)
        {
            return _context.Aviones.Any(e => e.Id == id);
        }
    }
}