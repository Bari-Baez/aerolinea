using Aerolinea.Core;
using Aerolinea.Core.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Aerolinea.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TripulacionController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TripulacionController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Tripulacion
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Tripulacion>>> GetTripulacion()
        {
            return await _context.Tripulacion
                .Where(t => t.Estado) // Solo activos por defecto
                .OrderBy(t => t.Nombre)
                .ToListAsync();
        }

        // GET: api/Tripulacion/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Tripulacion>> GetById(int id)
        {
            var tripulante = await _context.Tripulacion.FindAsync(id);

            if (tripulante == null)
            {
                return NotFound($"No se encontró tripulante con ID {id}");
            }

            return Ok(tripulante);
        }

        // POST: api/Tripulacion
        [HttpPost]
        public async Task<ActionResult<Tripulacion>> Crear([FromBody] Tripulacion empleado)
        {
            if (empleado == null)
            {
                return BadRequest("Datos inválidos.");
            }

            // Validaciones de negocio
            if (string.IsNullOrWhiteSpace(empleado.Nombre))
            {
                return BadRequest("El nombre es obligatorio.");
            }

            if (string.IsNullOrWhiteSpace(empleado.Cargo))
            {
                return BadRequest("El cargo es obligatorio.");
            }

            try
            {
                // Generar código automático si no viene
                if (string.IsNullOrWhiteSpace(empleado.CodigoEmpleado))
                {
                    var ultimoCodigo = await _context.Tripulacion
                        .OrderByDescending(t => t.Id)
                        .Select(t => t.CodigoEmpleado)
                        .FirstOrDefaultAsync();

                    empleado.CodigoEmpleado = GenerarCodigoEmpleado(ultimoCodigo);
                }

                // Establecer estado activo por defecto
                empleado.Estado = true;

                _context.Tripulacion.Add(empleado);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetById), new { id = empleado.Id }, empleado);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error en SQL Server: {ex.InnerException?.Message ?? ex.Message}");
            }
        }

        // PUT: api/Tripulacion/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, [FromBody] Tripulacion empleado)
        {
            if (id != empleado.Id)
            {
                return BadRequest("El ID no coincide.");
            }

            var tripulanteExistente = await _context.Tripulacion.FindAsync(id);
            if (tripulanteExistente == null)
            {
                return NotFound($"No se encontró tripulante con ID {id}");
            }

            try
            {
                tripulanteExistente.Nombre = empleado.Nombre;
                tripulanteExistente.Cargo = empleado.Cargo;
                tripulanteExistente.Estado = empleado.Estado;
                tripulanteExistente.IdEmpleado = empleado.IdEmpleado;
                
                // No actualizar CodigoEmpleado una vez creado
                
                await _context.SaveChangesAsync();

                return Ok(tripulanteExistente);
            }
            catch (DbUpdateConcurrencyException)
            {
                return StatusCode(500, "Error de concurrencia al actualizar.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error: {ex.InnerException?.Message ?? ex.Message}");
            }
        }

        // PATCH: api/Tripulacion/5/estado
        [HttpPatch("{id}/estado")]
        public async Task<IActionResult> CambiarEstado(int id)
        {
            var tripulante = await _context.Tripulacion.FindAsync(id);
            if (tripulante == null)
            {
                return NotFound($"No se encontró tripulante con ID {id}");
            }

            try
            {
                tripulante.Estado = !tripulante.Estado;
                await _context.SaveChangesAsync();

                return Ok(new { 
                    mensaje = $"Estado actualizado a {(tripulante.Estado ? "Activo" : "Inactivo")}", 
                    nuevoEstado = tripulante.Estado 
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error: {ex.InnerException?.Message ?? ex.Message}");
            }
        }

        // DELETE: api/Tripulacion/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var tripulante = await _context.Tripulacion.FindAsync(id);
            if (tripulante == null)
            {
                return NotFound($"No se encontró tripulante con ID {id}");
            }

            try
            {
                // Verificar si está asignado a algún vuelo activo
                var tieneVuelosActivos = await _context.Vuelos
                    .AnyAsync(v => (v.PilotoId == id || v.Tripulante1Id == id || v.Tripulante2Id == id) 
                                   && v.FechaSalida > DateTime.Now);

                if (tieneVuelosActivos)
                {
                    return BadRequest("No se puede eliminar. Este tripulante está asignado a vuelos futuros.");
                }

                _context.Tripulacion.Remove(tripulante);
                await _context.SaveChangesAsync();

                return Ok(new { mensaje = "Tripulante eliminado exitosamente" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error: {ex.InnerException?.Message ?? ex.Message}");
            }
        }

        // Método auxiliar para generar códigos secuenciales
        private string GenerarCodigoEmpleado(string? ultimoCodigo)
        {
            if (string.IsNullOrEmpty(ultimoCodigo))
            {
                return "EMP-001";
            }

            // Extraer número del formato "EMP-XXX"
            var partes = ultimoCodigo.Split('-');
            if (partes.Length == 2 && int.TryParse(partes[1], out int numero))
            {
                return $"EMP-{(numero + 1):D3}";
            }

            return "EMP-001";
        }
    }
}