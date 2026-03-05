using Aerolinea.Core;
using Aerolinea.Core.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Aerolinea.API.Controllers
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

        // GET: api/Ventas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Venta>>> GetVentas()
        {
            return await _context.Ventas
                .Include(v => v.InfoVuelo)
                .OrderByDescending(v => v.FechaVenta)
                .ToListAsync();
        }

        // POST: api/Ventas/Crear
        [HttpPost("Crear")]
        public async Task<ActionResult<Venta>> CrearVenta([FromBody] Venta ventaSolicitud)
        {
            // 1. Cargar Vuelo y su Avión
            var vuelo = await _context.Vuelos
                .Include(v => v.Avion)
                .FirstOrDefaultAsync(v => v.Id == ventaSolicitud.VueloId);

            if (vuelo == null) return BadRequest("Vuelo no encontrado.");
            if (vuelo.Avion == null) return BadRequest("Este vuelo no tiene avión asignado.");

            // 2. Validar Asiento Específico (No puede estar repetido)
            bool asientoOcupado = await _context.Ventas.AnyAsync(v =>
                v.VueloId == ventaSolicitud.VueloId && v.NumeroAsiento == ventaSolicitud.NumeroAsiento);

            if (asientoOcupado) return BadRequest($"El asiento {ventaSolicitud.NumeroAsiento} ya está ocupado.");

            // 3. Validar Capacidad Total (Overbooking)
            int ventasTotales = await _context.Ventas.CountAsync(v => v.VueloId == vuelo.Id);
            if (ventasTotales >= vuelo.Avion.CapacidadPasajeros)
            {
                return BadRequest("El vuelo está lleno. No quedan asientos disponibles.");
            }

            // 4. Crear Venta con todos los campos
            var nuevaVenta = new Venta
            {
                CodigoReserva = ventaSolicitud.CodigoReserva != Guid.Empty ? ventaSolicitud.CodigoReserva : Guid.NewGuid(),
                CodigoTicket = ventaSolicitud.CodigoTicket != Guid.Empty ? ventaSolicitud.CodigoTicket : Guid.NewGuid(),
                VueloId = vuelo.Id,
                NumeroAsiento = ventaSolicitud.NumeroAsiento,
                PasajeroNombre = ventaSolicitud.PasajeroNombre,
                PasajeroDocumento = ventaSolicitud.PasajeroDocumento ?? "PENDIENTE",
                MontoTotal = ventaSolicitud.MontoTotal,
                Impuestos = ventaSolicitud.Impuestos,
                FechaVenta = DateTime.Now,
                Canal = "WEB",
                EstadoPago = "PAGADO"
            };

            _context.Ventas.Add(nuevaVenta);
            await _context.SaveChangesAsync();

            return Ok(nuevaVenta);
        }

        // GET: api/Ventas/Ticket/{codigo}
        [HttpGet("Ticket/{codigo}")]
        public async Task<ActionResult<Venta>> GetTicket(Guid codigo)
        {
            var venta = await _context.Ventas
                .Include(v => v.InfoVuelo)
                    .ThenInclude(vuelo => vuelo.Avion)
                    .ThenInclude(avion => avion.Aerolinea)
                .FirstOrDefaultAsync(v => v.CodigoReserva == codigo || v.CodigoTicket == codigo);

            if (venta == null)
            {
                return NotFound($"No se encontró ningún ticket con el código: {codigo}");
            }

            return Ok(venta);
        }

        // POST: api/Ventas/SincronizarLote
        [HttpPost("SincronizarLote")]
        public async Task<IActionResult> SincronizarLote([FromBody] List<Venta> ventasOffline)
        {
            int guardadas = 0;
            int duplicadas = 0;
            int conflictos = 0;

            foreach (var venta in ventasOffline)
            {
                // Validar duplicados
                if (await _context.Ventas.AnyAsync(v => v.CodigoReserva == venta.CodigoReserva))
                {
                    duplicadas++;
                    continue;
                }

                var vuelo = await _context.Vuelos
                    .Include(v => v.Avion)
                    .FirstOrDefaultAsync(v => v.Id == venta.VueloId);

                if (vuelo != null && vuelo.Avion != null)
                {
                    // Validar asiento ocupado
                    bool asientoOcupado = await _context.Ventas.AnyAsync(v =>
                        v.VueloId == venta.VueloId && v.NumeroAsiento == venta.NumeroAsiento);

                    if (asientoOcupado)
                    {
                        conflictos++;
                        continue;
                    }

                    // Validar capacidad
                    int ocupados = await _context.Ventas.CountAsync(v => v.VueloId == vuelo.Id);
                    if (ocupados < vuelo.Avion.CapacidadPasajeros)
                    {
                        venta.Id = 0;
                        venta.Canal = "CAJA_SYNC";
                        venta.CodigoTicket = venta.CodigoTicket == Guid.Empty ? Guid.NewGuid() : venta.CodigoTicket;
                        _context.Ventas.Add(venta);
                        guardadas++;
                    }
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
    }
}