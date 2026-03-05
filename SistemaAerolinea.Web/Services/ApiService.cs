using Aerolinea.Core.Models;
using Newtonsoft.Json;
using System.Text;

namespace SistemaAerolinea.Web.Services
{
    public class ApiService
    {
        private readonly HttpClient _http;
        private readonly string _baseUrl = "http://aerolinea-intec.somee.com/api/";
        private readonly ILogger<ApiService>? _logger;

        public ApiService(HttpClient http, ILogger<ApiService>? logger = null)
        {
            _http = http;
            _http.BaseAddress = new Uri(_baseUrl);
            _logger = logger;
        }

        // ==========================================
        // 1. AUTENTICACIÓN Y DASHBOARD
        // ==========================================
        public async Task<Usuario?> Login(string email, string password)
        {
            try
            {
                var content = new StringContent(JsonConvert.SerializeObject(new { Email = email, Password = password }), Encoding.UTF8, "application/json");
                var response = await _http.PostAsync("Account/Login", content);
                if (response.IsSuccessStatusCode)
                    return JsonConvert.DeserializeObject<Usuario>(await response.Content.ReadAsStringAsync());
            }
            catch { }
            return null;
        }

        public async Task<(bool Exito, string Mensaje, Usuario? Usuario)> Registro(string email, string password, string nombreCompleto)
        {
            try
            {
                var content = new StringContent(
                    JsonConvert.SerializeObject(new { Email = email, Password = password, NombreCompleto = nombreCompleto }),
                    Encoding.UTF8,
                    "application/json");
                
                var response = await _http.PostAsync("Account/Registro", content);
                
                if (response.IsSuccessStatusCode)
                {
                    var respuesta = JsonConvert.DeserializeObject<dynamic>(await response.Content.ReadAsStringAsync());
                    var usuario = JsonConvert.DeserializeObject<Usuario>(JsonConvert.SerializeObject(respuesta.usuario));
                    return (true, "Registro exitoso", usuario);
                }
                else
                {
                    var errorResponse = JsonConvert.DeserializeObject<dynamic>(await response.Content.ReadAsStringAsync());
                    string mensaje = errorResponse?.mensaje ?? "Error al registrar usuario";
                    return (false, mensaje, null);
                }
            }
            catch (Exception ex)
            {
                return (false, $"Error de conexión: {ex.Message}", null);
            }
        }

        public async Task<DashboardStats?> GetDashboard()
        {
            try
            {
                var response = await _http.GetAsync("Admin/Dashboard");
                if (response.IsSuccessStatusCode)
                    return JsonConvert.DeserializeObject<DashboardStats>(await response.Content.ReadAsStringAsync());
            }
            catch { }
            return new DashboardStats();
        }

        // ==========================================
        // 2. GESTIÓN DE VUELOS
        // ==========================================
        public async Task<List<Vuelo>> GetVuelos()
        {
            try
            {
                var response = await _http.GetAsync("Vuelos/Futuros");
                if (response.IsSuccessStatusCode)
                    return JsonConvert.DeserializeObject<List<Vuelo>>(await response.Content.ReadAsStringAsync()) ?? new List<Vuelo>();
            }
            catch { }
            return new List<Vuelo>();
        }

        public async Task<Vuelo?> GetVueloById(int id)
        {
            try
            {
                var response = await _http.GetAsync($"Vuelos/{id}");
                if (response.IsSuccessStatusCode)
                    return JsonConvert.DeserializeObject<Vuelo>(await response.Content.ReadAsStringAsync());
            }
            catch { }
            return null;
        }

        public async Task<bool> CrearVuelo(Vuelo vuelo)
        {
            try
            {
                var content = new StringContent(JsonConvert.SerializeObject(vuelo), Encoding.UTF8, "application/json");
                var response = await _http.PostAsync("Vuelos", content);
                return response.IsSuccessStatusCode;
            }
            catch { return false; }
        }

        public async Task<bool> ActualizarVuelo(Vuelo vuelo)
        {
            try
            {
                var content = new StringContent(JsonConvert.SerializeObject(vuelo), Encoding.UTF8, "application/json");
                var response = await _http.PutAsync($"Vuelos/{vuelo.Id}", content);
                return response.IsSuccessStatusCode;
            }
            catch { return false; }
        }

        // ==========================================
        // 3. GESTIÓN DE FLOTA (AEROLÍNEAS Y AVIONES)
        // ==========================================

        public async Task<List<AerolineaEntity>> GetAerolineas()
        {
            try
            {
                var response = await _http.GetAsync("Aerolineas");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    _logger?.LogInformation($"GetAerolineas response: {json}");
                    return JsonConvert.DeserializeObject<List<AerolineaEntity>>(json) ?? new List<AerolineaEntity>();
                }
            }
            catch (Exception ex)
            {
                _logger?.LogError($"Error en GetAerolineas: {ex.Message}");
            }
            return new List<AerolineaEntity>();
        }

        public async Task<bool> CrearAerolinea(AerolineaEntity aerolinea)
        {
            try
            {
                var content = new StringContent(JsonConvert.SerializeObject(aerolinea), Encoding.UTF8, "application/json");
                var response = await _http.PostAsync("Aerolineas", content);
                
                _logger?.LogInformation($"CrearAerolinea Response: {response.StatusCode}");
                
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger?.LogError($"Error en CrearAerolinea: {ex.Message}");
                return false;
            }
        }

        public async Task<List<Avion>> GetAviones()
        {
            try
            {
                _logger?.LogInformation("Llamando a GET /api/Aviones");
                
                var response = await _http.GetAsync("Aviones");
                
                _logger?.LogInformation($"GetAviones Status: {response.StatusCode}");
                
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    _logger?.LogInformation($"GetAviones JSON recibido: {json.Substring(0, Math.Min(200, json.Length))}...");
                    
                    var aviones = JsonConvert.DeserializeObject<List<Avion>>(json) ?? new List<Avion>();
                    
                    _logger?.LogInformation($"GetAviones deserializó {aviones.Count} aviones");
                    
                    return aviones;
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger?.LogWarning($"GetAviones falló: {response.StatusCode} - {errorContent}");
                }
            }
            catch (Exception ex)
            {
                _logger?.LogError($"❌ Exception en GetAviones: {ex.Message}\n{ex.StackTrace}");
            }
            return new List<Avion>();
        }

        public async Task<bool> CrearAvion(Avion avion)
        {
            try
            {
                var json = JsonConvert.SerializeObject(avion);
                _logger?.LogInformation($"Enviando avión a API: {json}");

                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _http.PostAsync("Aviones", content);

                _logger?.LogInformation($"CrearAvion Response Status: {response.StatusCode}");

                var responseContent = await response.Content.ReadAsStringAsync();
                _logger?.LogInformation($"CrearAvion Response Content: {responseContent}");

                if (response.IsSuccessStatusCode)
                {
                    _logger?.LogInformation($"✅ Avión creado exitosamente: {avion.Modelo}");
                    return true;
                }
                else
                {
                    _logger?.LogWarning($"❌ API retornó error: {response.StatusCode} - {responseContent}");
                    return false;
                }
            }
            catch (Exception ex)
            {
                _logger?.LogError($"❌ Exception en CrearAvion: {ex.Message}\n{ex.StackTrace}");
                return false;
            }
        }

        // ==========================================
        // 4. GESTIÓN DE TRIPULACIÓN
        // ==========================================
        
        public async Task<List<Tripulacion>> GetTripulacion()
        {
            try
            {
                var response = await _http.GetAsync("Tripulacion");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<List<Tripulacion>>(json) ?? new List<Tripulacion>();
                }
            }
            catch (Exception ex)
            {
                _logger?.LogError($"Error en GetTripulacion: {ex.Message}");
            }
            return new List<Tripulacion>();
        }

        public async Task<Tripulacion?> GetTripulacionById(int id)
        {
            try
            {
                var response = await _http.GetAsync($"Tripulacion/{id}");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<Tripulacion>(json);
                }
            }
            catch (Exception ex)
            {
                _logger?.LogError($"Error en GetTripulacionById: {ex.Message}");
            }
            return null;
        }

        public async Task<bool> CrearTripulacion(Tripulacion empleado)
        {
            try
            {
                var content = new StringContent(JsonConvert.SerializeObject(empleado), Encoding.UTF8, "application/json");
                var response = await _http.PostAsync("Tripulacion", content);
                
                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    _logger?.LogError($"Error al crear tripulación: {error}");
                }
                
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger?.LogError($"Exception en CrearTripulacion: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> ActualizarTripulacion(Tripulacion empleado)
        {
            try
            {
                var content = new StringContent(JsonConvert.SerializeObject(empleado), Encoding.UTF8, "application/json");
                var response = await _http.PutAsync($"Tripulacion/{empleado.Id}", content);
                
                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    _logger?.LogError($"Error al actualizar tripulación: {error}");
                }
                
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger?.LogError($"Exception en ActualizarTripulacion: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> CambiarEstadoTripulacion(int id)
        {
            try
            {
                var response = await _http.PatchAsync($"Tripulacion/{id}/estado", null);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger?.LogError($"Exception en CambiarEstadoTripulacion: {ex.Message}");
                return false;
            }
        }

        public async Task<(bool exito, string mensaje)> EliminarTripulacion(int id)
        {
            try
            {
                var response = await _http.DeleteAsync($"Tripulacion/{id}");
                var content = await response.Content.ReadAsStringAsync();
                
                if (response.IsSuccessStatusCode)
                {
                    return (true, "Tripulante eliminado exitosamente");
                }
                else
                {
                    // Extraer mensaje de error
                    return (false, content.Contains("vuelos futuros") ? content.Trim('"') : "Error al eliminar");
                }
            }
            catch (Exception ex)
            {
                _logger?.LogError($"Exception en EliminarTripulacion: {ex.Message}");
                return (false, $"Error: {ex.Message}");
            }
        }

        // ==========================================
        // 5. GESTIÓN DE VENTAS
        // ==========================================

        public async Task<List<Venta>> GetVentas()
        {
            try
            {
                var response = await _http.GetAsync("Ventas");
                if (response.IsSuccessStatusCode)
                    return JsonConvert.DeserializeObject<List<Venta>>(await response.Content.ReadAsStringAsync()) ?? new List<Venta>();
            }
            catch { }
            return new List<Venta>();
        }

        public async Task<Venta> PostVenta(Venta venta)
        {
            var content = new StringContent(JsonConvert.SerializeObject(venta), Encoding.UTF8, "application/json");
            var response = await _http.PostAsync("Ventas/Crear", content);
            if (response.IsSuccessStatusCode)
                return JsonConvert.DeserializeObject<Venta>(await response.Content.ReadAsStringAsync());

            throw new Exception("Error al procesar la venta en la API.");
        }

        public async Task<Venta?> GetTicket(Guid codigo)
        {
            try
            {
                var response = await _http.GetAsync($"Ventas/Ticket/{codigo}");
                if (response.IsSuccessStatusCode)
                    return JsonConvert.DeserializeObject<Venta>(await response.Content.ReadAsStringAsync());
            }
            catch { }
            return null;
        }
    }

    public class DashboardStats
    {
        public int VuelosActivos { get; set; }
        public decimal IngresosTotales { get; set; }
        public int Pasajeros { get; set; }
    }
}