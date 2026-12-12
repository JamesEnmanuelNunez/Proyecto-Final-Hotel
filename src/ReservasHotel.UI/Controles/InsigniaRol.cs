using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ReservasHotel.UI.Controles
{
    /// <summary>
    /// Píldora pequeña con el rol: dorada para Administrador, turquesa para Cliente.
    /// </summary>
    public class InsigniaRol : Control
    {
        private string _rol = "Cliente";

        public InsigniaRol()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw | ControlStyles.UserPaint |
                ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Paleta.AzulNoche;
            Size = new Size(110, 22);
            TabStop = false;
            AccessibleRole = AccessibleRole.StaticText;
        }

        [DefaultValue("Cliente")]
        public string Rol
        {
            get { return _rol; }
            set
            {
                _rol = value ?? string.Empty;
                Invalidate();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color fondo, tinta;
            EstiloGrid.ColoresEstado(_rol, out fondo, out tinta);

            using (GraphicsPath forma = Trazados.Redondeado(
                new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f), Height / 2f))
            using (SolidBrush relleno = new SolidBrush(fondo))
            {
                g.FillPath(relleno, forma);
            }

            TextRenderer.DrawText(g, _rol, Tipografia.Micro, ClientRectangle, tinta,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                TextFormatFlags.NoPadding);
        }
    }
}
