using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using ReservasHotel.UI.Controles;

namespace ReservasHotel.UI.Recursos
{
    /// <summary>
    /// Icono de la aplicación, dibujado una sola vez con la misma identidad del escudo.
    /// </summary>
    internal static class IconoApp
    {
        private static readonly Lazy<Icon> IconoLazy = new Lazy<Icon>(CrearIcono);

        public static Icon Icono
        {
            get { return IconoLazy.Value; }
        }

        private static Icon CrearIcono()
        {
            using (Bitmap mapa = new Bitmap(32, 32, PixelFormat.Format32bppArgb))
            {
                using (Graphics g = Graphics.FromImage(mapa))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    g.Clear(Color.Transparent);

                    using (GraphicsPath fondo = Trazados.Redondeado(
                        new RectangleF(0.5f, 0.5f, 31f, 31f), 7f))
                    {
                        using (SolidBrush azul = new SolidBrush(Paleta.AzulNoche))
                        {
                            g.FillPath(azul, fondo);
                        }

                        using (Pen oro = new Pen(Paleta.Dorado, 1.4f))
                        {
                            g.DrawPath(oro, fondo);
                        }
                    }

                    DibujarCresta(g);
                }

                IntPtr handle = mapa.GetHicon();
                try
                {
                    using (Icon temporal = Icon.FromHandle(handle))
                    {
                        return (Icon)temporal.Clone();
                    }
                }
                finally
                {
                    DestroyIcon(handle);
                }
            }
        }

        private static void DibujarCresta(Graphics g)
        {
            PointF[] corona =
            {
                new PointF(10f, 10f),
                new PointF(9f, 5.5f),
                new PointF(13f, 8f),
                new PointF(16f, 3.5f),
                new PointF(19f, 8f),
                new PointF(23f, 5.5f),
                new PointF(22f, 10f)
            };

            using (SolidBrush oro = new SolidBrush(Paleta.Dorado))
            {
                g.FillPolygon(oro, corona);
            }

            RectangleF area = new RectangleF(9f, 11f, 14f, 16f);
            using (GraphicsPath escudo = new GraphicsPath())
            {
                float centro = area.Left + area.Width / 2f;
                escudo.StartFigure();
                escudo.AddLine(area.Left, area.Top + 2f, area.Right, area.Top + 2f);
                escudo.AddLine(area.Right, area.Top + 2f, area.Right, area.Top + 8f);
                escudo.AddBezier(area.Right, area.Top + 8f, area.Right, area.Bottom - 3f,
                    centro + 3.5f, area.Bottom - 1f, centro, area.Bottom);
                escudo.AddBezier(centro, area.Bottom, centro - 3.5f, area.Bottom - 1f,
                    area.Left, area.Bottom - 3f, area.Left, area.Top + 8f);
                escudo.CloseFigure();

                using (SolidBrush relleno = new SolidBrush(Color.FromArgb(0x22, 0x35, 0x50)))
                {
                    g.FillPath(relleno, escudo);
                }

                using (Pen oro = new Pen(Paleta.Dorado, 1.3f))
                {
                    g.DrawPath(oro, escudo);
                }
            }

            using (Pen oro = new Pen(Paleta.Dorado, 1f))
            {
                oro.StartCap = LineCap.Round;
                oro.EndCap = LineCap.Round;
                g.DrawLine(oro, 12f, 17f, 12f, 23f);
                g.DrawLine(oro, 12.5f, 20.5f, 20.5f, 20.5f);
                g.DrawLine(oro, 13.5f, 22.5f, 13.5f, 24f);
                g.DrawLine(oro, 19.5f, 22.5f, 19.5f, 24f);
            }
        }

        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool DestroyIcon(IntPtr handle);
    }
}
