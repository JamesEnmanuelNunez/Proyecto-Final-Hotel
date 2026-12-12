using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ReservasHotel.UI.Controles
{
    /// <summary>
    /// Insignia de identificación que encabeza el formulario de registro.
    /// </summary>
    public sealed class IconoTarjeta : Control
    {
        public IconoTarjeta()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            BackColor = Color.White;
            Size = new Size(56, 56);
            TabStop = false;
            AccessibleRole = AccessibleRole.Graphic;
            AccessibleName = "Identificación de cliente";
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (GraphicsPath fondo = Trazados.Redondeado(
                new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f), 12f))
            {
                using (SolidBrush relleno = new SolidBrush(Paleta.IconoTarjetaFondo))
                {
                    g.FillPath(relleno, fondo);
                }

                using (Pen borde = new Pen(Paleta.AzulAvisoBorde))
                {
                    g.DrawPath(borde, fondo);
                }
            }

            using (GraphicsPath tarjeta = Trazados.Redondeado(
                new RectangleF(15f, 18f, 26f, 20f), 3f))
            using (Pen trazo = new Pen(Paleta.AzulIcono, 1.7f))
            {
                g.DrawPath(trazo, tarjeta);
            }

            using (Pen trazo = new Pen(Paleta.AzulIcono, 1.3f))
            {
                g.DrawEllipse(trazo, 19f, 22.5f, 5.5f, 5.5f);
                g.DrawArc(trazo, 18.2f, 28f, 7f, 6f, 180f, 180f);
                g.DrawLine(trazo, 28f, 24f, 37f, 24f);
                g.DrawLine(trazo, 28f, 28f, 37f, 28f);
                g.DrawLine(trazo, 28f, 32f, 34f, 32f);
            }
        }
    }
}
