using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ReservasHotel.UI.Controles
{
    /// <summary>
    /// Pastel del icono de un indicador.
    /// </summary>
    public enum TonoPastel
    {
        Menta,
        Cielo,
        Ambar,
        Rosa
    }

    /// <summary>
    /// Tarjeta de indicador (KPI): título y caja de icono pastel arriba, valor grande y nota abajo.
    /// </summary>
    public class TarjetaIndicador : PanelRedondeado
    {
        private string _titulo = "Indicador";
        private string _valor = "0";
        private string _nota = string.Empty;
        private Icono _icono = Icono.Inicio;
        private TonoPastel _tono = TonoPastel.Menta;

        public TarjetaIndicador()
        {
            Radio = Medidas.RadioKpi;
            Size = new Size(200, 120);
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

        [DefaultValue(Icono.Inicio)]
        public Icono Icono
        {
            get { return _icono; }
            set { _icono = value; Invalidate(); }
        }

        [DefaultValue(TonoPastel.Menta)]
        public TonoPastel Tono
        {
            get { return _tono; }
            set { _tono = value; Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            const TextFormatFlags formato = TextFormatFlags.NoPadding | TextFormatFlags.SingleLine |
                TextFormatFlags.EndEllipsis | TextFormatFlags.Left;

            // Los altos se calculan con la fuente real para que el texto nunca quede
            // recortado cuando la pantalla está al 125 %, 150 %, etc.
            int margen = Dpi.Escalar(g, Medidas.Espacio3);
            int caja = Dpi.Escalar(g, 32);
            int separacion = Dpi.Escalar(g, Medidas.Espacio2);
            int ancho = Math.Max(1, Width - margen * 2);

            Color pastel, tintaPastel;
            ColoresDelTono(out pastel, out tintaPastel);

            RectangleF cajaIcono = new RectangleF(Width - margen - caja, margen, caja, caja);
            using (GraphicsPath forma = Trazados.Redondeado(cajaIcono, Dpi.Escalar(g, Medidas.RadioEntrada)))
            {
                using (SolidBrush relleno = new SolidBrush(pastel))
                {
                    g.FillPath(relleno, forma);
                }

                using (Pen borde = new Pen(Paleta.Borde))
                {
                    g.DrawPath(borde, forma);
                }
            }

            float lado = Dpi.Escalar(g, 18);
            Iconos.Dibujar(g, _icono, new RectangleF(
                cajaIcono.Left + (caja - lado) / 2f, cajaIcono.Top + (caja - lado) / 2f, lado, lado), tintaPastel);

            int altoTitulo = (int)Math.Ceiling(Tipografia.Etiqueta.GetHeight(g)) + Dpi.Escalar(g, 2);
            int yTitulo = margen + (caja - altoTitulo) / 2;
            TextRenderer.DrawText(g, _titulo, Tipografia.Etiqueta,
                new Rectangle(margen, yTitulo, Math.Max(1, ancho - caja - separacion), altoTitulo),
                Paleta.TextoSecundario, formato);

            int altoNota = (int)Math.Ceiling(Tipografia.TextoPequeno.GetHeight(g)) + Dpi.Escalar(g, 2);
            int altoValor = (int)Math.Ceiling(Tipografia.KpiValor.GetHeight(g)) + Dpi.Escalar(g, 4);
            int yNota = Height - margen - altoNota;
            int yValor = yNota - altoValor;

            TextRenderer.DrawText(g, _valor, Tipografia.KpiValor,
                new Rectangle(margen, yValor, ancho, altoValor), Paleta.Texto, formato);

            if (_nota.Length > 0)
            {
                TextRenderer.DrawText(g, _nota, Tipografia.TextoPequeno,
                    new Rectangle(margen, yNota, ancho, altoNota), Paleta.TextoSecundario, formato);
            }
        }

        private void ColoresDelTono(out Color pastel, out Color tinta)
        {
            switch (_tono)
            {
                case TonoPastel.Cielo:
                    pastel = Paleta.PastelCielo;
                    tinta = Paleta.TextoPastelCielo;
                    break;
                case TonoPastel.Ambar:
                    pastel = Paleta.PastelAmbar;
                    tinta = Paleta.TextoPastelAmbar;
                    break;
                case TonoPastel.Rosa:
                    pastel = Paleta.PastelRosa;
                    tinta = Paleta.TextoPastelRosa;
                    break;
                default:
                    pastel = Paleta.PastelMenta;
                    tinta = Paleta.TextoPastelMenta;
                    break;
            }
        }
    }
}
