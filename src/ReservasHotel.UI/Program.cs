using System;
using System.Diagnostics;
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
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                Application.Run(new FrmLogin());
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
    }
}
