using Aerolinea.Caja.Services;
using System;
using System.Windows.Forms;

namespace Aerolinea.Caja
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private async void btnIniciarSesion_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Ingrese email y contraseña.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Deshabilitar botón mientras autentica
            btnIniciarSesion.Enabled = false;
            btnIniciarSesion.Text = "Autenticando...";
            this.Cursor = Cursors.WaitCursor;

            try
            {
                var usuario = await ApiService.AutenticarCajero(email, password);

                if (usuario != null)
                {
                    // Guardar sesión global
                    CajeroSession.IsAuthenticated = true;
                    CajeroSession.CajeroId = usuario.Id;
                    CajeroSession.CajeroNombre = usuario.NombreCompleto;
                    CajeroSession.CajeroEmail = usuario.Email;

                    MessageBox.Show($"¡Bienvenido {usuario.NombreCompleto}!", "Acceso Concedido", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Credenciales incorrectas o sin permisos de CAJERO/ADMIN.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error de conexión: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Restaurar estado del botón
                btnIniciarSesion.Enabled = true;
                btnIniciarSesion.Text = "Iniciar Sesión";
                this.Cursor = Cursors.Default;
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            Application.Exit();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            // Configuración inicial
            txtPassword.PasswordChar = '●';
            this.AcceptButton = btnIniciarSesion;
        }

        private void txtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permitir Enter para iniciar sesión
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnIniciarSesion_Click(sender, e);
            }
        }
    }

    // Clase estática para mantener la sesión del cajero
    public static class CajeroSession
    {
        public static bool IsAuthenticated { get; set; } = false;
        public static int CajeroId { get; set; }
        public static string CajeroNombre { get; set; } = string.Empty;
        public static string CajeroEmail { get; set; } = string.Empty;
    }
}