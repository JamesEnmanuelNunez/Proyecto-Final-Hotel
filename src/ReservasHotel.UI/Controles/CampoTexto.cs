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
        private const int MargenInterno = 12;
        private readonly TextBox _interno;
        private readonly Label _marcador;
        private bool _conError;

        public CampoTexto()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw | ControlStyles.UserPaint,
                true);
            BackColor = Paleta.SuperficieBaja;
            Cursor = Cursors.IBeam;
            TabStop = false;
            Size = new Size(240, 40);

            _interno = new TextBox();
            _interno.BorderStyle = BorderStyle.None;
            _interno.BackColor = Paleta.SuperficieBaja;
            _interno.ForeColor = Paleta.Texto;
            _interno.Font = Tipografia.Entrada;
            _interno.GotFocus += AlCambiarFoco;
            _interno.LostFocus += AlCambiarFoco;
            _interno.TextChanged += AlCambiarTexto;
            Controls.Add(_interno);

            // Texto de ayuda: una etiqueta sobre el TextBox que desaparece al escribir.
            _marcador = new Label();
            _marcador.AutoSize = false;
            _marcador.BackColor = Paleta.SuperficieBaja;
            _marcador.ForeColor = Paleta.TextoSecundario;
            _marcador.Font = Tipografia.Entrada;
            _marcador.TextAlign = ContentAlignment.MiddleLeft;
            _marcador.UseMnemonic = false;
            _marcador.Visible = false;
            _marcador.Click += delegate { _interno.Focus(); };
            Controls.Add(_marcador);
            _marcador.BringToFront();
        }

        /// <summary>
        /// Texto de ayuda que se muestra mientras el campo está vacío.
        /// </summary>
        [DefaultValue("")]
        public string Placeholder
        {
            get { return _marcador.Text; }
            set
            {
                _marcador.Text = value ?? string.Empty;
                ActualizarMarcador();
            }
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
                if (_interno != null && _marcador != null)
                {
                    _interno.Font = value;
                    _marcador.Font = value;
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

            bool conFoco = _interno.Focused;
            Color borde = _conError ? Paleta.Error : conFoco ? Paleta.Primario : Paleta.Borde;
            float grosor = _conError || conFoco ? 1.5f * Dpi.Factor(e.Graphics) : 1f;
            Graphics g = e.Graphics;
            g.Clear(Trazados.FondoDe(this));
            g.SmoothingMode = SmoothingMode.AntiAlias;

            RectangleF campo = AreaCampo;
            RectangleF area = new RectangleF(campo.Left + 0.5f, campo.Top + 0.5f, campo.Width - 1f, campo.Height - 1f);

            using (GraphicsPath figura = Trazados.Redondeado(area, Dpi.Escalar(g, Medidas.RadioEntrada)))
            {
                using (SolidBrush pincel = new SolidBrush(Paleta.SuperficieBaja))
                {
                    g.FillPath(pincel, figura);
                }

                using (Pen lapiz = new Pen(borde, grosor))
                {
                    g.DrawPath(lapiz, figura);
                }
            }
        }

        /// <summary>
        /// Rectángulo que ocupa el campo; las subclases lo reducen si dejan espacio a otros controles.
        /// </summary>
        protected virtual RectangleF AreaCampo
        {
            get { return new RectangleF(0f, 0f, Width, Height); }
        }

        /// <summary>
        /// Ancho disponible para el texto; las subclases lo reducen si agregan controles.
        /// </summary>
        protected virtual int AnchoInterno
        {
            get { return (int)AreaCampo.Width - Dpi.Escalar(this, MargenInterno) * 2; }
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
            if (_interno == null || _marcador == null)
            {
                return;
            }

            UbicarExtras();

            int alto = _interno.PreferredHeight;
            _interno.Bounds = new Rectangle(
                Dpi.Escalar(this, MargenInterno),
                Math.Max(0, (Height - alto) / 2),
                Math.Max(1, AnchoInterno),
                alto);
            _marcador.Bounds = _interno.Bounds;
        }

        private void ActualizarMarcador()
        {
            _marcador.Visible = _marcador.Text.Length > 0 && _interno.TextLength == 0;
        }

        private void AlCambiarFoco(object sender, EventArgs e)
        {
            Invalidate();
        }

        private void AlCambiarTexto(object sender, EventArgs e)
        {
            ActualizarMarcador();
            EventHandler controlador = TextoCambiado;
            if (controlador != null)
            {
                controlador(this, e);
            }
        }
    }
}
