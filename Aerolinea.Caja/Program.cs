using System;
using System.Windows.Forms;

namespace Aerolinea.Caja
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            //  MOSTRAR LOGIN PRIMERO
            LoginForm loginForm = new LoginForm();
            
            if (loginForm.ShowDialog() == DialogResult.OK)
            {
                // Si el login fue exitoso, mostrar Form1
                Application.Run(new Form1());
            }
            else
            {
                // Si se cancela o hay error, cerrar la aplicación
                Application.Exit();
            }
        }
    }
}