using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ReservasHotel.UI.Controles
{
    /// <summary>
    /// Campo de texto de borde redondeado. Aloja un TextBox real, de modo que la edición,
    /// el cursor, el portapapeles y la accesibilidad siguen siendo los de Windows.
    /// </summary>
    public class CampoTexto : Panel
    {
        private const int MargenInterno = 8;
        private const float RadioBorde = 8f;
        private readonly TextBox _interno;
        private bool _conError;

        public CampoTexto()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw | ControlStyles.UserPaint,
                true);
            BackColor = Color.White;
            Cursor = Cursors.IBeam;
            TabStop = false;
            Size = new Size(240, 38);

            _interno = new TextBox();
            _interno.BorderStyle = BorderStyle.None;
            _interno.BackColor = Color.White;
            _interno.Font = Tipografia.Entrada;
            _interno.GotFocus += AlCambiarFoco;
            _interno.LostFocus += AlCambiarFoco;
            _interno.TextChanged += AlCambiarTexto;
            Controls.Add(_interno);
        }

        /// <summary>
        /// TextBox real que recibe la escritura.
        /// </summary>
        protected TextBox Interno
        {
            get { return _interno; }
        }

        /// <summary>
        /// Tipografía del texto escrito en el campo.
        /// </summary>
        public override Font Font
        {
            get { return _interno == null ? base.Font : _interno.Font; }
            set
            {
                base.Font = value;
                if (_interno != null)
                {
                    _interno.Font = value;
                    UbicarInterno();
                }
            }
        }

        /// <summary>
        /// Texto escrito en el campo.
        /// </summary>
        [DefaultValue("")]
        public string Texto
        {
            get { return _interno.Text; }
            set { _interno.Text = value ?? string.Empty; }
        }

        /// <summary>
        /// Se produce cuando cambia el texto escrito.
        /// </summary>
        public event EventHandler TextoCambiado;

        [DefaultValue(32767)]
        public int MaxLength
        {
            get { return _interno.MaxLength; }
            set { _interno.MaxLength = value; }
        }

        /// <summary>
        /// true si el cursor de escritura está en este campo.
        /// </summary>
        public bool TieneFoco
        {
            get { return _interno.Focused; }
        }

        public void SeleccionarTodo()
        {
            _interno.SelectAll();
        }

        /// <summary>
        /// Lleva el cursor al campo sin seleccionar el contenido.
        /// </summary>
        public void Enfocar()
        {
            _interno.Focus();
        }

        /// <summary>
        /// Lleva el cursor al campo y selecciona todo su contenido.
        /// </summary>
        public void EnfocarYSeleccionar()
        {
            _interno.Focus();
            _interno.SelectAll();
        }

        /// <summary>
        /// Marca el campo como inválido: borde en rojo y mensaje en el ErrorProvider.
        /// </summary>
        public void MostrarError(ErrorProvider proveedor, string mensaje)
        {
            _conError = true;
            Invalidate();
            if (proveedor != null)
            {
                proveedor.SetError(_interno, mensaje ?? string.Empty);
            }
        }

        /// <summary>
        /// Quita la marca de error del campo.
        /// </summary>
        public void LimpiarError(ErrorProvider proveedor)
        {
            if (!_conError)
            {
                return;
            }

            _conError = false;
            Invalidate();
            if (proveedor != null)
            {
                proveedor.SetError(_interno, string.Empty);
            }
        }

        protected override void OnLayout(LayoutEventArgs levent)
        {
            base.OnLayout(levent);
            UbicarInterno();
        }

        protected override void OnCreateControl()
        {
            base.OnCreateControl();
            UbicarInterno();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left)
            {
                _interno.Focus();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Color borde = _conError ? Paleta.Obligatorio : _interno.Focused ? Paleta.Foco : Paleta.Borde;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            RectangleF area = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);

            using (GraphicsPath figura = Trazados.Redondeado(area, RadioBorde))
            {
                using (SolidBrush pincel = new SolidBrush(Color.White))
                {
                    g.FillPath(pincel, figura);
                }

                using (Pen lapiz = new Pen(borde))
                {
                    g.DrawPath(lapiz, figura);
                }
            }
        }

        /// <summary>
        /// Ancho disponible para el texto; las subclases lo reducen si agregan controles.
        /// </summary>
        protected virtual int AnchoInterno
        {
            get { return Width - MargenInterno * 2; }
        }

        /// <summary>
        /// Punto de extensión para que las subclases ubiquen sus propios controles
        /// antes de que se calcule el área del texto.
        /// </summary>
        protected virtual void UbicarExtras()
        {
        }

        protected void UbicarInterno()
        {
            if (_interno == null)
            {
                return;
            }

            UbicarExtras();

            int alto = _interno.PreferredHeight;
            _interno.Bounds = new Rectangle(
                MargenInterno,
                Math.Max(0, (Height - alto) / 2),
                Math.Max(1, AnchoInterno),
                alto);
        }

        private void AlCambiarFoco(object sender, EventArgs e)
        {
            Invalidate();
        }

        private void AlCambiarTexto(object sender, EventArgs e)
        {
            EventHandler controlador = TextoCambiado;
            if (controlador != null)
            {
                controlador(this, e);
            }
        }
    }
}
