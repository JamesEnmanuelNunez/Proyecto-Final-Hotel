using System;
using System.Diagnostics;
using System.Globalization;
using System.Threading;
using System.Windows.Forms;

namespace ReservasHotel.UI
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        private static void Main()
        {
            ConfigurarCultura();

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += AlErrorEnHilo;
            AppDomain.CurrentDomain.UnhandledException += AlErrorNoControlado;

            try
            {
                while (true)
                {
                    using (FrmLogin login = new FrmLogin())
                    {
                        if (login.ShowDialog() != DialogResult.OK)
                        {
                            return;
                        }
                    }

                    using (FrmPrincipal principal = new FrmPrincipal())
                    {
                        Application.Run(principal);
                        if (!principal.CerrarSesionSolicitado)
                        {
                            return;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Nunca se muestra el detalle técnico al usuario (RN-22).
                Debug.WriteLine("Error no controlado en la aplicación: " + ex);
                MessageBox.Show(
                    "No se pudo iniciar la aplicación. Verifique la configuración e intente de nuevo.",
                    "Reservas Hotel", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void ConfigurarCultura()
        {
            // Fechas y moneda consistentes en todos los formularios (dd/MM/yyyy y C2).
            CultureInfo cultura = new CultureInfo("es-DO");
            CultureInfo.DefaultThreadCurrentCulture = cultura;
            CultureInfo.DefaultThreadCurrentUICulture = cultura;
            Thread.CurrentThread.CurrentCulture = cultura;
            Thread.CurrentThread.CurrentUICulture = cultura;
        }

        private static void AlErrorEnHilo(object sender, ThreadExceptionEventArgs e)
        {
            Debug.WriteLine("Error de interfaz no controlado: " + e.Exception);
            MessageBox.Show(
                "Ocurrió un problema inesperado. Intente de nuevo.",
                "Reservas Hotel", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private static void AlErrorNoControlado(object sender, UnhandledExceptionEventArgs e)
        {
            Debug.WriteLine("Error no controlado: " + e.ExceptionObject);
            MessageBox.Show(
                "Ocurrió un problema inesperado y la aplicación debe cerrarse.",
                "Reservas Hotel", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
