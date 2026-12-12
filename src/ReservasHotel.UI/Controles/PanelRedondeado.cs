using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ReservasHotel.UI.Controles
{
    /// <summary>
    /// Panel de esquinas redondeadas con relleno y borde configurables. Se usa para la
    /// tarjeta blanca del registro y para los avisos.
    /// </summary>
    public class PanelRedondeado : Panel
    {
        private int _radio = 12;
        private Color _colorRelleno = Color.White;
        private Color _colorBorde = Color.Empty;

        public PanelRedondeado()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            BackColor = Color.White;
        }

        [DefaultValue(12)]
        public int Radio
        {
            get { return _radio; }
            set
            {
                _radio = value < 0 ? 0 : value;
                Invalidate();
            }
        }

        [DefaultValue(typeof(Color), "White")]
        public Color ColorRelleno
        {
            get { return _colorRelleno; }
            set
            {
                _colorRelleno = value;
                Invalidate();
            }
        }

        [DefaultValue(typeof(Color), "Empty")]
        public Color ColorBorde
        {
            get { return _colorBorde; }
            set
            {
                _colorBorde = value;
                Invalidate();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            RectangleF area = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);

            using (GraphicsPath forma = Trazados.Redondeado(area, _radio))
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
