using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Windows.Forms;

namespace ReservasHotel.UI.Controles
{
    /// <summary>
    /// Estilo único de los DataGridView: solo lectura, fila completa, filas alternas,
    /// formato de fechas y moneda y estados dibujados como píldoras.
    /// </summary>
    public static class EstiloGrid
    {
        public const string FormatoFecha = "dd/MM/yyyy";
        public const string FormatoFechaHora = "dd/MM/yyyy HH:mm";
        public const string FormatoMoneda = "C2";

        public static void Aplicar(DataGridView g, bool multiSelect)
        {
            g.AutoGenerateColumns = false;
            g.ReadOnly = true;
            g.AllowUserToAddRows = false;
            g.AllowUserToDeleteRows = false;
            g.AllowUserToResizeRows = false;
            g.AllowUserToOrderColumns = false;
            g.MultiSelect = multiSelect;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.RowHeadersVisible = false;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            g.BorderStyle = BorderStyle.None;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.GridColor = Paleta.GrisSeparador;
            g.BackgroundColor = Color.White;
            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ShowCellToolTips = true;

            g.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Paleta.AzulNoche,
                ForeColor = Color.White,
                Font = Tipografia.Etiqueta,
                SelectionBackColor = Paleta.AzulNoche,
                SelectionForeColor = Color.White,
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                Padding = new Padding(8, 0, 0, 0)
            };

            g.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.White,
                ForeColor = Paleta.TextoTitulo,
                Font = Tipografia.Texto,
                SelectionBackColor = Paleta.SeleccionFila,
                SelectionForeColor = Paleta.TextoTitulo,
                Padding = new Padding(8, 0, 0, 0)
            };

            g.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Paleta.FilaAlterna
            };

            AjustarMetricas(g);
            g.HandleCreated += delegate { AjustarMetricas(g); };
            g.DpiChangedAfterParent += delegate { AjustarMetricas(g); };

            ActivarDobleBuffer(g);
        }

        /// <summary>
        /// Ajusta cabecera, filas y márgenes al DPI del monitor. Los altos se fijan en
        /// código después del autoescalado de WinForms, así que deben escalarse aquí.
        /// </summary>
        private static void AjustarMetricas(DataGridView g)
        {
            float escala = Dpi.Factor(g);
            int altoCabecera = (int)Math.Round(38 * escala, MidpointRounding.AwayFromZero);
            int altoFila = (int)Math.Round(34 * escala, MidpointRounding.AwayFromZero);
            int margen = (int)Math.Round(8 * escala, MidpointRounding.AwayFromZero);

            g.ColumnHeadersHeight = altoCabecera;
            g.RowTemplate.Height = altoFila;

            if (g.ColumnHeadersDefaultCellStyle != null)
            {
                g.ColumnHeadersDefaultCellStyle.Padding = new Padding(margen, 0, 0, 0);
            }

            if (g.DefaultCellStyle != null)
            {
                g.DefaultCellStyle.Padding = new Padding(margen, 0, 0, 0);
            }

            foreach (DataGridViewRow fila in g.Rows)
            {
                fila.Height = altoFila;
            }
        }

        /// <summary>
        /// Agrega una columna de texto enlazada a una propiedad. El peso reparte el ancho.
        /// </summary>
        public static DataGridViewTextBoxColumn Columna(DataGridView g, string propiedad,
            string titulo, string formato, float peso, DataGridViewContentAlignment alineacion)
        {
            DataGridViewTextBoxColumn columna = new DataGridViewTextBoxColumn
            {
                Name = propiedad,
                DataPropertyName = propiedad,
                HeaderText = titulo,
                FillWeight = peso,
                MinimumWidth = 50,
                SortMode = DataGridViewColumnSortMode.Automatic
            };
            columna.DefaultCellStyle.Alignment = alineacion;
            if (!string.IsNullOrEmpty(formato))
            {
                columna.DefaultCellStyle.Format = formato;
            }

            g.Columns.Add(columna);
            return columna;
        }

        public static DataGridViewTextBoxColumn Columna(DataGridView g, string propiedad,
            string titulo, string formato, float peso)
        {
            return Columna(g, propiedad, titulo, formato, peso, DataGridViewContentAlignment.MiddleLeft);
        }

        public static DataGridViewTextBoxColumn Columna(DataGridView g, string propiedad,
            string titulo, float peso)
        {
            return Columna(g, propiedad, titulo, null, peso, DataGridViewContentAlignment.MiddleLeft);
        }

        /// <summary>
        /// Dibuja la columna indicada como una píldora de color según el estado.
        /// </summary>
        public static void PintarEstado(DataGridView g, string nombreColumna)
        {
            g.CellPainting += delegate (object sender, DataGridViewCellPaintingEventArgs e)
            {
                if (e.RowIndex < 0 || e.ColumnIndex < 0 ||
                    g.Columns[e.ColumnIndex].Name != nombreColumna)
                {
                    return;
                }

                string texto = Convert.ToString(e.FormattedValue);
                if (string.IsNullOrEmpty(texto))
                {
                    return;
                }

                e.PaintBackground(e.ClipBounds, true);

                Color fondo, tinta;
                ColoresEstado(texto, out fondo, out tinta);

                Size medida = TextRenderer.MeasureText(e.Graphics, texto, Tipografia.TextoPequeno);
                int izquierda = Dpi.Escalar(e.Graphics, 8);
                int ancho = medida.Width + Dpi.Escalar(e.Graphics, 20);
                int anchoMaximo = e.CellBounds.Width - izquierda - Dpi.Escalar(e.Graphics, 2);
                if (ancho > anchoMaximo)
                {
                    ancho = Math.Max(1, anchoMaximo);
                }

                int alto = Math.Min(Dpi.Escalar(e.Graphics, 22), e.CellBounds.Height);
                RectangleF pildora = new RectangleF(
                    e.CellBounds.Left + izquierda,
                    e.CellBounds.Top + (e.CellBounds.Height - alto) / 2f,
                    ancho, alto);

                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath forma = Trazados.Redondeado(pildora, alto / 2f))
                using (SolidBrush relleno = new SolidBrush(fondo))
                {
                    e.Graphics.FillPath(relleno, forma);
                }

                TextRenderer.DrawText(e.Graphics, texto, Tipografia.TextoPequeno,
                    Rectangle.Round(pildora), tinta,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                    TextFormatFlags.NoPadding);

                e.Handled = true;
            };
        }

        public static void ColoresEstado(string estado, out Color fondo, out Color tinta)
        {
            switch (estado)
            {
                case "Confirmada":
                case "Activa":
                case "Activo":
                    fondo = Paleta.TurquesaFondo;
                    tinta = Paleta.Turquesa;
                    break;
                case "Cancelada":
                    fondo = Paleta.PeligroFondo;
                    tinta = Paleta.Peligro;
                    break;
                case "Administrador":
                    fondo = Paleta.DoradoFondo;
                    tinta = Color.FromArgb(0x8A, 0x65, 0x0E);
                    break;
                case "Cliente":
                    fondo = Paleta.TurquesaFondo;
                    tinta = Paleta.Turquesa;
                    break;
                default:
                    fondo = Paleta.NeutroFondo;
                    tinta = Paleta.Neutro;
                    break;
            }
        }

        public static Color ColorDeEstado(string estado)
        {
            switch (estado)
            {
                case "Confirmada": return Paleta.Turquesa;
                case "Cancelada": return Paleta.Peligro;
                default: return Paleta.Neutro;
            }
        }

        private static void ActivarDobleBuffer(DataGridView g)
        {
            PropertyInfo propiedad = typeof(DataGridView).GetProperty("DoubleBuffered",
                BindingFlags.Instance | BindingFlags.NonPublic);
            if (propiedad != null)
            {
                propiedad.SetValue(g, true, null);
            }
        }
    }
}
