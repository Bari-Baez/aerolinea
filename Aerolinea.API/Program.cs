using Aerolinea.Core;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// ==========================================
// 1. SERVICIOS DE LA APLICACIÓN
// ==========================================

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.WriteIndented = true;
        options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    });

// Conectar a la base de datos
builder.Services.AddDbContext<AppDbContext>(options =>
{
    var conexion = builder.Configuration.GetConnectionString("DefaultConnection");
    if (!string.IsNullOrWhiteSpace(conexion)) options.UseSqlServer(conexion);
});

// ✅ AGREGAR SWAGGER (Documentación de API)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Aerolínea INTEC API",
        Version = "v1",
        Description = "API REST para el Sistema de Gestión de Aerolínea - Proyecto Final",
        Contact = new Microsoft.OpenApi.Models.OpenApiContact
        {
            Name = "Equipo Aerolinea",
            Email = "Ninguno"
        }
    });
});

// Agregar CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// ==========================================
// 2. CONSTRUIR LA APLICACIÓN
// ==========================================

var app = builder.Build();

// ✅ HABILITAR SWAGGER EN TODOS LOS ENTORNOS (Desarrollo Y Producción)
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Aerolínea API v1");
    c.RoutePrefix = string.Empty; // Swagger disponible en la raíz: http://tudominio.com/
});

// Página de errores detallados solo en desarrollo
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseRouting();

app.MapControllers();

app.Run();