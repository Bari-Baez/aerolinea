using Aerolinea.Core;
using Aerolinea.Core.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace SistemaAerolinea.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VentasController : ControllerBase
    {
        private readonly AppDbContext _context;

        public VentasController(AppDbContext context)
        {
            _context = context;
        }

        // ==========================================
        // 1. VENTA WEB (Cliente Final)
        // ==========================================
        [HttpPost("Crear")]
        public async Task<IActionResult> CrearVenta([FromBody] Venta venta)
        {
            // A. Cargar Vuelo y su Avión (NECESARIO para saber la capacidad)
            var vuelo = await _context.Vuelos
                .Include(v => v.Avion)
                .FirstOrDefaultAsync(v => v.Id == venta.VueloId);

            if (vuelo == null) return BadRequest(new { mensaje = "El vuelo no existe." });
            if (vuelo.Avion == null) return BadRequest(new { mensaje = "Este vuelo no tiene avión asignado." });

            // B. VALIDACIÓN DE CAPACIDAD (OVERBOOKING)
            // Contamos cuántas ventas reales existen para este vuelo
            int ventasActuales = await _context.Ventas.CountAsync(v => v.VueloId == vuelo.Id);

            if (ventasActuales >= vuelo.Avion.CapacidadPasajeros)
            {
                return BadRequest(new { mensaje = "El vuelo está lleno. No quedan asientos disponibles." });
            }

            // C. VALIDACIÓN DE ASIENTO ESPECÍFICO
            bool estaOcupado = await _context.Ventas.AnyAsync(v =>
                v.VueloId == venta.VueloId &&
                v.NumeroAsiento == venta.NumeroAsiento);

            if (estaOcupado)
            {
                return BadRequest(new { mensaje = $"¡Lo sentimos! El asiento {venta.NumeroAsiento} acaba de ser ocupado." });
            }

            // D. Preparar Venta
            venta.CodigoReserva = Guid.NewGuid();
            venta.FechaVenta = DateTime.Now;
            venta.Canal = "WEB";
            venta.EstadoPago = "PAGADO";

            // E. Guardar
            _context.Ventas.Add(venta);
            // ❌ BORRADO: vuelo.AsientosDisponibles -= 1; (Ya no existe esta propiedad)

            try
            {
                await _context.SaveChangesAsync();
                return Ok(venta);
            }
            catch (DbUpdateException)
            {
                return BadRequest(new { mensaje = "Error de concurrencia: El asiento ya no está disponible." });
            }
        }

        // ==========================================
        // 2. SINCRONIZACIÓN CAJA (Empleado)
        // ==========================================
        [HttpPost("SincronizarLote")]
        public async Task<IActionResult> SincronizarLote([FromBody] List<Venta> ventasOffline)
        {
            int guardadas = 0;
            int duplicadas = 0;
            int conflictos = 0;

            foreach (var venta in ventasOffline)
            {
                // A. IDEMPOTENCIA
                if (await _context.Ventas.AnyAsync(v => v.CodigoReserva == venta.CodigoReserva))
                {
                    duplicadas++;
                    continue;
                }

                // B. CONFLICTO DE ASIENTO
                bool asientoOcupado = await _context.Ventas.AnyAsync(v =>
                    v.VueloId == venta.VueloId &&
                    v.NumeroAsiento == venta.NumeroAsiento);

                if (asientoOcupado)
                {
                    conflictos++;
                    continue;
                }

                // C. GUARDAR
                // Nota: Validamos que el vuelo exista, pero confiamos en que la Caja no vendió más de la capacidad
                var vuelo = await _context.Vuelos.FindAsync(venta.VueloId);
                if (vuelo != null)
                {
                    venta.Id = 0;
                    venta.FechaVenta = venta.FechaVenta;
                    venta.Canal = "CAJA_OFFLINE";

                    _context.Ventas.Add(venta);
                    // ❌ BORRADO: vuelo.AsientosDisponibles -= 1;

                    guardadas++;
                }
            }

            await _context.SaveChangesAsync();

            return Ok(new
            {
                mensaje = "Sincronización completada",
                guardadas,
                duplicadas,
                conflictos
            });
        }

        // ==========================================
        // 3. OBTENER TICKET (Compartido)
        // ==========================================
        [HttpGet("Ticket/{codigo}")]
        public async Task<ActionResult<Venta>> GetTicket(Guid codigo)
        {
            var venta = await _context.Ventas
                .Include(v => v.InfoVuelo)
                    .ThenInclude(vuelo => vuelo.Avion) // Incluimos el Avión para ver modelo/matrícula
                    .ThenInclude(avion => avion.Aerolinea) // Incluimos Aerolínea para el nombre
                .FirstOrDefaultAsync(v => v.CodigoReserva == codigo);

            if (venta == null) return NotFound();
            return Ok(venta);
        }
    }
}