using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ReservasHotel.UI.Controles
{
    /// <summary>
    /// Tarjeta de Claria: panel de esquinas redondeadas con relleno y borde de 1 px, sin sombra.
    /// Su BackColor sigue al relleno, de modo que las etiquetas y casillas que contiene
    /// heredan el mismo color sin configurarlo una por una.
    /// </summary>
    public class PanelRedondeado : Panel
    {
        private int _radio = Medidas.RadioTarjeta;
        private Color _colorRelleno = Paleta.Superficie;
        private Color _colorBorde = Paleta.Borde;

        public PanelRedondeado()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            BackColor = _colorRelleno;
        }

        /// <summary>
        /// Radio de las esquinas, en píxeles a 96 ppp.
        /// </summary>
        [DefaultValue(Medidas.RadioTarjeta)]
        public int Radio
        {
            get { return _radio; }
            set
            {
                _radio = value < 0 ? 0 : value;
                Invalidate();
            }
        }

        public Color ColorRelleno
        {
            get { return _colorRelleno; }
            set
            {
                _colorRelleno = value;
                BackColor = value;
                Invalidate();
            }
        }

        /// <summary>
        /// Color del borde de 1 px; Color.Empty para no dibujarlo.
        /// </summary>
        public Color ColorBorde
        {
            get { return _colorBorde; }
            set
            {
                _colorBorde = value;
                Invalidate();
            }
        }

        private bool ShouldSerializeColorRelleno()
        {
            return _colorRelleno != Paleta.Superficie;
        }

        private void ResetColorRelleno()
        {
            ColorRelleno = Paleta.Superficie;
        }

        private bool ShouldSerializeColorBorde()
        {
            return _colorBorde != Paleta.Borde;
        }

        private void ResetColorBorde()
        {
            ColorBorde = Paleta.Borde;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.Clear(Trazados.FondoDe(this));
            g.SmoothingMode = SmoothingMode.AntiAlias;
            RectangleF area = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);

            using (GraphicsPath forma = Trazados.Redondeado(area, Dpi.Escalar(g, _radio)))
            {
                using (SolidBrush relleno = new SolidBrush(_colorRelleno))
                {
                    g.FillPath(relleno, forma);
                }

                if (_colorBorde != Color.Empty)
                {
                    using (Pen borde = new Pen(_colorBorde))
                    {
                        g.DrawPath(borde, forma);
                    }
                }
            }
        }
    }
}
