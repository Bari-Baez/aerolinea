using Aerolinea.Core;
using Aerolinea.Core.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Aerolinea.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        // POST: api/Account/Login
        [HttpPost("Login")]
        public async Task<ActionResult<Usuario>> Login([FromBody] LoginRequest request)
        {
            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Email == request.Email && u.Password == request.Password && u.Activo);

            if (usuario == null) return Unauthorized("Credenciales inválidas");

            return Ok(usuario);
        }

        // POST: api/Account/Registro
        [HttpPost("Registro")]
        public async Task<ActionResult<Usuario>> Registro([FromBody] RegistroRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password) || string.IsNullOrWhiteSpace(request.NombreCompleto))
                return BadRequest(new { mensaje = "Todos los campos son requeridos." });

            var usuarioExistente = await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == request.Email);
            if (usuarioExistente != null)
                return BadRequest(new { mensaje = "El email ya está registrado." });

            var nuevoUsuario = new Usuario
            {
                Email = request.Email,
                Password = request.Password,
                NombreCompleto = request.NombreCompleto,
                Rol = "CLIENTE",
                Activo = true
            };

            try
            {
                _context.Usuarios.Add(nuevoUsuario);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    mensaje = "Registro exitoso. Ahora puedes iniciar sesión.",
                    usuario = nuevoUsuario
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = "Error al registrar usuario: " + ex.Message });
            }
        }

        // GET: api/Account/CrearAdmin
        [HttpGet("CrearAdmin")]
        public async Task<ActionResult> CrearAdmin()
        {
            try
            {
                var email = "admin@aerolinea.com";
                var pass = "admin123";

                var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == email);

                if (usuario != null)
                {
                    return Ok($"EL USUARIO YA EXISTÍA EN SOMEE.\nID: {usuario.Id}\nEmail: {usuario.Email}\nPass en BD: '{usuario.Password}'\nRol: {usuario.Rol}\nActivo: {usuario.Activo}");
                }
                else
                {
                    var nuevoAdmin = new Usuario
                    {
                        NombreCompleto = "Super Administrador (Nube)",
                        Email = email,
                        Password = pass,
                        Rol = "ADMIN",
                        Activo = true
                    };

                    _context.Usuarios.Add(nuevoAdmin);
                    await _context.SaveChangesAsync();

                    return Ok($"NO EXISTÍA. Se acaba de crear exitosamente.\nPrueba loguearte con:\nUser: {email}\nPass: {pass}");
                }
            }
            catch (Exception ex)
            {
                return BadRequest("Error al intentar crear/verificar admin: " + ex.Message);
            }
        }
    }

    public class LoginRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class RegistroRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string NombreCompleto { get; set; } = string.Empty;
    }
}