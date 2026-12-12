using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace ReservasHotel.UI.Controles
{
    /// <summary>
    /// Etiqueta de campo que pinta el texto, el asterisco de obligatorio en rojo y
    /// una nota opcional en gris (por ejemplo, el mínimo de caracteres).
    /// </summary>
    public sealed class EtiquetaCampo : Control
    {
        private const TextFormatFlags Formato =
            TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding;

        private bool _obligatorio;
        private string _nota = string.Empty;

        public EtiquetaCampo()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            BackColor = Color.White;
            Font = Tipografia.Etiqueta;
            ForeColor = Paleta.TextoEtiqueta;
            Size = new Size(240, 18);
            TabStop = false;
            AccessibleRole = AccessibleRole.StaticText;
        }

        /// <summary>
        /// Muestra un asterisco rojo al final de la etiqueta.
        /// </summary>
        [DefaultValue(false)]
        public bool Obligatorio
        {
            get { return _obligatorio; }
            set
            {
                if (_obligatorio == value)
                {
                    return;
                }

                _obligatorio = value;
                Invalidate();
            }
        }

        /// <summary>
        /// Texto secundario que se dibuja después de la etiqueta.
        /// </summary>
        [DefaultValue("")]
        public string Nota
        {
            get { return _nota; }
            set
            {
                string nota = value ?? string.Empty;
                if (_nota == nota)
                {
                    return;
                }

                _nota = nota;
                Invalidate();
            }
        }

        public override Size GetPreferredSize(Size proposedSize)
        {
            int ancho = Medir(Text, Font);
            if (_obligatorio)
            {
                ancho += Medir(" *", Font);
            }

            if (_nota.Length > 0)
            {
                ancho += Medir("  ", Font) + Medir(_nota, Tipografia.EtiquetaNota);
            }

            return new Size(ancho, Math.Max(18, Font.Height + 3));
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            Invalidate();
        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            string texto = Text ?? string.Empty;
            int y = Math.Max(0, (Height - Font.Height) / 2);
            TextRenderer.DrawText(e.Graphics, texto, Font, new Point(0, y), ForeColor, Formato);

            int x = Medir(texto, Font);
            if (_obligatorio)
            {
                TextRenderer.DrawText(e.Graphics, " *", Font, new Point(x, y),
                    Paleta.Obligatorio, Formato);
                x += Medir(" *", Font);
            }

            if (_nota.Length > 0)
            {
                string separacion = "  ";
                int anchoSeparacion = Medir(separacion, Font);
                x += anchoSeparacion;
                TextRenderer.DrawText(e.Graphics, separacion, Font, new Point(x - anchoSeparacion, y),
                    ForeColor, Formato);

                int yNota = y + Font.Height - Tipografia.EtiquetaNota.Height;
                TextRenderer.DrawText(e.Graphics, _nota, Tipografia.EtiquetaNota,
                    new Point(x, Math.Max(0, yNota)), Paleta.TextoSecundario, Formato);
            }
        }

        private static int Medir(string texto, Font fuente)
        {
            return TextRenderer.MeasureText(texto ?? string.Empty, fuente,
                new Size(int.MaxValue, int.MaxValue), Formato).Width;
        }
    }
}
