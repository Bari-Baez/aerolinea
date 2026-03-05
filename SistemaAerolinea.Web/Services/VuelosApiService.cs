using Aerolinea.Core.Models;
using Newtonsoft.Json;

namespace SistemaAerolinea.Web.Services
{
    public class VuelosApiService
    {
        private readonly HttpClient _httpClient;

        // ⚠️ REEMPLAZA CON TU URL DE SOMEE
        private readonly string _baseUrl = "http://www.aerolinea-INTEC.somee.com";

        public VuelosApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _httpClient.BaseAddress = new Uri(_baseUrl);
        }

        public async Task<List<Vuelo>> ObtenerVuelosFuturos()
        {
            try
            {
                // Consumimos el endpoint que ya creaste en la API
                var response = await _httpClient.GetAsync("Vuelos/Futuros");

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<List<Vuelo>>(json);
                }
            }
            catch (Exception)
            {
                // Manejo de error silencioso o log
            }
            return new List<Vuelo>();
        }
    }
}