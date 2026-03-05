using Aerolinea.Caja.Services;
using Aerolinea.Core;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Aerolinea.Caja
{
    public partial class Form1 : Form
    {
        private System.Windows.Forms.Timer timerAutoSync;
        private bool isSyncing = false;
        private static readonly HttpClient httpClient = new HttpClient();

        public Form1()
        {
            InitializeComponent();
            timerAutoSync = new System.Windows.Forms.Timer();
            httpClient.Timeout = TimeSpan.FromSeconds(5);
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            if (CajeroSession.IsAuthenticated)
                this.Text = $"Aerolínea Caja - Cajero: {CajeroSession.CajeroNombre}";
            else
                this.Text = "Aerolínea Caja - No autenticado";

            using (var db = new LocalDbContext())
            {
                db.Database.EnsureCreated();
            }

            // Config UI
            numMonto.Enabled = false;
            numMonto.Maximum = 1000000;
            numMonto.DecimalPlaces = 2;

            // Eventos
            cboVuelos.SelectedIndexChanged += cboVuelos_SelectedIndexChanged;
            btnCorte.Click += btnCorte_Click;
            btnVender.Click += btnVender_Click;

            // Sincronización inicial
            await SincronizarDatosCompletosAsync();
            CargarComboVuelos();
            CargarGrid();

            // Timer Config - Sincronización automática cada 30 segundos
            timerAutoSync.Interval = 30000;
            timerAutoSync.Tick += TimerAutoSync_Tick;
            timerAutoSync.Start();
        }

        // ==========================================
        // VERIFICACIÓN DE CONECTIVIDAD
        // ==========================================
        private async Task<bool> TieneConexionInternet()
        {
            try
            {
                var response = await httpClient.GetAsync("http://aerolinea-intec.somee.com/api/Vuelos/Futuros");
                return response.IsSuccessStatusCode || response.StatusCode == System.Net.HttpStatusCode.Unauthorized;
            }
            catch
            {
                try
                {
                    var response = await httpClient.GetAsync("https://www.google.com");
                    return response.IsSuccessStatusCode;
                }
                catch
                {
                    return false;
                }
            }
        }

        private async void TimerAutoSync_Tick(object sender, EventArgs e)
        {
            if (isSyncing) return;

            bool tieneInternet = await TieneConexionInternet();

            if (!tieneInternet)
            {
                this.Text = "Aerolínea Caja - ⚠️ Sin Conexión (Offline)";
                return;
            }

            this.Text = $"Aerolínea Caja - ✅ Online - Cajero: {CajeroSession.CajeroNombre}";
            ProcesarSubidaVentas(true);
        }

        private async void btnSync_Click(object sender, EventArgs e)
        {
            await SincronizarDatosCompletosAsync();
            CargarComboVuelos();
            ProcesarSubidaVentas(false);
        }

        // ==========================================
        // SINCRONIZACIÓN DE VUELOS
        // ==========================================
        private async Task SincronizarDatosCompletosAsync()
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;

                bool tieneInternet = await TieneConexionInternet();
                if (!tieneInternet)
                {
                    MessageBox.Show("❌ Sin conexión a internet.\n\nTrabajando en modo OFFLINE con datos locales.",
                        "Sin Conexión", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var vuelosApi = await ApiService.ObtenerVuelosDesdeApi();

                if (vuelosApi == null || vuelosApi.Count == 0)
                {
                    MessageBox.Show("⚠️ No se pudieron obtener vuelos desde el servidor.\n\n" +
                        "Verifica:\n" +
                        "- Que el servidor esté activo\n" +
                        "- Que existan vuelos creados con fechas futuras\n" +
                        "- Tu conexión a internet",
                        "Sin Vuelos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (var db = new LocalDbContext())
                {
                    db.VuelosLocales.RemoveRange(db.VuelosLocales);
                    db.SaveChanges();

                    foreach (var vuelo in vuelosApi)
                    {
                        db.VuelosLocales.Add(new VueloLocal
                        {
                            Id = vuelo.Id,
                            CodigoVuelo = vuelo.CodigoVuelo ?? "N/A",
                            Origen = vuelo.Origen ?? "N/A",
                            Destino = vuelo.Destino ?? "N/A",
                            FechaSalida = vuelo.FechaSalida,
                            Precio = vuelo.Precio
                        });
                    }

                    db.SaveChanges();
                }

                MessageBox.Show($"✅ Se sincronizaron {vuelosApi.Count} vuelo(s) correctamente.",
                    "Sincronización Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Error al sincronizar:\n\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        // ==========================================
        // CARGAR VUELOS EN COMBOBOX
        // ==========================================
        private void CargarComboVuelos()
        {
            try
            {
                using (var db = new LocalDbContext())
                {
                    var vuelos = db.VuelosLocales
                        .Where(v => v.FechaSalida >= DateTime.Now)
                        .OrderBy(v => v.FechaSalida)
                        .ToList();

                    // ✅ LIMPIAR COMPLETAMENTE EL COMBOBOX
                    cboVuelos.DataSource = null;
                    cboVuelos.Items.Clear();

                    if (vuelos.Count == 0)
                    {
                        int totalVuelos = db.VuelosLocales.Count();
                        if (totalVuelos > 0)
                        {
                            MessageBox.Show($"⚠️ Hay {totalVuelos} vuelo(s) en la base de datos,\npero todos tienen fechas pasadas.\n\n" +
                                $"Fecha actual: {DateTime.Now:dd/MM/yyyy HH:mm}\n\n" +
                                "Por favor, crea vuelos con fechas futuras en el sistema web.",
                                "Sin Vuelos Futuros", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                        return;
                    }

                    // ✅ USAR BINDINGSOURCE PARA EVITAR INVALIDCASTEXCEPTION
                    var bindingSource = new BindingSource
                    {
                        DataSource = vuelos
                    };

                    cboVuelos.DataSource = bindingSource;
                    cboVuelos.DisplayMember = "Descripcion";
                    cboVuelos.ValueMember = "Id";
                    cboVuelos.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar vuelos:\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==========================================
        // EVENTO: SELECCIÓN DE VUELO (CORREGIDO)
        // ==========================================
        private void cboVuelos_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboVuelos.SelectedIndex == -1) return;

            try
            {
                // ✅ CORRECCIÓN CRÍTICA: Obtener el objeto completo en lugar de SelectedValue
                var vueloSeleccionado = cboVuelos.SelectedItem as VueloLocal;
                if (vueloSeleccionado == null) return;

                int vueloId = vueloSeleccionado.Id;

                using (var db = new LocalDbContext())
                {
                    var vuelo = db.VuelosLocales.Find(vueloId);
                    if (vuelo != null)
                    {
                        numMonto.Value = vuelo.Precio;
                        numMonto.Enabled = true;
                    }
                }

                CargarAsientosDisponibles(vueloId);
            }
            catch (InvalidCastException ex)
            {
                MessageBox.Show($"❌ Error de conversión:\n\n{ex.Message}\n\n" +
                    $"Tipo detectado: {cboVuelos.SelectedValue?.GetType().Name ?? "NULL"}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al seleccionar vuelo:\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==========================================
        // CARGAR ASIENTOS DISPONIBLES
        // ==========================================
        private void CargarAsientosDisponibles(int vueloId)
        {
            try
            {
                using (var db = new LocalDbContext())
                {
                    var asientosOcupados = db.VentasLocales
                        .Where(v => v.VueloId == vueloId)
                        .Select(v => v.NumeroAsiento)
                        .ToList();

                    var asientosNube = db.AsientosOcupados
                        .Where(a => a.VueloId == vueloId)
                        .Select(a => a.NumeroAsiento)
                        .ToList();

                    asientosOcupados.AddRange(asientosNube);

                    var todosAsientos = new List<string>();
                    for (int fila = 1; fila <= 30; fila++)
                    {
                        foreach (char letra in new[] { 'A', 'B', 'C', 'D', 'E', 'F' })
                        {
                            string asiento = $"{fila}{letra}";
                            if (!asientosOcupados.Contains(asiento))
                            {
                                todosAsientos.Add(asiento);
                            }
                        }
                    }

                    if (todosAsientos.Count == 0)
                    {
                        MessageBox.Show("❌ No quedan asientos disponibles en este vuelo.",
                            "Vuelo Lleno", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        cboAsiento.DataSource = null;
                        return;
                    }

                    cboAsiento.DataSource = todosAsientos;
                    cboAsiento.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar asientos:\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==========================================
        // VENDER BOLETO (CORREGIDO)
        // ==========================================
        private void btnVender_Click(object sender, EventArgs e)
        {
            if (cboVuelos.SelectedIndex == -1)
            {
                MessageBox.Show("⚠️ Selecciona un vuelo.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPasajero.Text))
            {
                MessageBox.Show("⚠️ Ingresa el nombre del pasajero.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cboAsiento.SelectedValue == null)
            {
                MessageBox.Show("⚠️ Selecciona un asiento.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // ✅ CORRECCIÓN: Obtener ID del objeto completo
                var vueloSeleccionado = cboVuelos.SelectedItem as VueloLocal;
                if (vueloSeleccionado == null)
                {
                    MessageBox.Show("❌ Error al obtener el vuelo seleccionado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int vueloId = vueloSeleccionado.Id;
                string asiento = cboAsiento.SelectedValue?.ToString() ?? string.Empty;
                decimal precioBase = numMonto.Value;

                if (precioBase <= 0)
                {
                    MessageBox.Show("⚠️ El precio no puede ser cero.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (var db = new LocalDbContext())
                {
                    var venta = new VentaLocal
                    {
                        CodigoUnico = Guid.NewGuid(),
                        Pasajero = txtPasajero.Text.Trim(),
                        PasajeroDocumento = string.IsNullOrWhiteSpace(txtDocumento.Text) ? "PENDIENTE" : txtDocumento.Text.Trim(),
                        NumeroAsiento = asiento,
                        Monto = precioBase * 1.18m,
                        Impuestos = precioBase * 0.18m,
                        VueloId = vueloId,
                        Fecha = DateTime.Now,
                        Sincronizado = false
                    };

                    db.VentasLocales.Add(venta);
                    db.SaveChanges();
                }

                MessageBox.Show($"✅ Venta guardada localmente.\n\n" +
                    $"Vuelo: {vueloSeleccionado.CodigoVuelo}\n" +
                    $"Asiento: {asiento}\n" +
                    $"Pasajero: {txtPasajero.Text}\n" +
                    $"Total: ${precioBase * 1.18m:N2}",
                    "Venta Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LimpiarFormulario();
                CargarGrid();
                CargarAsientosDisponibles(vueloId);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Error al procesar la venta:\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==========================================
        // SINCRONIZAR VENTAS PENDIENTES
        // ==========================================
        private void ProcesarSubidaVentas(bool modoSilencioso)
        {
            isSyncing = true;
            try
            {
                using (var dbLocal = new LocalDbContext())
                {
                    var pendientes = dbLocal.VentasLocales.Where(v => !v.Sincronizado).ToList();
                    if (pendientes.Count == 0)
                    {
                        if (!modoSilencioso)
                            MessageBox.Show("✅ Todo sincronizado.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    using (var dbNube = new AppDbContext())
                    {
                        if (!dbNube.Database.CanConnect())
                        {
                            if (!modoSilencioso)
                                MessageBox.Show("❌ No se pudo conectar a la base de datos en la nube.",
                                    "Error de Conexión", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        int sincronizadas = 0;
                        foreach (var p in pendientes)
                        {
                            if (string.IsNullOrWhiteSpace(p.NumeroAsiento)) continue;

                            if (dbNube.Ventas.Any(x => x.CodigoReserva == p.CodigoUnico))
                            {
                                p.Sincronizado = true;
                                continue;
                            }

                            var vueloNube = dbNube.Vuelos.Find(p.VueloId);
                            if (vueloNube != null)
                            {
                                var nuevaVenta = new Aerolinea.Core.Models.Venta
                                {
                                    CodigoReserva = p.CodigoUnico,
                                    CodigoTicket = Guid.NewGuid(),
                                    PasajeroNombre = p.Pasajero,
                                    PasajeroDocumento = p.PasajeroDocumento ?? "PENDIENTE",
                                    NumeroAsiento = p.NumeroAsiento,
                                    MontoTotal = p.Monto,
                                    Impuestos = p.Impuestos,
                                    VueloId = p.VueloId,
                                    FechaVenta = p.Fecha,
                                    Canal = "CAJA_AEROPUERTO",
                                    EstadoPago = "PAGADO"
                                };

                                dbNube.Ventas.Add(nuevaVenta);
                                p.Sincronizado = true;
                                sincronizadas++;
                            }
                        }

                        dbNube.SaveChanges();
                        dbLocal.SaveChanges();

                        if (!modoSilencioso)
                        {
                            MessageBox.Show($"✅ Se sincronizaron {sincronizadas} venta(s) correctamente.",
                                "Sincronización Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            CargarGrid();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                if (!modoSilencioso)
                    MessageBox.Show($"❌ Error al sincronizar ventas:\n{ex.Message}",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                isSyncing = false;
            }
        }

        // ==========================================
        // CORTE DE CAJA
        // ==========================================
        private void btnCorte_Click(object sender, EventArgs e)
        {
            try
            {
                using (var db = new LocalDbContext())
                {
                    var ventasHoy = db.VentasLocales.Where(v => v.Fecha.Date == DateTime.Today).ToList();
                    decimal totalRecaudado = ventasHoy.Sum(v => v.Monto);
                    int cantidadVentas = ventasHoy.Count;

                    var ventasPendientes = db.VentasLocales.Where(v => !v.Sincronizado).Count();

                    MessageBox.Show($"📊 CORTE DE CAJA - {DateTime.Now:dd/MM/yyyy}\n\n" +
                        $"Ventas del día: {cantidadVentas}\n" +
                        $"Total recaudado: ${totalRecaudado:N2}\n\n" +
                        $"⚠️ Ventas pendientes de sincronizar: {ventasPendientes}",
                        "Corte de Caja", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al generar corte de caja:\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==========================================
        // MÉTODOS AUXILIARES
        // ==========================================
        private void CargarGrid()
        {
            try
            {
                using (var db = new LocalDbContext())
                {
                    var ventas = db.VentasLocales.OrderByDescending(x => x.Fecha).ToList();
                    gridVentas.DataSource = ventas;

                    if (gridVentas.Columns.Count > 0 && gridVentas.Columns.Contains("CodigoUnico"))
                    {
                        gridVentas.Columns["CodigoUnico"].HeaderText = "Código";
                        gridVentas.Columns["Pasajero"].HeaderText = "Pasajero";
                        gridVentas.Columns["NumeroAsiento"].HeaderText = "Asiento";
                        gridVentas.Columns["Monto"].HeaderText = "Total";
                        gridVentas.Columns["Fecha"].HeaderText = "Fecha";
                        gridVentas.Columns["Sincronizado"].HeaderText = "Sync";

                        if (gridVentas.Columns.Contains("Id"))
                            gridVentas.Columns["Id"].Visible = false;
                        if (gridVentas.Columns.Contains("VueloId"))
                            gridVentas.Columns["VueloId"].Visible = false;
                        if (gridVentas.Columns.Contains("PasajeroDocumento"))
                            gridVentas.Columns["PasajeroDocumento"].Visible = false;
                        if (gridVentas.Columns.Contains("Impuestos"))
                            gridVentas.Columns["Impuestos"].Visible = false;
                        if (gridVentas.Columns.Contains("CodigoUnico"))
                            gridVentas.Columns["CodigoUnico"].Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar el grid:\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarFormulario()
        {
            txtPasajero.Clear();
            txtDocumento.Clear();
            cboVuelos.SelectedIndex = -1;
            cboAsiento.DataSource = null;
            numMonto.Value = 0;
            numMonto.Enabled = false;
        }
    }
}