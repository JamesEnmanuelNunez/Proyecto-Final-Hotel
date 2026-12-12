using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ReservasHotel.UI.Controles
{
    /// <summary>
    /// Tarjeta de indicador: título, valor grande, nota opcional y barra de acento a la izquierda.
    /// </summary>
    public class TarjetaIndicador : PanelRedondeado
    {
        private string _titulo = "Indicador";
        private string _valor = "0";
        private string _nota = string.Empty;
        private Color _colorAcento = Paleta.Turquesa;

        public TarjetaIndicador()
        {
            Radio = 10;
            ColorBorde = Paleta.BordeSuave;
            BackColor = Paleta.FondoContenido;
            Size = new Size(200, 96);
            TabStop = false;
        }

        [DefaultValue("Indicador")]
        public string Titulo
        {
            get { return _titulo; }
            set { _titulo = value ?? string.Empty; Invalidate(); }
        }

        [DefaultValue("0")]
        public string Valor
        {
            get { return _valor; }
            set { _valor = value ?? string.Empty; Invalidate(); }
        }

        [DefaultValue("")]
        public string Nota
        {
            get { return _nota; }
            set { _nota = value ?? string.Empty; Invalidate(); }
        }

        public Color ColorAcento
        {
            get { return _colorAcento; }
            set { _colorAcento = value; Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            float escala = Dpi.Factor(g);
            RectangleF barra = new RectangleF(0f, 14f * escala, 4f * escala,
                Height - 28f * escala);
            using (GraphicsPath forma = Trazados.Redondeado(barra, 2f * escala))
            using (SolidBrush pincel = new SolidBrush(_colorAcento))
            {
                g.FillPath(pincel, forma);
            }

            const TextFormatFlags formato = TextFormatFlags.NoPadding | TextFormatFlags.SingleLine |
                TextFormatFlags.EndEllipsis | TextFormatFlags.Left;

            // Los altos se calculan con la fuente real para que el texto nunca quede
            // recortado cuando la pantalla está al 125 %, 150 %, etc.
            int margenIzq = Dpi.Escalar(g, 18);
            int ancho = Math.Max(1, Width - margenIzq - Dpi.Escalar(g, 10));
            int yTitulo = Dpi.Escalar(g, 10);
            int altoTitulo = (int)Math.Ceiling(Tipografia.Etiqueta.GetHeight(g)) + Dpi.Escalar(g, 2);
            int yValor = yTitulo + altoTitulo + Dpi.Escalar(g, 2);
            int altoValor = (int)Math.Ceiling(Tipografia.Titulo.GetHeight(g)) + Dpi.Escalar(g, 4);
            int altoNota = (int)Math.Ceiling(Tipografia.Micro.GetHeight(g)) + Dpi.Escalar(g, 2);
            int yNota = Height - altoNota - Dpi.Escalar(g, 8);

            TextRenderer.DrawText(g, _titulo, Tipografia.Etiqueta,
                new Rectangle(margenIzq, yTitulo, ancho, altoTitulo),
                Paleta.TextoSecundario, formato);
            TextRenderer.DrawText(g, _valor, Tipografia.Titulo,
                new Rectangle(margenIzq, yValor, ancho, altoValor),
                Paleta.TextoTitulo, formato);

            if (_nota.Length > 0)
            {
                TextRenderer.DrawText(g, _nota, Tipografia.Micro,
                    new Rectangle(margenIzq, yNota, ancho, altoNota),
                    Paleta.TextoSecundario, formato);
            }
        }
    }
}
