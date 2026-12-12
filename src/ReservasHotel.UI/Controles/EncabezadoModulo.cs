using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace ReservasHotel.UI.Controles
{
    /// <summary>
    /// Encabezado de cada módulo: título, subtítulo y un contenedor de botones a la derecha.
    /// </summary>
    public class EncabezadoModulo : Panel
    {
        private readonly FlowLayoutPanel _acciones;
        private string _titulo = "Módulo";
        private string _subtitulo = string.Empty;

        public EncabezadoModulo()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            Dock = DockStyle.Top;
            Height = 84;
            BackColor = Paleta.FondoContenido;
            Padding = new Padding(24, 0, 24, 0);

            _acciones = new FlowLayoutPanel();
            _acciones.Dock = DockStyle.Right;
            _acciones.AutoSize = true;
            _acciones.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            _acciones.FlowDirection = FlowDirection.LeftToRight;
            _acciones.WrapContents = false;
            _acciones.BackColor = Paleta.FondoContenido;
            _acciones.Padding = new Padding(0, 22, 0, 0);
            Controls.Add(_acciones);
        }

        /// <summary>
        /// Contenedor derecho donde se agregan los botones de acción.
        /// </summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public FlowLayoutPanel Acciones
        {
            get { return _acciones; }
        }

        [DefaultValue("Módulo")]
        public string Titulo
        {
            get { return _titulo; }
            set { _titulo = value ?? string.Empty; Invalidate(); }
        }

        [DefaultValue("")]
        public string Subtitulo
        {
            get { return _subtitulo; }
            set { _subtitulo = value ?? string.Empty; Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            const TextFormatFlags formato = TextFormatFlags.NoPadding | TextFormatFlags.SingleLine |
                TextFormatFlags.EndEllipsis | TextFormatFlags.Left;

            int margen = Dpi.Escalar(g, 24);
            int ancho = Math.Max(100, Width - _acciones.Width - Dpi.Escalar(g, 60));

            // Los rectángulos se derivan del alto real de cada fuente para respetar
            // el escalado de Windows (125 %, 150 %, etc.).
            int yTitulo = Dpi.Escalar(g, 14);
            int altoTitulo = (int)Math.Ceiling(Tipografia.Titulo.GetHeight(g)) + Dpi.Escalar(g, 2);
            int ySub = yTitulo + altoTitulo;
            int altoSub = (int)Math.Ceiling(Tipografia.Subtitulo.GetHeight(g)) + Dpi.Escalar(g, 2);

            TextRenderer.DrawText(g, _titulo, Tipografia.Titulo,
                new Rectangle(margen, yTitulo, ancho, altoTitulo), Paleta.TextoTitulo, formato);

            if (_subtitulo.Length > 0)
            {
                TextRenderer.DrawText(g, _subtitulo, Tipografia.Subtitulo,
                    new Rectangle(margen, ySub, ancho, altoSub), Paleta.TextoSecundario, formato);
            }

            using (Pen separador = new Pen(Paleta.GrisSeparador))
            {
                g.DrawLine(separador, margen, Height - 1, Width - margen, Height - 1);
            }
        }
    }
}
