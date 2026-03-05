using Aerolinea.Core.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Aerolinea.Caja.Services
{
    public static class ApiService
    {
        // ✅ CORRECCIÓN: URL sin www y con minúsculas
        private static readonly string baseUrl = "http://aerolinea-intec.somee.com/api";
        private static readonly HttpClient client = new HttpClient();

        public static async Task<Usuario> AutenticarCajero(string email, string password)
        {
            try
            {
                var request = new { Email = email, Password = password };
                var content = new StringContent(JsonConvert.SerializeObject(request), Encoding.UTF8, "application/json");
                
                // ✅ MEJORA: Agregar timeout
                client.Timeout = TimeSpan.FromSeconds(10);
                
                var response = await client.PostAsync($"{baseUrl}/Account/Login", content);

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var usuario = JsonConvert.DeserializeObject<Usuario>(json);
                    
                    if (usuario?.Rol?.ToUpper() == "CAJERO" || usuario?.Rol?.ToUpper() == "ADMIN")
                    {
                        return usuario;
                    }
                    else
                    {
                        MessageBox.Show($"Usuario sin permisos. Rol detectado: {usuario?.Rol ?? "NULL"}", 
                            "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                else
                {
                    // ✅ MEJORA: Mostrar detalle del error HTTP
                    var errorContent = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Error de autenticación ({response.StatusCode}):\n{errorContent}", 
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (TaskCanceledException)
            {
                MessageBox.Show("La conexión con el servidor tardó demasiado. Verifica tu conexión a internet.", 
                    "Timeout", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show($"No se pudo conectar al servidor:\n{ex.Message}\n\nURL: {baseUrl}/Account/Login", 
                    "Error de Conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inesperado: {ex.Message}\n\nDetalles: {ex.GetType().Name}", 
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return null;
        }

        public static async Task<List<VueloDTO>> ObtenerVuelosDesdeApi()
        {
            try
            {
                string url = $"{baseUrl}/Vuelos/Futuros";
                HttpResponseMessage response = await client.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<List<VueloDTO>>(json);
                }
            }
            catch (Exception) { }
            return null;
        }

        public static async Task<bool> SincronizarLote(List<VentaLocal> ventasLocales)
        {
            try
            {
                var ventasParaApi = ventasLocales.Select(v => new VentaDTO
                {
                    CodigoReserva = v.CodigoUnico,
                    PasajeroNombre = v.Pasajero,
                    PasajeroDocumento = v.PasajeroDocumento,
                    NumeroAsiento = v.NumeroAsiento,
                    MontoTotal = v.Monto,
                    Impuestos = v.Impuestos,
                    VueloId = v.VueloId,
                    FechaVenta = v.Fecha,
                    Canal = "CAJA_OFFLINE_SYNC",
                    EstadoPago = "PAGADO"
                }).ToList();

                var json = JsonConvert.SerializeObject(ventasParaApi);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await client.PostAsync($"{baseUrl}/Ventas/SincronizarLote", content);

                return response.IsSuccessStatusCode;
            }
            catch (Exception) { return false; }
        }
    }

    public class Usuario
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string NombreCompleto { get; set; }
        public string Rol { get; set; }
    }

    public class VentaLocal
    {
        public int Id { get; set; }
        public string Pasajero { get; set; }
        public string PasajeroDocumento { get; set; }
        public decimal Monto { get; set; }
        public decimal Impuestos { get; set; }
        public int VueloId { get; set; }
        public DateTime Fecha { get; set; }
        public string NumeroAsiento { get; set; }
        public Guid CodigoUnico { get; set; }
        public bool Sincronizado { get; set; }
    }

    public class VueloDTO
    {
        public int Id { get; set; }
        public string CodigoVuelo { get; set; }
        public string Origen { get; set; }
        public string Destino { get; set; }
        public DateTime FechaSalida { get; set; }
        public decimal Precio { get; set; }
    }

    public class VentaDTO
    {
        public Guid CodigoReserva { get; set; }
        public string PasajeroNombre { get; set; }
        public string PasajeroDocumento { get; set; }
        public string NumeroAsiento { get; set; }
        public decimal MontoTotal { get; set; }
        public decimal Impuestos { get; set; }
        public int VueloId { get; set; }
        public DateTime FechaVenta { get; set; }
        public string Canal { get; set; }
        public string EstadoPago { get; set; }
    }
}