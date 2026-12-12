using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ReservasHotel.UI.Controles
{
    /// <summary>
    /// Icono circular de información para los avisos.
    /// </summary>
    public sealed class IconoInfo : Control
    {
        public IconoInfo()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            BackColor = Paleta.AzulAvisoFondo;
            Size = new Size(20, 20);
            TabStop = false;
            AccessibleRole = AccessibleRole.Graphic;
            AccessibleName = "Información";
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            float lado = System.Math.Min(Width, Height);
            using (SolidBrush azul = new SolidBrush(Paleta.AzulAvisoTexto))
            {
                g.FillEllipse(azul, 0.5f, 0.5f, lado - 1f, lado - 1f);
                g.FillEllipse(Brushes.White, lado * 0.5f - 1.4f, lado * 0.25f - 1.4f, 2.8f, 2.8f);
            }

            using (Pen blanca = new Pen(Color.White, 2f))
            {
                blanca.StartCap = LineCap.Round;
                blanca.EndCap = LineCap.Round;
                g.DrawLine(blanca, lado * 0.5f, lado * 0.45f, lado * 0.5f, lado * 0.75f);
            }
        }
    }
}
