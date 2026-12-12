using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ReservasHotel.UI.Controles
{
    /// <summary>
    /// Trazados que comparten los controles pintados por la aplicación.
    /// </summary>
    internal static class Trazados
    {
        /// <summary>
        /// Rectángulo de esquinas redondeadas. El radio se reduce si no cabe en la figura.
        /// </summary>
        public static GraphicsPath Redondeado(RectangleF rectangulo, float radio)
        {
            float diametro = Math.Min(radio * 2f, Math.Min(rectangulo.Width, rectangulo.Height));
            GraphicsPath path = new GraphicsPath();
            path.StartFigure();
            path.AddArc(rectangulo.Left, rectangulo.Top, diametro, diametro, 180f, 90f);
            path.AddArc(rectangulo.Right - diametro, rectangulo.Top, diametro, diametro, 270f, 90f);
            path.AddArc(rectangulo.Right - diametro, rectangulo.Bottom - diametro, diametro, diametro, 0f, 90f);
            path.AddArc(rectangulo.Left, rectangulo.Bottom - diametro, diametro, diametro, 90f, 90f);
            path.CloseFigure();
            return path;
        }

        /// <summary>
        /// Color que se ve detrás de un control: el relleno de la tarjeta redondeada que lo
        /// contiene o, si no hay una, el color de fondo del contenedor. Sirve para pintar
        /// las esquinas de los controles redondeados sin dejar un recuadro de otro color.
        /// </summary>
        public static Color FondoDe(Control control)
        {
            Control padre = control == null ? null : control.Parent;
            while (padre != null)
            {
                PanelRedondeado tarjeta = padre as PanelRedondeado;
                if (tarjeta != null)
                {
                    return tarjeta.ColorRelleno;
                }

                if (padre is CampoTexto || padre is MarcoEntrada)
                {
                    padre = padre.Parent;
                    continue;
                }

                if (padre.BackColor.A == 255)
                {
                    return padre.BackColor;
                }

                padre = padre.Parent;
            }

            return Paleta.Superficie;
        }
    }
}
