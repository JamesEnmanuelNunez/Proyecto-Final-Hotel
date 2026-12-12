using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Windows.Forms;

namespace ReservasHotel.UI.Controles
{
    /// <summary>
    /// Estilo único de los DataGridView de Claria: solo lectura, fila completa, encabezado
    /// azul suave sin líneas verticales, divisores horizontales de 1 px, números y fechas en
    /// Consolas y estados como texto coloreado.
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
            g.GridColor = Paleta.Borde;
            g.BackgroundColor = Paleta.Superficie;
            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ShowCellToolTips = true;

            g.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Paleta.SuperficieVariante,
                ForeColor = Paleta.Texto,
                Font = Tipografia.Etiqueta,
                SelectionBackColor = Paleta.SuperficieVariante,
                SelectionForeColor = Paleta.Texto,
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                Padding = new Padding(8, 0, 0, 0)
            };

            // La selección usa un tono un paso más marcado que el hover (SuperficieBaja)
            // para que ambas se distingan sobre las filas blancas.
            g.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Paleta.Superficie,
                ForeColor = Paleta.Texto,
                Font = Tipografia.Texto,
                SelectionBackColor = Paleta.SuperficieMedia,
                SelectionForeColor = Paleta.Texto,
                Padding = new Padding(8, 0, 0, 0)
            };

            AjustarMetricas(g);
            g.HandleCreated += delegate { AjustarMetricas(g); };
            g.DpiChangedAfterParent += delegate { AjustarMetricas(g); };

            ActivarHover(g);
            ActivarDobleBuffer(g);
            RedondearEsquinas(g);
        }

        /// <summary>
        /// Ajusta cabecera, filas y márgenes al DPI del monitor. Los altos se fijan en
        /// código después del autoescalado de WinForms, así que deben escalarse aquí.
        /// </summary>
        private static void AjustarMetricas(DataGridView g)
        {
            float escala = Dpi.Factor(g);
            int altoCabecera = (int)Math.Round(38 * escala, MidpointRounding.AwayFromZero);
            int altoFila = (int)Math.Round(40 * escala, MidpointRounding.AwayFromZero);
            int margen = (int)Math.Round(16 * escala, MidpointRounding.AwayFromZero);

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
        /// Resalta con SuperficieBaja la fila bajo el cursor.
        /// </summary>
        private static void ActivarHover(DataGridView g)
        {
            int resaltada = -1;

            g.CellMouseEnter += delegate (object sender, DataGridViewCellEventArgs e)
            {
                if (resaltada >= 0 && resaltada < g.Rows.Count)
                {
                    g.Rows[resaltada].DefaultCellStyle.BackColor = Color.Empty;
                }

                resaltada = e.RowIndex;
                if (resaltada >= 0 && resaltada < g.Rows.Count)
                {
                    g.Rows[resaltada].DefaultCellStyle.BackColor = Paleta.SuperficieBaja;
                }
            };

            g.MouseLeave += delegate
            {
                if (resaltada >= 0 && resaltada < g.Rows.Count)
                {
                    g.Rows[resaltada].DefaultCellStyle.BackColor = Color.Empty;
                }

                resaltada = -1;
            };

            g.DataSourceChanged += delegate { resaltada = -1; };
        }

        /// <summary>
        /// Recorta las esquinas del grid con el radio de las tablas (12), de modo que el
        /// encabezado no sobresalga del marco redondeado que lo contiene.
        /// </summary>
        private static void RedondearEsquinas(DataGridView g)
        {
            EventHandler recortar = delegate
            {
                if (g.Width <= 0 || g.Height <= 0)
                {
                    return;
                }

                float radio = Math.Max(1f, Dpi.Escalar(g, Medidas.RadioTabla) - 1f);
                using (GraphicsPath forma = Trazados.Redondeado(new RectangleF(0f, 0f, g.Width, g.Height), radio))
                {
                    Region anterior = g.Region;
                    g.Region = new Region(forma);
                    if (anterior != null)
                    {
                        anterior.Dispose();
                    }
                }
            };

            g.SizeChanged += recortar;
            g.HandleCreated += recortar;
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

            // Fechas, números y montos van en Consolas y en gris secundario.
            if (!string.IsNullOrEmpty(formato) || alineacion == DataGridViewContentAlignment.MiddleRight)
            {
                columna.DefaultCellStyle.Font = Tipografia.Mono;
                columna.DefaultCellStyle.ForeColor = Paleta.TextoSecundario;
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
        /// Colorea el texto de la columna indicada según el estado (sin píldora).
        /// </summary>
        public static void PintarEstado(DataGridView g, string nombreColumna)
        {
            g.CellFormatting += delegate (object sender, DataGridViewCellFormattingEventArgs e)
            {
                if (e.RowIndex < 0 || e.ColumnIndex < 0 ||
                    g.Columns[e.ColumnIndex].Name != nombreColumna)
                {
                    return;
                }

                Color color = ColorDeEstado(Convert.ToString(e.Value));
                e.CellStyle.Font = Tipografia.EtiquetaPequena;
                e.CellStyle.ForeColor = color;
                e.CellStyle.SelectionForeColor = color;
            };
        }

        public static Color ColorDeEstado(string estado)
        {
            switch (estado)
            {
                case "Confirmada":
                case "Activa":
                case "Activo":
                    return Paleta.Secundario;
                case "Completada":
                case "Cliente":
                    return Paleta.Primario;
                case "Cancelada":
                case "Inactiva":
                case "Inactivo":
                    return Paleta.Error;
                case "Administrador":
                    return Paleta.Texto;
                default:
                    return Paleta.TextoSecundario;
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
