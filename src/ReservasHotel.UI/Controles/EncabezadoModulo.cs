using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ReservasHotel.UI.Controles
{
    /// <summary>
    /// Encabezado de cada módulo: una tarjeta con título, subtítulo y un contenedor de
    /// botones a la derecha. La tarjeta respeta el margen de página de 24 px.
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
            Height = 116;
            BackColor = Paleta.Fondo;

            // El padding deja fuera el margen de página (arriba y a los lados) y reserva
            // dentro de la tarjeta el aire de 24 px a la derecha y 16 px arriba y abajo.
            Padding = new Padding(24, 40, 48, 16);

            _acciones = new FlowLayoutPanel();
            _acciones.Dock = DockStyle.Right;
            _acciones.AutoSize = true;
            _acciones.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            _acciones.FlowDirection = FlowDirection.LeftToRight;
            _acciones.WrapContents = false;
            _acciones.BackColor = Paleta.Superficie;
            _acciones.Padding = new Padding(0, 10, 0, 0);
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
            g.SmoothingMode = SmoothingMode.AntiAlias;
            const TextFormatFlags formato = TextFormatFlags.NoPadding | TextFormatFlags.SingleLine |
                TextFormatFlags.EndEllipsis | TextFormatFlags.Left;

            // Tarjeta: desde el margen de página hasta el borde inferior del control.
            int margen = Dpi.Escalar(g, Medidas.MargenPagina);
            RectangleF tarjeta = new RectangleF(margen + 0.5f, margen + 0.5f,
                Width - margen * 2 - 1f, Height - margen - 1f);
            using (GraphicsPath forma = Trazados.Redondeado(tarjeta, Dpi.Escalar(g, Medidas.RadioTarjeta)))
            {
                using (SolidBrush relleno = new SolidBrush(Paleta.Superficie))
                {
                    g.FillPath(relleno, forma);
                }

                using (Pen borde = new Pen(Paleta.Borde))
                {
                    g.DrawPath(borde, forma);
                }
            }

            // Los rectángulos se derivan del alto real de cada fuente para respetar
            // el escalado de Windows (125 %, 150 %, etc.).
            int xTexto = margen + Dpi.Escalar(g, 24);
            int ancho = Math.Max(100, Width - _acciones.Width - xTexto - Dpi.Escalar(g, 72));
            int altoTitulo = (int)Math.Ceiling(Tipografia.Titulo.GetHeight(g)) + Dpi.Escalar(g, 2);
            int altoSub = (int)Math.Ceiling(Tipografia.Texto.GetHeight(g)) + Dpi.Escalar(g, 2);
            int bloque = _subtitulo.Length > 0 ? altoTitulo + altoSub : altoTitulo;
            int yTitulo = margen + (int)((tarjeta.Height - bloque) / 2f);

            TextRenderer.DrawText(g, _titulo, Tipografia.Titulo,
                new Rectangle(xTexto, yTitulo, ancho, altoTitulo), Paleta.Texto, formato);

            if (_subtitulo.Length > 0)
            {
                TextRenderer.DrawText(g, _subtitulo, Tipografia.Texto,
                    new Rectangle(xTexto, yTitulo + altoTitulo, ancho, altoSub), Paleta.TextoSecundario, formato);
            }
        }
    }
}
