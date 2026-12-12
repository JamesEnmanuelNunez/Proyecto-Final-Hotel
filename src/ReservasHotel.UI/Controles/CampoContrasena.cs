using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace ReservasHotel.UI.Controles
{
    /// <summary>
    /// Campo de contraseña: oculta el texto con el carácter del sistema e incluye un
    /// botón "Ver" para mostrarlo u ocultarlo.
    /// </summary>
    public sealed class CampoContrasena : CampoTexto
    {
        private const int SeparacionAlternador = 8;
        private readonly Boton _alternador;

        public CampoContrasena()
        {
            Interno.UseSystemPasswordChar = true;

            _alternador = new Boton();
            _alternador.Font = Tipografia.Boton;
            _alternador.Name = "verButton";
            _alternador.Estilo = EstiloBoton.Secundario;
            _alternador.TabIndex = 1;
            _alternador.Text = "Ver";
            _alternador.AccessibleName = "Mostrar u ocultar la contraseña";
            _alternador.Click += AlAlternar;
            Controls.Add(_alternador);
            UbicarInterno();
        }

        /// <summary>
        /// Indica si se muestra el botón "Ver".
        /// </summary>
        [DefaultValue(true)]
        public bool MostrarAlternador
        {
            get { return _alternador.Visible; }
            set
            {
                _alternador.Visible = value;
                UbicarInterno();
            }
        }

        /// <summary>
        /// El botón "Ver" queda a la derecha, fuera del campo, como en la referencia.
        /// </summary>
        protected override RectangleF AreaCampo
        {
            get
            {
                if (_alternador == null || !_alternador.Visible)
                {
                    return base.AreaCampo;
                }

                float ancho = Width - _alternador.Width - Dpi.Escalar(this, SeparacionAlternador);
                return new RectangleF(0f, 0f, Math.Max(1f, ancho), Height);
            }
        }

        protected override void UbicarExtras()
        {
            if (_alternador == null)
            {
                return;
            }

            int ancho = TextRenderer.MeasureText(_alternador.Text, _alternador.Font,
                new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding).Width + Dpi.Escalar(this, 32);
            _alternador.Bounds = new Rectangle(Width - ancho, 0, ancho, Height);
            Invalidate();
        }

        private void AlAlternar(object sender, EventArgs e)
        {
            bool mostrar = Interno.UseSystemPasswordChar;
            Interno.UseSystemPasswordChar = !mostrar;
            _alternador.Text = mostrar ? "Ocultar" : "Ver";
            UbicarInterno();

            // El usuario casi siempre sigue escribiendo: se devuelve el cursor al campo.
            DevolverFocoAlCampo();
        }

        private void DevolverFocoAlCampo()
        {
            Interno.Focus();
            Interno.SelectionStart = Interno.TextLength;
            Interno.SelectionLength = 0;
        }
    }
}
