using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ReservasHotel.UI.Controles
{
    /// <summary>
    /// Marco de entrada de Claria para controles nativos que no aceptan borde redondeado
    /// (ComboBox, DateTimePicker, NumericUpDown, TextBox multilínea). Pinta el fondo
    /// SuperficieBaja y el borde de 8 px, y mantiene centrado a su único control hijo, que
    /// debe ir sin borde propio.
    /// </summary>
    public class MarcoEntrada : Panel
    {
        private const int MargenHorizontal = 10;
        private const int MargenVertical = 8;

        private Control _hijo;
        private bool _conFoco;

        public MarcoEntrada()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            BackColor = Paleta.SuperficieBaja;
            Size = new Size(160, 40);
            TabStop = false;
        }

        protected override void OnControlAdded(ControlEventArgs e)
        {
            base.OnControlAdded(e);
            if (_hijo != null)
            {
                return;
            }

            _hijo = e.Control;
            _hijo.BackColor = Paleta.SuperficieBaja;
            _hijo.Enter += AlCambiarFoco;
            _hijo.Leave += AlCambiarFoco;
            _hijo.EnabledChanged += AlCambiarFoco;
            _hijo.SizeChanged += AlCambiarTamanoHijo;
            Ubicar();
        }

        protected override void OnControlRemoved(ControlEventArgs e)
        {
            base.OnControlRemoved(e);
            if (e.Control != _hijo)
            {
                return;
            }

            _hijo.Enter -= AlCambiarFoco;
            _hijo.Leave -= AlCambiarFoco;
            _hijo.EnabledChanged -= AlCambiarFoco;
            _hijo.SizeChanged -= AlCambiarTamanoHijo;
            _hijo = null;
        }

        protected override void OnLayout(LayoutEventArgs levent)
        {
            base.OnLayout(levent);
            Ubicar();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (_hijo != null && e.Button == MouseButtons.Left)
            {
                _hijo.Focus();
            }
        }

        private void AlCambiarFoco(object sender, EventArgs e)
        {
            _conFoco = _hijo != null && _hijo.ContainsFocus;
            Invalidate();
        }

        private void AlCambiarTamanoHijo(object sender, EventArgs e)
        {
            Ubicar();
        }

        private void Ubicar()
        {
            if (_hijo == null)
            {
                return;
            }

            int margenX = Dpi.Escalar(this, MargenHorizontal);
            TextBox texto = _hijo as TextBox;
            if (texto != null && texto.Multiline)
            {
                int margenY = Dpi.Escalar(this, MargenVertical);
                Rectangle interior = new Rectangle(margenX, margenY,
                    Math.Max(1, Width - margenX * 2), Math.Max(1, Height - margenY * 2));
                if (_hijo.Bounds != interior)
                {
                    _hijo.Bounds = interior;
                }

                return;
            }

            int ancho = Math.Max(1, Width - margenX * 2);
            int y = Math.Max(0, (Height - _hijo.Height) / 2);
            if (_hijo.Left != margenX || _hijo.Top != y || _hijo.Width != ancho)
            {
                _hijo.SetBounds(margenX, y, ancho, _hijo.Height);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            bool activo = _hijo == null || _hijo.Enabled;
            Color relleno = activo ? Paleta.SuperficieBaja : Paleta.SuperficieMedia;
            Color borde = _conFoco ? Paleta.Primario : Paleta.Borde;
            if (_hijo != null)
            {
                _hijo.BackColor = relleno;
            }

            Graphics g = e.Graphics;
            g.Clear(Trazados.FondoDe(this));
            g.SmoothingMode = SmoothingMode.AntiAlias;
            RectangleF area = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);

            using (GraphicsPath figura = Trazados.Redondeado(area, Dpi.Escalar(g, Medidas.RadioEntrada)))
            {
                using (SolidBrush pincel = new SolidBrush(relleno))
                {
                    g.FillPath(pincel, figura);
                }

                using (Pen lapiz = new Pen(borde, _conFoco ? 1.5f * Dpi.Factor(g) : 1f))
                {
                    g.DrawPath(lapiz, figura);
                }
            }
        }
    }
}
