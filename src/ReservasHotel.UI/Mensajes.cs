using System.Windows.Forms;
using ReservasHotel.Entities;

namespace ReservasHotel.UI
{
    /// <summary>
    /// Cuadros de mensaje uniformes. Los formularios nunca muestran excepciones:
    /// solo el texto que ya entrega la capa de negocio.
    /// </summary>
    internal static class Mensajes
    {
        private const string Titulo = "Reservas Hotel";

        public static void Mostrar(IWin32Window dueno, ResultadoOperacion resultado)
        {
            if (resultado == null)
            {
                Error(dueno, "No se pudo completar la operación. Intente de nuevo.");
                return;
            }

            MessageBox.Show(dueno, resultado.Mensaje, Titulo, MessageBoxButtons.OK,
                resultado.Exito ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        }

        public static void Info(IWin32Window dueno, string texto)
        {
            MessageBox.Show(dueno, texto, Titulo, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void Aviso(IWin32Window dueno, string texto)
        {
            MessageBox.Show(dueno, texto, Titulo, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static void Error(IWin32Window dueno, string texto)
        {
            MessageBox.Show(dueno, texto, Titulo, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static bool Confirmar(IWin32Window dueno, string texto)
        {
            return MessageBox.Show(dueno, texto, Titulo, MessageBoxButtons.YesNo,
                MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
        }
    }
}
