using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ReservasHotel.UI.Controles
{
    /// <summary>
    /// Variante visual del botón.
    /// </summary>
    public enum EstiloBoton
    {
        Primario,
        Secundario,
        Peligro
    }

    /// <summary>
    /// Botón plano de esquinas redondeadas. Implementa <see cref="IButtonControl"/>, así que
    /// puede actuar como botón Aceptar o Cancelar de un formulario.
    /// </summary>
    public class Boton : Control, IButtonControl
    {
        private const int RadioPorDefecto = Medidas.RadioBoton;

        private EstiloBoton _estilo = EstiloBoton.Primario;
        private Icono? _icono;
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
            Cursor = Cursors.Hand;
            Font = Tipografia.Boton;
            Size = new Size(120, 40);
            AccessibleRole = AccessibleRole.PushButton;
        }

        /// <summary>
        /// Variante: primario (azul claro con borde), secundario (blanco con borde) o
        /// de peligro (sin fondo, texto rojo).
        /// </summary>
        [DefaultValue(EstiloBoton.Primario)]
        public EstiloBoton Estilo
        {
            get { return _estilo; }
            set
            {
                if (_estilo == value)
                {
                    return;
                }

                _estilo = value;
                Invalidate();
            }
        }

        /// <summary>
        /// Compatibilidad: true equivale a <see cref="EstiloBoton.Primario"/>; false, a Secundario.
        /// </summary>
        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Primario
        {
            get { return _estilo == EstiloBoton.Primario; }
            set { Estilo = value ? EstiloBoton.Primario : EstiloBoton.Secundario; }
        }

        /// <summary>
        /// Icono opcional a la izquierda del texto.
        /// </summary>
        [DefaultValue(null)]
        public Icono? Icono
        {
            get { return _icono; }
            set
            {
                _icono = value;
                Invalidate();
            }
        }

        /// <summary>
        /// Radio de las esquinas, en píxeles a 96 ppp.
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

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            bool activo = Enabled;
            bool oprimido = activo && _presionado && _dentro;
            bool resaltado = activo && !oprimido && _dentro;
            Color fondoPadre = Trazados.FondoDe(this);

            Color relleno;
            Color texto;
            Color borde;

            switch (_estilo)
            {
                case EstiloBoton.Primario:
                    relleno = !activo ? Paleta.SuperficieMedia
                        : oprimido ? Paleta.SuperficieAlta
                        : resaltado ? Paleta.SuperficieVariante : Paleta.PrimarioContenedor;
                    borde = activo ? Paleta.ClariaAzul : Paleta.Borde;
                    texto = activo ? Paleta.TextoPrimarioContenedor : Paleta.Deshabilitado;
                    break;
                case EstiloBoton.Peligro:
                    relleno = activo && (resaltado || oprimido) ? Paleta.ErrorContenedor : fondoPadre;
                    borde = Color.Transparent;
                    texto = activo ? Paleta.Error : Paleta.Deshabilitado;
                    break;
                default:
                    relleno = !activo ? Paleta.Superficie
                        : oprimido ? Paleta.SuperficieMedia
                        : resaltado ? Paleta.SuperficieBaja : Paleta.Superficie;
                    borde = Paleta.Borde;
                    texto = activo ? Paleta.Texto : Paleta.Deshabilitado;
                    break;
            }

            Graphics g = e.Graphics;
            g.Clear(fondoPadre);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            RectangleF area = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);
            float radio = Dpi.Escalar(g, _radio);

            using (GraphicsPath figura = Trazados.Redondeado(area, radio))
            {
                using (SolidBrush pincel = new SolidBrush(relleno))
                {
                    g.FillPath(pincel, figura);
                }

                if (borde != Color.Transparent)
                {
                    using (Pen lapiz = new Pen(borde))
                    {
                        g.DrawPath(lapiz, figura);
                    }
                }
            }

            // Anillo de foco del teclado: solo cuando el botón lo tiene de verdad.
            if (activo && Focused && ShowFocusCues)
            {
                float margen = Dpi.Escalar(g, 2);
                RectangleF interior = RectangleF.Inflate(area, -margen, -margen);
                using (Pen anillo = new Pen(Color.FromArgb(170, Paleta.Primario), 1.5f * Dpi.Factor(g)))
                using (GraphicsPath figura = Trazados.Redondeado(interior, Math.Max(1f, radio - margen)))
                {
                    g.DrawPath(anillo, figura);
                }
            }
            else if (activo && _predeterminado && _estilo == EstiloBoton.Primario)
            {
                float margen = Dpi.Escalar(g, 2);
                RectangleF interior = RectangleF.Inflate(area, -margen, -margen);
                using (Pen anillo = new Pen(Color.FromArgb(70, Paleta.Primario)))
                using (GraphicsPath figura = Trazados.Redondeado(interior, Math.Max(1f, radio - margen)))
                {
                    g.DrawPath(anillo, figura);
                }
            }

            DibujarContenido(g, texto);
        }

        private void DibujarContenido(Graphics g, Color texto)
        {
            const TextFormatFlags formato = TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine |
                TextFormatFlags.NoPadding | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis;

            string rotulo = Text ?? string.Empty;
            int lado = Dpi.Escalar(g, 18);
            int separacion = Dpi.Escalar(g, Medidas.Espacio2);
            int margen = Dpi.Escalar(g, 12);

            Size medida = TextRenderer.MeasureText(g, rotulo, Font, new Size(int.MaxValue, int.MaxValue),
                TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);

            bool conIcono = _icono.HasValue;
            int anchoIcono = conIcono ? lado + (rotulo.Length > 0 ? separacion : 0) : 0;
            int disponible = Math.Max(1, Width - margen * 2);
            int anchoTexto = Math.Min(medida.Width, Math.Max(1, disponible - anchoIcono));
            int total = anchoIcono + anchoTexto;
            int x = Math.Max(margen, (Width - total) / 2);

            if (conIcono)
            {
                RectangleF cajaIcono = new RectangleF(x, (Height - lado) / 2f, lado, lado);
                Iconos.Dibujar(g, _icono.Value, cajaIcono, texto);
                x += anchoIcono;
            }

            if (rotulo.Length > 0)
            {
                TextRenderer.DrawText(g, rotulo, Font, new Rectangle(x, 0, anchoTexto, Height), texto, formato);
            }
        }
    }
}
