using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ReservasHotel.UI.Controles
{
    /// <summary>
    /// Convierte medidas diseñadas a 96 ppp a las del monitor actual. WinForms escala los
    /// tamaños y las fuentes, pero los controles que dibujan a mano conservan sus coordenadas
    /// en píxeles; sin esta conversión el texto queda más grande que su rectángulo y se recorta.
    /// </summary>
    internal static class Dpi
    {
        [DllImport("user32.dll")]
        private static extern uint GetDpiForWindow(IntPtr ventana);

        /// <summary>
        /// Factor del monitor donde se está pintando: 1 en 96 ppp, 1.5 en 144 ppp.
        /// </summary>
        public static float Factor(Graphics g)
        {
            return g == null || g.DpiX <= 0f ? 1f : g.DpiX / 96f;
        }

        /// <summary>
        /// Factor del monitor del control. Requiere que el handle ya exista; hasta entonces
        /// se asume 96 ppp y WinForms se encarga del escalado del propio control.
        /// </summary>
        public static float Factor(Control control)
        {
            if (control == null || !control.IsHandleCreated)
            {
                return 1f;
            }

            try
            {
                uint dpi = GetDpiForWindow(control.Handle);
                return dpi == 0 ? 1f : dpi / 96f;
            }
            catch (EntryPointNotFoundException)
            {
                // Windows anterior a 10 1607: el proceso solo puede ser system-DPI aware.
                return 1f;
            }
            catch (DllNotFoundException)
            {
                return 1f;
            }
        }

        public static int Escalar(Graphics g, float valor)
        {
            return (int)Math.Round(valor * Factor(g), MidpointRounding.AwayFromZero);
        }

        public static int Escalar(Control control, float valor)
        {
            return (int)Math.Round(valor * Factor(control), MidpointRounding.AwayFromZero);
        }
    }
}
