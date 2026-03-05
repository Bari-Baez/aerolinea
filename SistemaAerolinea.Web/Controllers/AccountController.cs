using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using SistemaAerolinea.Web.Services;

namespace SistemaAerolinea.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApiService _api;

        public AccountController(ApiService api)
        {
            _api = api;
        }

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string password)
        {
            // Validación de campos vacíos
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                ModelState.AddModelError("", "El email y contraseña son requeridos.");
                return View();
            }

            // 1. Consultamos a la API en Somee si el usuario existe
            var usuario = await _api.Login(email, password);

            if (usuario != null)
            {
                // 2. Normalización del Rol para evitar fallos en el Layout
                string rolNormalizado = usuario.Rol?.ToUpper() ?? "USER";

                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, usuario.NombreCompleto),
                    new Claim(ClaimTypes.Email, usuario.Email),
                    new Claim(ClaimTypes.Role, rolNormalizado)
                };

                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                // 3. Creación de la Cookie de sesión con configuración mejorada
                var authProperties = new AuthenticationProperties
                {
                    IsPersistent = true,
                    ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(20)
                };

                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(identity),
                    authProperties);

                // 4. Redirección Inteligente
                if (rolNormalizado == "ADMIN")
                {
                    return RedirectToAction("Index", "Admin");
                }

                return RedirectToAction("Index", "Home");
            }

            // Manejo de errores estándar
            ModelState.AddModelError("", "Correo o contraseña incorrectos.");
            return View();
        }

        // ✅ NUEVO: GET Registro
        [HttpGet]
        public IActionResult Registro() => View();

        // ✅ NUEVO: POST Registro
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registro(string nombreCompleto, string email, string password, string confirmPassword)
        {
            // 1. Validación de campos
            if (string.IsNullOrWhiteSpace(nombreCompleto) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                ModelState.AddModelError("", "Todos los campos son requeridos.");
                return View();
            }

            // 2. Validar que las contraseñas coincidan
            if (password != confirmPassword)
            {
                ModelState.AddModelError("", "Las contraseñas no coinciden.");
                return View();
            }

            // 3. Validar longitud mínima de contraseña
            if (password.Length < 6)
            {
                ModelState.AddModelError("", "La contraseña debe tener al menos 6 caracteres.");
                return View();
            }

            // 4. Validar formato de email
            if (!email.Contains("@"))
            {
                ModelState.AddModelError("", "El email no es válido.");
                return View();
            }

            // 5. Intentar registrar en la API
            var (exito, mensaje, usuario) = await _api.Registro(email, password, nombreCompleto);

            if (exito)
            {
                TempData["Success"] = "Registro exitoso. Ahora puedes iniciar sesión.";
                return RedirectToAction("Login", "Account");
            }

            // Si falla, mostrar el error
            ModelState.AddModelError("", mensaje);
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            // Borrar completamente la sesión y cookies
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            
            // Limpiar cookies específicamente
            Response.Cookies.Delete(CookieAuthenticationDefaults.AuthenticationScheme);
            
            // Limpiar cualquier otra cookie de sesión
            foreach (var cookie in Request.Cookies.Keys)
            {
                Response.Cookies.Delete(cookie);
            }

            return RedirectToAction("Login", "Account");
        }
    }
}