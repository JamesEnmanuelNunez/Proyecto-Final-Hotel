using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ReservasHotel.UI.Controles
{
    /// <summary>
    /// Botón plano de esquinas redondeadas. Implementa <see cref="IButtonControl"/>, así que
    /// puede actuar como botón Aceptar o Cancelar de un formulario.
    /// </summary>
    public class Boton : Control, IButtonControl
    {
        private const int RadioPorDefecto = 7;

        private bool _primario = true;
        private bool _dentro;
        private bool _presionado;
        private bool _predeterminado;
        private int _radio = RadioPorDefecto;
        private DialogResult _dialogResult = DialogResult.None;

        public Boton()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw | ControlStyles.UserPaint | ControlStyles.Selectable |
                ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.White;
            Cursor = Cursors.Hand;
            Font = Tipografia.Boton;
            Size = new Size(120, 38);
            AccessibleRole = AccessibleRole.PushButton;
        }

        /// <summary>
        /// true para el botón principal (turquesa); false para el secundario (blanco con borde).
        /// </summary>
        [DefaultValue(true)]
        public bool Primario
        {
            get { return _primario; }
            set
            {
                if (_primario == value)
                {
                    return;
                }

                _primario = value;
                Invalidate();
            }
        }

        /// <summary>
        /// Radio de las esquinas, en píxeles.
        /// </summary>
        [DefaultValue(RadioPorDefecto)]
        public int Radio
        {
            get { return _radio; }
            set
            {
                _radio = Math.Max(0, value);
                Invalidate();
            }
        }

        [DefaultValue(DialogResult.None)]
        public DialogResult DialogResult
        {
            get { return _dialogResult; }
            set { _dialogResult = value; }
        }

        public void NotifyDefault(bool valor)
        {
            if (_predeterminado != valor)
            {
                _predeterminado = valor;
                Invalidate();
            }
        }

        public void PerformClick()
        {
            if (CanSelect)
            {
                OnClick(EventArgs.Empty);
            }
        }

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);

            // Igual que Button: después de los manejadores, cierra el formulario modal
            // con el resultado indicado.
            Form formulario = FindForm();
            if (formulario != null && formulario.DialogResult == DialogResult.None &&
                _dialogResult != DialogResult.None)
            {
                formulario.DialogResult = _dialogResult;
            }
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

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left)
            {
                _presionado = true;
                Focus();
                Invalidate();
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (e.Button == MouseButtons.Left && _presionado)
            {
                _presionado = false;
                Invalidate();
            }
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Space && !_presionado)
            {
                _presionado = true;
                Invalidate();
            }
        }

        protected override void OnKeyUp(KeyEventArgs e)
        {
            base.OnKeyUp(e);
            if (e.KeyCode == Keys.Space && _presionado)
            {
                _presionado = false;
                Invalidate();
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
            _presionado = false;
            Invalidate();
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            _presionado = false;
            Cursor = Enabled ? Cursors.Hand : Cursors.Default;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            bool activo = Enabled;
            bool oprimido = activo && _presionado && _dentro;
            bool resaltado = activo && !oprimido && _dentro;

            Color relleno;
            Color texto;
            Color borde;

            if (!activo)
            {
                relleno = _primario ? Paleta.TurquesaSuave : Color.White;
                texto = _primario ? Color.White : Paleta.TextoDeshabilitado;
                borde = _primario ? Paleta.TurquesaSuave : Paleta.BordeSuave;
            }
            else if (_primario)
            {
                relleno = oprimido
                    ? ControlPaint.Dark(Paleta.Turquesa, 0.2f)
                    : resaltado ? ControlPaint.Light(Paleta.Turquesa, 0.15f) : Paleta.Turquesa;
                texto = Color.White;
                borde = relleno;
            }
            else
            {
                relleno = Color.White;
                texto = Paleta.TextoEtiqueta;
                borde = oprimido ? Paleta.BordeFuerte : Paleta.Borde;
            }

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            RectangleF area = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);

            using (GraphicsPath figura = Trazados.Redondeado(area, _radio))
            {
                using (SolidBrush pincel = new SolidBrush(relleno))
                {
                    g.FillPath(pincel, figura);
                }

                using (Pen lapiz = new Pen(borde))
                {
                    g.DrawPath(lapiz, figura);
                }
            }

            // Anillo interior: marcado cuando el botón tiene el foco del teclado,
            // muy tenue cuando solo es el botón predeterminado del formulario.
            if (activo && (Focused || _predeterminado))
            {
                bool conFoco = Focused && ShowFocusCues;
                Color colorAnillo = _primario ? Color.White : Paleta.AzulEnlace;
                RectangleF interior = new RectangleF(3.5f, 3.5f, Width - 7f, Height - 7f);

                using (Pen anillo = new Pen(Color.FromArgb(conFoco ? 235 : 80, colorAnillo)))
                using (GraphicsPath figura = Trazados.Redondeado(interior, _radio - 3))
                {
                    g.DrawPath(anillo, figura);
                }
            }

            TextRenderer.DrawText(g, Text, Font, ClientRectangle, texto,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
        }
    }
}
