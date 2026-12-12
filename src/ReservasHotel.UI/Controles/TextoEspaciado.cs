using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Text;
using System.Windows.Forms;

namespace ReservasHotel.UI.Controles
{
    /// <summary>
    /// Texto centrado con espaciado adicional entre caracteres, para el nombre de la marca.
    /// </summary>
    public sealed class TextoEspaciado : Control
    {
        private const string Sonda = "|";
        private float _espaciado = 2.5f;

        public TextoEspaciado()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            BackColor = Paleta.AzulNoche;
            ForeColor = Color.White;
            Font = Tipografia.Marca;
            Size = new Size(435, 40);
            TabStop = false;
            AccessibleRole = AccessibleRole.StaticText;
        }

        /// <summary>
        /// Separación adicional entre caracteres, en píxeles.
        /// </summary>
        [DefaultValue(2.5f)]
        public float Espaciado
        {
            get { return _espaciado; }
            set
            {
                _espaciado = Math.Max(0f, value);
                Invalidate();
            }
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            string texto = Text ?? string.Empty;
            if (texto.Length == 0)
            {
                return;
            }

            Graphics g = e.Graphics;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            // GDI+ tipográfico mide el avance real de cada carácter, incluidos los
            // espacios; TextRenderer agrega relleno al medir prefijos y descuadra el texto.
            StringFormat formato = StringFormat.GenericTypographic;
            float anchoSonda = g.MeasureString(Sonda, Font, PointF.Empty, formato).Width;
            float anchoPrevio = anchoSonda;
            float[] avances = new float[texto.Length];
            for (int i = 0; i < texto.Length; i++)
            {
                float ancho = g.MeasureString(texto.Substring(0, i + 1) + Sonda, Font,
                    PointF.Empty, formato).Width;
                avances[i] = ancho - anchoPrevio;
                anchoPrevio = ancho;
            }

            float anchoTotal = anchoPrevio - anchoSonda +
                _espaciado * Math.Max(0, texto.Length - 1);
            float x = (Width - anchoTotal) / 2f;
            float y = Math.Max(0f, (Height - Font.GetHeight(g)) / 2f);

            using (SolidBrush pincel = new SolidBrush(ForeColor))
            {
                for (int i = 0; i < texto.Length; i++)
                {
                    g.DrawString(texto[i].ToString(), Font, pincel, new PointF(x, y), formato);
                    x += avances[i] + _espaciado;
                }
            }
        }
    }
}
