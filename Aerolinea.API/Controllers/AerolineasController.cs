using Aerolinea.Core;
using Aerolinea.Core.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Aerolinea.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AerolineasController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AerolineasController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Aerolineas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AerolineaEntity>>> GetAerolineas()
        {
            return await _context.Aerolineas.ToListAsync();
        }

        // GET: api/Aerolineas/5
        [HttpGet("{id}")]
        public async Task<ActionResult<AerolineaEntity>> GetAerolinea(int id)
        {
            var aerolinea = await _context.Aerolineas.FindAsync(id);
            if (aerolinea == null) return NotFound();
            return aerolinea;
        }

        // POST: api/Aerolineas
        [HttpPost]
        public async Task<ActionResult<AerolineaEntity>> CrearAerolinea(AerolineaEntity aerolinea)
        {
            if (aerolinea == null) return BadRequest();

            // Validar campos requeridos
            if (string.IsNullOrWhiteSpace(aerolinea.Nombre))
                return BadRequest(new { mensaje = "El nombre de la aerolínea es requerido." });

            try
            {
                _context.Aerolineas.Add(aerolinea);
                await _context.SaveChangesAsync();
                return CreatedAtAction(nameof(GetAerolinea), new { id = aerolinea.Id }, aerolinea);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = "Error al crear aerolínea: " + ex.Message });
            }
        }

        // PUT: api/Aerolineas/5
        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarAerolinea(int id, AerolineaEntity aerolinea)
        {
            if (id != aerolinea.Id) return BadRequest();

            _context.Entry(aerolinea).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AerolineaExists(id)) return NotFound();
                throw;
            }

            return NoContent();
        }

        // DELETE: api/Aerolineas/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAerolinea(int id)
        {
            var aerolinea = await _context.Aerolineas.FindAsync(id);
            if (aerolinea == null) return NotFound();

            _context.Aerolineas.Remove(aerolinea);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool AerolineaExists(int id)
        {
            return _context.Aerolineas.Any(e => e.Id == id);
        }
    }
}