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

            RectangleF barra = new RectangleF(0f, 14f, 4f, Height - 28f);
            using (GraphicsPath forma = Trazados.Redondeado(barra, 2f))
            using (SolidBrush pincel = new SolidBrush(_colorAcento))
            {
                g.FillPath(pincel, forma);
            }

            const TextFormatFlags formato = TextFormatFlags.NoPadding | TextFormatFlags.SingleLine |
                TextFormatFlags.EndEllipsis | TextFormatFlags.Left;

            TextRenderer.DrawText(g, _titulo, Tipografia.Etiqueta,
                new Rectangle(18, 12, Width - 28, 20), Paleta.TextoSecundario, formato);
            TextRenderer.DrawText(g, _valor, Tipografia.Titulo,
                new Rectangle(18, 34, Width - 28, 34), Paleta.TextoTitulo, formato);

            if (_nota.Length > 0)
            {
                TextRenderer.DrawText(g, _nota, Tipografia.Micro,
                    new Rectangle(18, Height - 26, Width - 28, 18), Paleta.TextoSecundario, formato);
            }
        }
    }
}
