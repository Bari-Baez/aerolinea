using Aerolinea.Core;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using SistemaAerolinea.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. Agregar servicios MVC
builder.Services.AddControllersWithViews();

// 2. Conectar al Core (Base de Datos Central)
builder.Services.AddDbContext<AppDbContext>(options =>
{
    var conexion = builder.Configuration.GetConnectionString("DefaultConnection");
    if (!string.IsNullOrWhiteSpace(conexion)) options.UseSqlServer(conexion);
});

// 3. NUEVO: Registrar el Servicio de API 
// Esto permite que el HomeController y AccountController puedan usar "ApiService"
builder.Services.AddHttpClient<ApiService>();

// 4. Configurar Login (Cookies)
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(option =>
    {
        option.LoginPath = "/Account/Login"; // Si no estás logueado, te manda aquí
        option.AccessDeniedPath = "/Home/Index";
        option.ExpireTimeSpan = TimeSpan.FromMinutes(20);
    });

// 5. Configurar Logging
builder.Services.AddLogging(config =>
{
    config.AddConsole();
    config.AddDebug();
});

var app = builder.Build();

// 6. Configurar pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Orden de seguridad
app.UseAuthentication(); // ¿Quién eres?
app.UseAuthorization();  // ¿Qué permiso tienes?

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();