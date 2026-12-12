using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ReservasHotel.UI.Controles
{
    public enum IconoNav
    {
        Inicio,
        Reservas,
        Habitaciones,
        Usuarios,
        Reportes,
        Salir
    }

    /// <summary>
    /// Botón de la barra lateral: icono dibujado, texto y estado activo con barra dorada.
    /// </summary>
    public class BotonNavegacion : Control
    {
        private bool _activo;
        private bool _dentro;
        private IconoNav _icono = IconoNav.Inicio;

        public BotonNavegacion()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw | ControlStyles.UserPaint | ControlStyles.Selectable, true);
            BackColor = Paleta.AzulNoche;
            ForeColor = Paleta.TextoSobreOscuro;
            Font = Tipografia.BotonMediano;
            Cursor = Cursors.Hand;
            Size = new Size(240, 46);
            AccessibleRole = AccessibleRole.PushButton;
        }

        [DefaultValue(false)]
        public bool Activo
        {
            get { return _activo; }
            set { _activo = value; Invalidate(); }
        }

        [DefaultValue(IconoNav.Inicio)]
        public IconoNav Icono
        {
            get { return _icono; }
            set { _icono = value; Invalidate(); }
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            Invalidate();
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            _dentro = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _dentro = false;
            Invalidate();
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space)
            {
                OnClick(EventArgs.Empty);
            }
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

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color fondo = _activo ? Paleta.NavActivo : (_dentro ? Paleta.NavHover : Paleta.AzulNoche);
            using (SolidBrush pincel = new SolidBrush(fondo))
            {
                g.FillRectangle(pincel, ClientRectangle);
            }

            if (_activo)
            {
                using (SolidBrush oro = new SolidBrush(Paleta.Dorado))
                {
                    g.FillRectangle(oro, 0, 0, 4, Height);
                }
            }

            Color tinta = _activo ? Color.White : ForeColor;
            using (Pen trazo = new Pen(_activo ? Paleta.Dorado : tinta, 1.8f))
            {
                trazo.LineJoin = LineJoin.Round;
                trazo.StartCap = LineCap.Round;
                trazo.EndCap = LineCap.Round;
                DibujarIcono(g, trazo, new RectangleF(22f, (Height - 20f) / 2f, 20f, 20f));
            }

            TextRenderer.DrawText(g, Text, Font, new Rectangle(54, 0, Width - 60, Height), tinta,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding |
                TextFormatFlags.EndEllipsis);

            if (Focused && ShowFocusCues)
            {
                ControlPaint.DrawFocusRectangle(g, new Rectangle(6, 4, Width - 12, Height - 8), tinta, fondo);
            }
        }

        private void DibujarIcono(Graphics g, Pen p, RectangleF r)
        {
            float x = r.Left, y = r.Top, w = r.Width, h = r.Height;
            switch (_icono)
            {
                case IconoNav.Inicio:
                    g.DrawPolygon(p, new[]
                    {
                        new PointF(x + 2, y + h * 0.5f), new PointF(x + w / 2, y + 2),
                        new PointF(x + w - 2, y + h * 0.5f), new PointF(x + w - 4, y + h * 0.5f),
                        new PointF(x + w - 4, y + h - 2), new PointF(x + 4, y + h - 2),
                        new PointF(x + 4, y + h * 0.5f)
                    });
                    break;
                case IconoNav.Reservas:
                    g.DrawRectangle(p, x + 2, y + 4, w - 4, h - 6);
                    g.DrawLine(p, x + 2, y + 9, x + w - 2, y + 9);
                    g.DrawLine(p, x + 6, y + 1, x + 6, y + 6);
                    g.DrawLine(p, x + w - 6, y + 1, x + w - 6, y + 6);
                    break;
                case IconoNav.Habitaciones:
                    g.DrawLine(p, x + 1, y + h - 4, x + 1, y + 4);
                    g.DrawLine(p, x + 1, y + h - 7, x + w - 1, y + h - 7);
                    g.DrawLine(p, x + w - 1, y + h - 7, x + w - 1, y + h - 4);
                    g.DrawRectangle(p, x + 4, y + 7, 6, 4);
                    g.DrawRectangle(p, x + 11, y + 7, 7, 4);
                    break;
                case IconoNav.Usuarios:
                    g.DrawEllipse(p, x + 6, y + 2, 8, 8);
                    g.DrawArc(p, x + 2, y + 11, 16, 14, 180f, 180f);
                    break;
                case IconoNav.Reportes:
                    g.DrawLine(p, x + 2, y + 2, x + 2, y + h - 2);
                    g.DrawLine(p, x + 2, y + h - 2, x + w - 1, y + h - 2);
                    g.DrawRectangle(p, x + 5, y + 10, 3, h - 12);
                    g.DrawRectangle(p, x + 10, y + 5, 3, h - 7);
                    g.DrawRectangle(p, x + 15, y + 8, 3, h - 10);
                    break;
                default:
                    g.DrawRectangle(p, x + 2, y + 2, 9, h - 4);
                    g.DrawLine(p, x + 8, y + h / 2, x + w - 1, y + h / 2);
                    g.DrawLine(p, x + w - 5, y + h / 2 - 4, x + w - 1, y + h / 2);
                    g.DrawLine(p, x + w - 5, y + h / 2 + 4, x + w - 1, y + h / 2);
                    break;
            }
        }
    }
}
