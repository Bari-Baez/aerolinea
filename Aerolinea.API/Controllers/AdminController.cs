using Aerolinea.Core;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Aerolinea.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Admin/Dashboard
        // Devuelve las estadísticas para la pantalla principal
        [HttpGet("Dashboard")]
        public async Task<ActionResult<DashboardStats>> GetDashboard()
        {
            var stats = new DashboardStats
            {
                // Contamos vuelos que no han salido
                VuelosActivos = await _context.Vuelos.CountAsync(v => v.FechaSalida > DateTime.Now),

                // Sumamos el total de dinero vendido
                IngresosTotales = await _context.Ventas.SumAsync(v => v.MontoTotal),

                // Contamos boletos vendidos
                Pasajeros = await _context.Ventas.CountAsync()
            };

            return Ok(stats);
        }
    }

    // Clase pequeña para enviar los datos (DTO)
    public class DashboardStats
    {
        public int VuelosActivos { get; set; }
        public decimal IngresosTotales { get; set; }
        public int Pasajeros { get; set; }
    }
}