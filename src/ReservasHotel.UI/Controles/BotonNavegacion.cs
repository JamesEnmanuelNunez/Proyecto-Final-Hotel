using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ReservasHotel.UI.Controles
{
    /// <summary>
    /// Botón de la barra lateral: icono dibujado, texto y estado activo con fondo azul suave.
    /// </summary>
    public class BotonNavegacion : Control
    {
        private bool _activo;
        private bool _dentro;
        private Icono _icono = Icono.Inicio;

        public BotonNavegacion()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw | ControlStyles.UserPaint | ControlStyles.Selectable, true);
            ForeColor = Paleta.TextoSecundario;
            Font = Tipografia.Etiqueta;
            Cursor = Cursors.Hand;
            Size = new Size(200, 40);
            AccessibleRole = AccessibleRole.PushButton;
        }

        [DefaultValue(false)]
        public bool Activo
        {
            get { return _activo; }
            set { _activo = value; Invalidate(); }
        }

        [DefaultValue(Icono.Inicio)]
        public Icono Icono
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
            g.Clear(Trazados.FondoDe(this));
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color fondo = _activo ? Paleta.SuperficieVariante : (_dentro ? Paleta.SuperficieBaja : Color.Transparent);
            Color tinta = _activo || _dentro ? Paleta.Texto : ForeColor;
            RectangleF area = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);

            if (fondo != Color.Transparent)
            {
                using (GraphicsPath forma = Trazados.Redondeado(area, Dpi.Escalar(g, 10)))
                {
                    using (SolidBrush pincel = new SolidBrush(fondo))
                    {
                        g.FillPath(pincel, forma);
                    }

                    if (_activo)
                    {
                        using (Pen borde = new Pen(Paleta.Borde))
                        {
                            g.DrawPath(borde, forma);
                        }
                    }
                }
            }

            int margen = Dpi.Escalar(g, Medidas.Espacio3);
            int lado = Dpi.Escalar(g, 20);
            int separacion = Dpi.Escalar(g, Medidas.Espacio2);

            Iconos.Dibujar(g, _icono, new RectangleF(margen, (Height - lado) / 2f, lado, lado), tinta, _activo);

            int xTexto = margen + lado + separacion;
            TextRenderer.DrawText(g, Text, Font, new Rectangle(xTexto, 0, Math.Max(1, Width - xTexto - margen), Height), tinta,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding |
                TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);

            if (Focused && ShowFocusCues)
            {
                int dentro = Dpi.Escalar(g, 3);
                ControlPaint.DrawFocusRectangle(g,
                    new Rectangle(dentro, dentro, Width - dentro * 2, Height - dentro * 2), tinta, Color.Transparent);
            }
        }
    }
}
