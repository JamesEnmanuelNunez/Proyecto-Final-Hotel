using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ReservasHotel.UI.Controles
{
    /// <summary>
    /// Casilla de verificación dibujada por la aplicación, con el estilo de Claria.
    /// </summary>
    public sealed class CasillaVerificacion : Control
    {
        private const int LadoCasilla = 16;
        private const int EspacioTexto = 8;
        private const float RadioCasilla = 4f;
        private bool _marcada;

        public CasillaVerificacion()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw | ControlStyles.UserPaint | ControlStyles.Selectable,
                true);
            Font = Tipografia.TextoPequeno;
            ForeColor = Paleta.TextoSecundario;
            Size = new Size(160, 24);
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

            float lado = Dpi.Escalar(g, LadoCasilla);
            float escala = Dpi.Factor(g);
            float y = (Height - lado) / 2f;
            RectangleF caja = new RectangleF(0.5f, y + 0.5f, lado - 1f, lado - 1f);

            using (GraphicsPath forma = Trazados.Redondeado(caja, RadioCasilla * escala))
            {
                using (SolidBrush relleno = new SolidBrush(_marcada ? Paleta.Primario : Paleta.Superficie))
                {
                    g.FillPath(relleno, forma);
                }

                using (Pen borde = new Pen(_marcada ? Paleta.Primario : Paleta.Borde))
                {
                    g.DrawPath(borde, forma);
                }
            }

            if (_marcada)
            {
                float k = lado / LadoCasilla;
                using (Pen tilde = new Pen(Color.White, 2f * escala))
                {
                    tilde.StartCap = LineCap.Round;
                    tilde.EndCap = LineCap.Round;
                    tilde.LineJoin = LineJoin.Round;
                    g.DrawLines(tilde, new[]
                    {
                        new PointF(4f * k, y + 8.5f * k),
                        new PointF(7f * k, y + 11.5f * k),
                        new PointF(12f * k, y + 5f * k)
                    });
                }
            }

            int xTexto = (int)lado + Dpi.Escalar(g, EspacioTexto);
            Rectangle areaTexto = new Rectangle(xTexto, 0, Math.Max(0, Width - xTexto), Height);
            TextRenderer.DrawText(g, Text ?? string.Empty, Font, areaTexto,
                Enabled ? ForeColor : Paleta.Deshabilitado,
                TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter |
                TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);

            if (Focused && ShowFocusCues)
            {
                ControlPaint.DrawFocusRectangle(g,
                    new Rectangle(0, (int)y - 1, (int)lado + 2, (int)lado + 2), ForeColor, BackColor);
            }
        }
    }
}
