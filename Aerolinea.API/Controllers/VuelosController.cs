using Aerolinea.Core;
using Aerolinea.Core.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Aerolinea.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VuelosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public VuelosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("Futuros")]
        public async Task<ActionResult<List<Vuelo>>> GetVuelosFuturos()
        {
            return await _context.Vuelos
                .Include(v => v.Ventas) // Necesario para contar ocupados
                .Include(v => v.Avion)  // Necesario para saber capacidad
                .Where(v => v.FechaSalida > DateTime.Now)
                .OrderBy(v => v.FechaSalida)
                .ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Vuelo>> GetVuelo(int id)
        {
            var vuelo = await _context.Vuelos
                .Include(v => v.Ventas)
                .Include(v => v.Avion)
                .Include(v => v.Piloto)
                .Include(v => v.Tripulante1)
                .Include(v => v.Tripulante2)
                .FirstOrDefaultAsync(v => v.Id == id);

            if (vuelo == null) return NotFound();
            return Ok(vuelo);
        }

        [HttpPost]
        public async Task<ActionResult<Vuelo>> CrearVuelo([FromBody] Vuelo vuelo)
        {
            if (vuelo == null) return BadRequest();
            if (vuelo.FechaSalida < DateTime.Now) return BadRequest("Fecha inválida.");

            // Ya no asignamos AsientosTotales manuales.
            // La capacidad vendrá dada por vuelo.AvionId al consultarlo.

            _context.Vuelos.Add(vuelo);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetVuelo), new { id = vuelo.Id }, vuelo);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarVuelo(int id, [FromBody] Vuelo vuelo)
        {
            if (id != vuelo.Id) return BadRequest("ID incorrecto.");

            _context.Entry(vuelo).State = EntityState.Modified;

            // Evitamos que se intente actualizar propiedades que ya no existen
            // EF Core ignorará AsientosTotales si no están en el modelo.

            try { await _context.SaveChangesAsync(); }
            catch (DbUpdateConcurrencyException)
            {
                if (!VueloExists(id)) return NotFound();
                else throw;
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> EliminarVuelo(int id)
        {
            var vuelo = await _context.Vuelos.FindAsync(id);
            if (vuelo == null) return NotFound();

            if (await _context.Ventas.AnyAsync(v => v.VueloId == id))
                return BadRequest("No se puede eliminar un vuelo con ventas.");

            _context.Vuelos.Remove(vuelo);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private bool VueloExists(int id) => _context.Vuelos.Any(e => e.Id == id);
    }
}