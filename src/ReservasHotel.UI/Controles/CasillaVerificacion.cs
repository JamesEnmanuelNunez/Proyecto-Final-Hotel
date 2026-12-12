using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ReservasHotel.UI.Controles
{
    /// <summary>
    /// Casilla de verificación dibujada por la aplicación, coherente con el resto de la paleta.
    /// </summary>
    public sealed class CasillaVerificacion : Control
    {
        private const int LadoCasilla = 16;
        private const int EspacioTexto = 8;
        private bool _marcada;

        public CasillaVerificacion()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw | ControlStyles.UserPaint | ControlStyles.Selectable,
                true);
            BackColor = Color.White;
            Font = Tipografia.Texto;
            ForeColor = Paleta.TextoEtiqueta;
            Size = new Size(160, 22);
            Cursor = Cursors.Hand;
            TabStop = true;
            AccessibleRole = AccessibleRole.CheckButton;
        }

        /// <summary>
        /// Estado de la casilla.
        /// </summary>
        [DefaultValue(false)]
        public bool Checked
        {
            get { return _marcada; }
            set
            {
                if (_marcada == value)
                {
                    return;
                }

                _marcada = value;
                Invalidate();
                OnCheckedChanged(EventArgs.Empty);
            }
        }

        public event EventHandler CheckedChanged;

        private void OnCheckedChanged(EventArgs e)
        {
            EventHandler controlador = CheckedChanged;
            if (controlador != null)
            {
                controlador(this, e);
            }
        }

        protected override void OnClick(EventArgs e)
        {
            Focus();
            base.OnClick(e);
            Checked = !Checked;
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left)
            {
                Focus();
            }
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                Checked = !Checked;
                e.Handled = true;
                e.SuppressKeyPress = true;
                return;
            }

            base.OnKeyDown(e);
        }

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            Invalidate();
        }

        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            Invalidate();
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int y = (Height - LadoCasilla) / 2;
            RectangleF caja = new RectangleF(0.5f, y + 0.5f, LadoCasilla - 1f, LadoCasilla - 1f);

            using (GraphicsPath forma = Trazados.Redondeado(caja, 3.5f))
            {
                using (SolidBrush relleno = new SolidBrush(_marcada ? Paleta.Turquesa : Color.White))
                {
                    g.FillPath(relleno, forma);
                }

                using (Pen borde = new Pen(_marcada ? Paleta.Turquesa : Paleta.BordeFuerte))
                {
                    g.DrawPath(borde, forma);
                }
            }

            if (_marcada)
            {
                using (Pen tilde = new Pen(Color.White, 2f))
                {
                    tilde.StartCap = LineCap.Round;
                    tilde.EndCap = LineCap.Round;
                    g.DrawLines(tilde, new[]
                    {
                        new PointF(4f, y + 8.5f),
                        new PointF(7f, y + 11.5f),
                        new PointF(12.5f, y + 5f)
                    });
                }
            }

            int xTexto = LadoCasilla + EspacioTexto;
            Rectangle areaTexto = new Rectangle(xTexto, 0, Math.Max(0, Width - xTexto), Height);
            TextRenderer.DrawText(g, Text ?? string.Empty, Font, areaTexto, ForeColor,
                TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter |
                TextFormatFlags.EndEllipsis);

            if (Focused && ShowFocusCues)
            {
                ControlPaint.DrawFocusRectangle(g,
                    new Rectangle(0, y - 1, LadoCasilla + 2, LadoCasilla + 2), ForeColor, BackColor);
            }
        }
    }
}
