using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using ReservasHotel.Entities;

namespace ReservasHotel.UI.Controles
{
    /// <summary>
    /// Calendario mensual dibujado con GDI+ que marca los días cubiertos por las reservas:
    /// menta para las confirmadas, cielo para las completadas y rosa para las canceladas.
    /// La semana empieza el lunes. Un tooltip detalla las reservas de cada día.
    /// </summary>
    public class CalendarioReservas : Control
    {
        private const int Filas = 6;
        private const int Columnas = 7;
        private static readonly string[] Dias = { "Lun", "Mar", "Mié", "Jue", "Vie", "Sáb", "Dom" };

        private readonly Dictionary<DateTime, List<Reserva>> _porDia = new Dictionary<DateTime, List<Reserva>>();
        private readonly ToolTip _tooltip = new ToolTip();
        private DateTime _mes = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        private int _botonSobre = -1;
        private DateTime _diaTooltip = DateTime.MinValue;

        public CalendarioReservas()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            Size = new Size(560, 520);
            TabStop = false;
            Font = Tipografia.Texto;
        }

        /// <summary>
        /// Se produce cuando el usuario cambia el mes visible.
        /// </summary>
        public event EventHandler MesCambiado;

        /// <summary>
        /// Mes visible (siempre el día 1).
        /// </summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DateTime Mes
        {
            get { return _mes; }
            set
            {
                DateTime nuevo = new DateTime(value.Year, value.Month, 1);
                if (nuevo == _mes)
                {
                    return;
                }

                _mes = nuevo;
                _diaTooltip = DateTime.MinValue;
                _tooltip.SetToolTip(this, string.Empty);
                Invalidate();

                EventHandler manejador = MesCambiado;
                if (manejador != null)
                {
                    manejador(this, EventArgs.Empty);
                }
            }
        }

        /// <summary>
        /// Reemplaza las reservas mostradas.
        /// </summary>
        public void Mostrar(IEnumerable<Reserva> reservas)
        {
            _porDia.Clear();
            if (reservas != null)
            {
                foreach (Reserva reserva in reservas)
                {
                    DateTime dia = reserva.FechaHora.Date;
                    do
                    {
                        List<Reserva> lista;
                        if (!_porDia.TryGetValue(dia, out lista))
                        {
                            lista = new List<Reserva>();
                            _porDia[dia] = lista;
                        }

                        lista.Add(reserva);
                        dia = dia.AddDays(1);
                    }
                    while (dia < reserva.FechaHoraFin);
                }
            }

            foreach (List<Reserva> lista in _porDia.Values)
            {
                lista.Sort((a, b) =>
                {
                    int porPrioridad = Prioridad(a.Estado).CompareTo(Prioridad(b.Estado));
                    return porPrioridad != 0 ? porPrioridad : a.FechaHora.CompareTo(b.FechaHora);
                });
            }

            _diaTooltip = DateTime.MinValue;
            Invalidate();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _tooltip.Dispose();
            }

            base.Dispose(disposing);
        }

        // ---- Geometría -------------------------------------------------------------------

        private struct Disposicion
        {
            public Rectangle Anterior;
            public Rectangle Siguiente;
            public Rectangle Hoy;
            public Rectangle Titulo;
            public Rectangle Semana;
            public Rectangle Rejilla;
            public Rectangle Leyenda;
            public int Separacion;
            public int AltoCelda;
            public int AnchoCelda;
        }

        private Disposicion Calcular(float escala)
        {
            Disposicion d = new Disposicion();
            int boton = (int)Math.Round(36 * escala);
            int hueco = (int)Math.Round(8 * escala);
            int anchoHoy = (int)Math.Round(56 * escala);
            int ancho = Math.Max(1, ClientSize.Width);

            d.Siguiente = new Rectangle(ancho - boton, 0, boton, boton);
            d.Anterior = new Rectangle(d.Siguiente.Left - hueco - boton, 0, boton, boton);
            d.Hoy = new Rectangle(d.Anterior.Left - hueco - anchoHoy, 0, anchoHoy, boton);
            d.Titulo = new Rectangle(0, 0, Math.Max(1, d.Hoy.Left - hueco), boton);

            int alturaSemana = (int)Math.Round(24 * escala);
            int alturaLeyenda = (int)Math.Round(24 * escala);
            int sepCabecera = (int)Math.Round(12 * escala);
            d.Separacion = (int)Math.Max(1, Math.Round(4 * escala));
            d.Semana = new Rectangle(0, boton + sepCabecera, ancho, alturaSemana);

            int top = d.Semana.Bottom + d.Separacion;
            int disponible = ClientSize.Height - top - alturaLeyenda - sepCabecera;
            int minimo = (int)Math.Round(68 * escala);
            d.AltoCelda = Math.Max(minimo, (disponible - (Filas - 1) * d.Separacion) / Filas);
            d.AnchoCelda = Math.Max(1, (ancho - (Columnas - 1) * d.Separacion) / Columnas);
            int altoRejilla = d.AltoCelda * Filas + d.Separacion * (Filas - 1);
            d.Rejilla = new Rectangle(0, top, ancho, altoRejilla);
            d.Leyenda = new Rectangle(0, d.Rejilla.Bottom + sepCabecera, ancho, alturaLeyenda);
            return d;
        }

        private DateTime PrimerDiaVisible()
        {
            int desfase = ((int)_mes.DayOfWeek + 6) % 7; // lunes = 0
            return _mes.AddDays(-desfase);
        }

        private static Rectangle Celda(Disposicion d, int fila, int columna)
        {
            return new Rectangle(
                d.Rejilla.Left + columna * (d.AnchoCelda + d.Separacion),
                d.Rejilla.Top + fila * (d.AltoCelda + d.Separacion),
                d.AnchoCelda, d.AltoCelda);
        }

        private static int Prioridad(string estado)
        {
            switch (estado)
            {
                case "Confirmada": return 0;
                case "Completada": return 1;
                default: return 2;
            }
        }

        /// <summary>
        /// Primera palabra del nombre que no sea "Habitación" (Doble, Sencilla, Suite, Salón).
        /// </summary>
        private static string NombreCorto(string servicio)
        {
            if (string.IsNullOrWhiteSpace(servicio))
            {
                return string.Empty;
            }

            string[] palabras = servicio.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string palabra in palabras)
            {
                if (!string.Equals(palabra, "Habitación", StringComparison.CurrentCultureIgnoreCase) &&
                    !string.Equals(palabra, "Habitacion", StringComparison.CurrentCultureIgnoreCase))
                {
                    return palabra;
                }
            }

            return servicio.Trim();
        }

        private static CultureInfo Cultura()
        {
            try
            {
                return CultureInfo.GetCultureInfo("es-DO");
            }
            catch (CultureNotFoundException)
            {
                return CultureInfo.CurrentCulture;
            }
        }

        // ---- Interacción -----------------------------------------------------------------

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            float escala = Dpi.Factor(this);
            Disposicion d = Calcular(escala);

            int sobre = -1;
            if (d.Anterior.Contains(e.Location)) { sobre = 0; }
            else if (d.Siguiente.Contains(e.Location)) { sobre = 1; }
            else if (d.Hoy.Contains(e.Location)) { sobre = 2; }

            if (sobre != _botonSobre)
            {
                _botonSobre = sobre;
                Cursor = sobre >= 0 ? Cursors.Hand : Cursors.Default;
                Invalidate();
            }

            DateTime dia = DiaEn(d, e.Location);
            if (dia != _diaTooltip)
            {
                _diaTooltip = dia;
                _tooltip.SetToolTip(this, TextoTooltip(dia));
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (_botonSobre != -1)
            {
                _botonSobre = -1;
                Cursor = Cursors.Default;
                Invalidate();
            }

            _diaTooltip = DateTime.MinValue;
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            if (e.Button != MouseButtons.Left)
            {
                return;
            }

            Disposicion d = Calcular(Dpi.Factor(this));
            if (d.Anterior.Contains(e.Location))
            {
                Mes = _mes.AddMonths(-1);
            }
            else if (d.Siguiente.Contains(e.Location))
            {
                Mes = _mes.AddMonths(1);
            }
            else if (d.Hoy.Contains(e.Location))
            {
                Mes = DateTime.Today;
            }
        }

        private DateTime DiaEn(Disposicion d, Point punto)
        {
            if (!d.Rejilla.Contains(punto))
            {
                return DateTime.MinValue;
            }

            DateTime inicio = PrimerDiaVisible();
            for (int f = 0; f < Filas; f++)
            {
                for (int c = 0; c < Columnas; c++)
                {
                    if (Celda(d, f, c).Contains(punto))
                    {
                        DateTime dia = inicio.AddDays(f * Columnas + c);
                        return dia.Month == _mes.Month && dia.Year == _mes.Year ? dia : DateTime.MinValue;
                    }
                }
            }

            return DateTime.MinValue;
        }

        private string TextoTooltip(DateTime dia)
        {
            List<Reserva> reservas;
            if (dia == DateTime.MinValue || !_porDia.TryGetValue(dia, out reservas) || reservas.Count == 0)
            {
                return string.Empty;
            }

            StringBuilder texto = new StringBuilder();
            foreach (Reserva r in reservas)
            {
                if (texto.Length > 0)
                {
                    texto.AppendLine();
                }

                texto.Append(r.Servicio).Append(" · ").Append(r.Estado).Append(" · ");
                if (r.EsPorDiaCompleto)
                {
                    texto.Append(r.FechaHora.ToString("dd/MM/yyyy", CultureInfo.CurrentCulture))
                        .Append(" → ")
                        .Append(r.FechaHoraFin.ToString("dd/MM/yyyy", CultureInfo.CurrentCulture));
                }
                else
                {
                    texto.Append(r.FechaHora.ToString("dd/MM/yyyy HH:mm", CultureInfo.CurrentCulture))
                        .Append(" — ")
                        .Append(r.FechaHoraFin.ToString("HH:mm", CultureInfo.CurrentCulture));
                }
            }

            return texto.ToString();
        }

        // ---- Pintado ---------------------------------------------------------------------

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.Clear(Trazados.FondoDe(this));
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float escala = Dpi.Factor(g);
            Disposicion d = Calcular(escala);

            const TextFormatFlags formato = TextFormatFlags.NoPadding | TextFormatFlags.SingleLine |
                TextFormatFlags.EndEllipsis | TextFormatFlags.VerticalCenter;

            PintarCabecera(g, d, escala, formato);
            PintarSemana(g, d, formato);
            PintarRejilla(g, d, escala, formato);
            PintarLeyenda(g, d, escala, formato);
        }

        private void PintarCabecera(Graphics g, Disposicion d, float escala, TextFormatFlags formato)
        {
            CultureInfo cultura = Cultura();
            string mes = _mes.ToString("MMMM yyyy", cultura);
            mes = char.ToUpper(mes[0], cultura) + mes.Substring(1);
            TextRenderer.DrawText(g, mes, Tipografia.Subtitulo, d.Titulo, Paleta.Texto, formato | TextFormatFlags.Left);

            PintarBoton(g, d.Anterior, "‹", escala, _botonSobre == 0, formato);
            PintarBoton(g, d.Siguiente, "›", escala, _botonSobre == 1, formato);
            PintarBoton(g, d.Hoy, "Hoy", escala, _botonSobre == 2, formato);
        }

        private static void PintarBoton(Graphics g, Rectangle area, string texto, float escala, bool sobre, TextFormatFlags formato)
        {
            RectangleF caja = new RectangleF(area.Left + 0.5f, area.Top + 0.5f, area.Width - 1f, area.Height - 1f);
            using (GraphicsPath forma = Trazados.Redondeado(caja, Medidas.RadioBoton * escala))
            using (SolidBrush fondo = new SolidBrush(sobre ? Paleta.SuperficieMedia : Paleta.Superficie))
            using (Pen borde = new Pen(Paleta.Borde))
            {
                g.FillPath(fondo, forma);
                g.DrawPath(borde, forma);
            }

            TextRenderer.DrawText(g, texto, Tipografia.Boton, area, Paleta.Texto,
                formato | TextFormatFlags.HorizontalCenter);
        }

        private static void PintarSemana(Graphics g, Disposicion d, TextFormatFlags formato)
        {
            for (int c = 0; c < Columnas; c++)
            {
                Rectangle area = new Rectangle(d.Rejilla.Left + c * (d.AnchoCelda + d.Separacion),
                    d.Semana.Top, d.AnchoCelda, d.Semana.Height);
                TextRenderer.DrawText(g, Dias[c], Tipografia.EtiquetaPequena, area,
                    Paleta.TextoSecundario, formato | TextFormatFlags.HorizontalCenter);
            }
        }

        private void PintarRejilla(Graphics g, Disposicion d, float escala, TextFormatFlags formato)
        {
            DateTime inicio = PrimerDiaVisible();
            DateTime hoy = DateTime.Today;
            int pad = (int)Math.Round(6 * escala);
            float radio = Medidas.RadioBoton * escala;

            for (int f = 0; f < Filas; f++)
            {
                for (int c = 0; c < Columnas; c++)
                {
                    DateTime dia = inicio.AddDays(f * Columnas + c);
                    Rectangle celda = Celda(d, f, c);
                    RectangleF caja = new RectangleF(celda.Left + 0.5f, celda.Top + 0.5f, celda.Width - 1f, celda.Height - 1f);
                    bool delMes = dia.Month == _mes.Month && dia.Year == _mes.Year;

                    if (!delMes)
                    {
                        using (GraphicsPath forma = Trazados.Redondeado(caja, radio))
                        using (SolidBrush fondo = new SolidBrush(Paleta.SuperficieBaja))
                        {
                            g.FillPath(fondo, forma);
                        }

                        continue;
                    }

                    List<Reserva> reservas;
                    _porDia.TryGetValue(dia, out reservas);
                    Reserva principal = reservas != null && reservas.Count > 0 ? reservas[0] : null;

                    Color relleno = Paleta.Superficie;
                    Color texto = Paleta.TextoSecundario;
                    Color bordeColor = Paleta.Borde;
                    if (principal != null)
                    {
                        switch (principal.Estado)
                        {
                            case "Confirmada":
                                relleno = Paleta.PastelMenta;
                                texto = Paleta.TextoPastelMenta;
                                break;
                            case "Completada":
                                relleno = Paleta.PastelCielo;
                                texto = Paleta.TextoPastelCielo;
                                break;
                            default:
                                relleno = Paleta.SuperficieBaja;
                                texto = Paleta.Error;
                                break;
                        }
                    }

                    bool esHoy = dia == hoy;
                    using (GraphicsPath forma = Trazados.Redondeado(caja, radio))
                    {
                        using (SolidBrush fondo = new SolidBrush(relleno))
                        {
                            g.FillPath(fondo, forma);
                        }

                        using (Pen borde = new Pen(esHoy ? Paleta.ClariaAzul : bordeColor, esHoy ? 1.5f * escala : 1f))
                        {
                            g.DrawPath(borde, forma);
                        }
                    }

                    int altoNumero = (int)Math.Ceiling(Tipografia.Mono.GetHeight(g));
                    Rectangle areaNumero = new Rectangle(celda.Left + pad, celda.Top + pad,
                        Math.Max(1, celda.Width / 2 - pad), altoNumero);
                    TextRenderer.DrawText(g, dia.Day.ToString(CultureInfo.InvariantCulture), Tipografia.Mono,
                        areaNumero, principal == null ? Paleta.TextoSecundario : texto, formato | TextFormatFlags.Left);

                    if (principal == null)
                    {
                        continue;
                    }

                    if (reservas.Count > 1)
                    {
                        Rectangle areaMas = new Rectangle(celda.Left + celda.Width / 2, celda.Top + pad,
                            Math.Max(1, celda.Width / 2 - pad), altoNumero);
                        TextRenderer.DrawText(g, "+" + (reservas.Count - 1), Tipografia.TextoPequeno,
                            areaMas, texto, formato | TextFormatFlags.Right);
                    }

                    string etiqueta = principal.Estado == "Cancelada"
                        ? "Cancelada"
                        : NombreCorto(principal.Servicio) + (principal.Estado == "Completada" ? " ✓" : string.Empty);
                    int altoEtiqueta = (int)Math.Ceiling(Tipografia.TextoPequeno.GetHeight(g));
                    Rectangle areaEtiqueta = new Rectangle(celda.Left + pad, celda.Bottom - pad - altoEtiqueta,
                        Math.Max(1, celda.Width - 2 * pad), altoEtiqueta);
                    TextRenderer.DrawText(g, etiqueta, Tipografia.TextoPequeno, areaEtiqueta, texto,
                        formato | TextFormatFlags.Left);
                }
            }
        }

        private static void PintarLeyenda(Graphics g, Disposicion d, float escala, TextFormatFlags formato)
        {
            string[] nombres = { "Reservada", "Completada", "Cancelada" };
            Color[] rellenos = { Paleta.PastelMenta, Paleta.PastelCielo, Paleta.SuperficieBaja };
            Color[] bordes = { Paleta.TextoPastelMenta, Paleta.TextoPastelCielo, Paleta.Error };

            int muestra = (int)Math.Round(12 * escala);
            int hueco = (int)Math.Round(6 * escala);
            int entre = (int)Math.Round(20 * escala);
            int x = d.Leyenda.Left;

            for (int i = 0; i < nombres.Length; i++)
            {
                Rectangle caja = new Rectangle(x, d.Leyenda.Top + (d.Leyenda.Height - muestra) / 2, muestra, muestra);
                using (GraphicsPath forma = Trazados.Redondeado(
                    new RectangleF(caja.Left + 0.5f, caja.Top + 0.5f, caja.Width - 1f, caja.Height - 1f), 3f * escala))
                using (SolidBrush fondo = new SolidBrush(rellenos[i]))
                using (Pen borde = new Pen(bordes[i]))
                {
                    g.FillPath(fondo, forma);
                    g.DrawPath(borde, forma);
                }

                Size medida = TextRenderer.MeasureText(g, nombres[i], Tipografia.TextoPequeno,
                    new Size(int.MaxValue, d.Leyenda.Height), TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
                Rectangle areaTexto = new Rectangle(caja.Right + hueco, d.Leyenda.Top, medida.Width + 2, d.Leyenda.Height);
                TextRenderer.DrawText(g, nombres[i], Tipografia.TextoPequeno, areaTexto,
                    Paleta.TextoSecundario, formato | TextFormatFlags.Left);
                x = areaTexto.Right + entre;
            }
        }
    }
}
