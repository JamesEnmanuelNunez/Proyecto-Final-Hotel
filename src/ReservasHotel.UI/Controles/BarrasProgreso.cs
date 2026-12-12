using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;

namespace ReservasHotel.UI.Controles
{
    /// <summary>
    /// Lista de barras de progreso horizontales dibujadas con GDI+: por cada elemento, la
    /// etiqueta a la izquierda y el valor en Consolas a la derecha, y debajo una pista
    /// redondeada con el relleno proporcional al total. Sustituye al gráfico de barras.
    /// Si hay más elementos de los que caben, se desplaza.
    /// </summary>
    public class BarrasProgreso : ScrollableControl
    {
        private static readonly Color[] Colores =
        {
            Paleta.ClariaAzul, Paleta.ClariaMenta, Paleta.Primario, Paleta.Secundario
        };

        private readonly List<KeyValuePair<string, decimal>> _datos = new List<KeyValuePair<string, decimal>>();
        private string _formatoValor = "C2";
        private string _textoVacio = "Sin datos para los filtros seleccionados.";

        public BarrasProgreso()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            AutoScroll = true;
            Size = new Size(300, 200);
            TabStop = false;
        }

        /// <summary>
        /// Formato numérico del valor que se muestra a la derecha de cada barra.
        /// </summary>
        [DefaultValue("C2")]
        public string FormatoValor
        {
            get { return _formatoValor; }
            set { _formatoValor = value ?? string.Empty; Invalidate(); }
        }

        /// <summary>
        /// Mensaje que se muestra cuando no hay datos.
        /// </summary>
        [DefaultValue("Sin datos para los filtros seleccionados.")]
        public string TextoVacio
        {
            get { return _textoVacio; }
            set { _textoVacio = value ?? string.Empty; Invalidate(); }
        }

        /// <summary>
        /// Reemplaza los datos. Cada barra se dibuja en proporción a la suma de los valores.
        /// </summary>
        public void Cargar(IEnumerable<KeyValuePair<string, decimal>> datos)
        {
            _datos.Clear();
            if (datos != null)
            {
                _datos.AddRange(datos);
            }

            AutoScrollPosition = new Point(0, 0);
            ActualizarDesplazamiento();
            Invalidate();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            ActualizarDesplazamiento();
        }

        protected override void OnDpiChangedAfterParent(EventArgs e)
        {
            base.OnDpiChangedAfterParent(e);
            ActualizarDesplazamiento();
        }

        protected override void OnScroll(ScrollEventArgs se)
        {
            base.OnScroll(se);
            Invalidate();
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            Invalidate();
        }

        private int AltoFila(float escala)
        {
            // Texto + separación + pista de 12 px + aire entre elementos.
            int texto = (int)Math.Ceiling(Tipografia.Texto.GetHeight(96f * escala)) + 2;
            return texto + (int)Math.Round((6 + 12 + 16) * escala);
        }

        private void ActualizarDesplazamiento()
        {
            float escala = Dpi.Factor(this);
            int alto = _datos.Count == 0 ? 0 : AltoFila(escala) * _datos.Count - (int)Math.Round(16 * escala);
            AutoScrollMinSize = new Size(0, Math.Max(0, alto));
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.Clear(Trazados.FondoDe(this));
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float escala = Dpi.Factor(g);

            const TextFormatFlags formato = TextFormatFlags.NoPadding | TextFormatFlags.SingleLine |
                TextFormatFlags.EndEllipsis | TextFormatFlags.VerticalCenter;

            if (_datos.Count == 0)
            {
                TextRenderer.DrawText(g, _textoVacio, Tipografia.Texto, ClientRectangle,
                    Paleta.TextoSecundario, formato | TextFormatFlags.HorizontalCenter);
                return;
            }

            decimal total = 0m;
            foreach (KeyValuePair<string, decimal> dato in _datos)
            {
                total += Math.Max(0m, dato.Value);
            }

            int fila = AltoFila(escala);
            int altoTexto = (int)Math.Ceiling(Tipografia.Texto.GetHeight(g)) + 2;
            int pista = Dpi.Escalar(g, 12);
            int separacion = Dpi.Escalar(g, 6);
            int ancho = Math.Max(1, ClientSize.Width);
            int anchoValor = Dpi.Escalar(g, 110);
            int y = AutoScrollPosition.Y;

            for (int i = 0; i < _datos.Count; i++, y += fila)
            {
                if (y + fila < 0 || y > Height)
                {
                    continue;
                }

                KeyValuePair<string, decimal> dato = _datos[i];
                string valor = dato.Value.ToString(_formatoValor, CultureInfo.CurrentCulture);

                TextRenderer.DrawText(g, dato.Key, Tipografia.Texto,
                    new Rectangle(0, y, Math.Max(1, ancho - anchoValor - Dpi.Escalar(g, 8)), altoTexto),
                    Paleta.Texto, formato | TextFormatFlags.Left);
                TextRenderer.DrawText(g, valor, Tipografia.Mono,
                    new Rectangle(ancho - anchoValor, y, anchoValor, altoTexto),
                    Paleta.Texto, formato | TextFormatFlags.Right);

                RectangleF caja = new RectangleF(0.5f, y + altoTexto + separacion + 0.5f, ancho - 1f, pista - 1f);
                float radio = caja.Height / 2f;
                using (GraphicsPath forma = Trazados.Redondeado(caja, radio))
                {
                    using (SolidBrush fondo = new SolidBrush(Paleta.SuperficieMedia))
                    {
                        g.FillPath(fondo, forma);
                    }

                    using (Pen borde = new Pen(Paleta.Borde))
                    {
                        g.DrawPath(borde, forma);
                    }
                }

                float proporcion = total <= 0m ? 0f : (float)(Math.Max(0m, dato.Value) / total);
                float anchoRelleno = (caja.Width - 2f) * proporcion;
                if (anchoRelleno > 0.5f)
                {
                    // El relleno nunca es más angosto que su propio alto, para conservar la punta redonda.
                    anchoRelleno = Math.Max(anchoRelleno, caja.Height - 2f);
                    RectangleF relleno = new RectangleF(caja.Left + 1f, caja.Top + 1f, anchoRelleno, caja.Height - 2f);
                    using (GraphicsPath forma = Trazados.Redondeado(relleno, relleno.Height / 2f))
                    using (SolidBrush pincel = new SolidBrush(Colores[i % Colores.Length]))
                    {
                        g.FillPath(pincel, forma);
                    }
                }
            }
        }
    }
}
