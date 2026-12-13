using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Text;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using ReservasHotel.BL;
using ReservasHotel.Entities;
using ReservasHotel.UI.Controles;

namespace ReservasHotel.UI
{
    /// <summary>
    /// Reportes: filtros, indicadores, detalle y dos resúmenes visuales. Los cálculos los hace la BL;
    /// aquí solo se presentan. Un cliente ve únicamente sus propias reservas.
    /// </summary>
    public partial class FrmReportes : FrmModulo
    {
        private const string TodosLosClientes = "Todos los clientes";

        private readonly bool _admin = SesionActual.Instancia.EsAdministrador;
        private bool _cargando = true;
        private ReporteHotel _ultimo;

        public FrmReportes()
        {
            InitializeComponent();
            ConfigurarEncabezado();
            ConfigurarFiltros();
            ConfigurarGrid();
            ConfigurarGraficoEstados();
            encabezado.Acciones.Controls.Add(botonExportar);

            botonExportar.Click += AlExportar;
            botonGenerar.Click += delegate { Generar(); };
            botonLimpiar.Click += AlLimpiar;
        }

        private void ConfigurarGraficoEstados()
        {
            chartEstados.BackColor = Paleta.Superficie;
            chartEstados.BorderlineDashStyle = ChartDashStyle.NotSet;
            chartEstados.BorderlineWidth = 0;

            ChartArea area = new ChartArea("estados");
            area.BackColor = Color.Transparent;
            area.BorderDashStyle = ChartDashStyle.NotSet;
            area.ShadowOffset = 0;
            chartEstados.ChartAreas.Add(area);

            Series serie = new Series("Estados")
            {
                ChartType = SeriesChartType.Doughnut,
                ChartArea = "estados",
                IsValueShownAsLabel = false,
                Label = "#PERCENT{P0}",
                LabelForeColor = Paleta.Texto,
                Font = Tipografia.EtiquetaPequena,
                BorderColor = Paleta.Superficie,
                BorderWidth = Dpi.Escalar(chartEstados, 2),
                ShadowOffset = 0,
                LegendText = "#VALX (#VALY)",
                Legend = "leyenda"
            };
            serie["DoughnutRadius"] = "55";
            serie["PieLabelStyle"] = "Inside";
            chartEstados.Series.Add(serie);

            Legend leyenda = new Legend("leyenda")
            {
                Docking = Docking.Right,
                Alignment = StringAlignment.Center,
                Font = Tipografia.TextoPequeno,
                ForeColor = Paleta.TextoSecundario,
                BackColor = Color.Transparent
            };
            chartEstados.Legends.Add(leyenda);
        }

        private void ConfigurarEncabezado()
        {
            if (!_admin)
            {
                encabezado.Titulo = "Mis reportes";
                encabezado.Subtitulo = "Indicadores y detalle de sus reservas";
            }
        }

        private void ConfigurarFiltros()
        {
            comboEstado.Items.AddRange(new object[]
            {
                "Todos los estados", "Confirmada", "Cancelada", "Completada"
            });
            comboEstado.SelectedIndex = 0;

            RestablecerFechas();

            lblUsuario.Visible = _admin;
            marcoUsuario.Visible = _admin;
        }

        private void RestablecerFechas()
        {
            // Sin marcar = sin límite. Los valores sirven de punto de partida al marcar.
            dtpDesde.Value = DateTime.Today.AddMonths(-2);
            dtpHasta.Value = DateTime.Today.AddMonths(2);
            dtpDesde.Checked = false;
            dtpHasta.Checked = false;
        }

        private void ConfigurarGrid()
        {
            EstiloGrid.Aplicar(gridReporte, false);
            EstiloGrid.Columna(gridReporte, "IdReserva", "#", 7);
            EstiloGrid.Columna(gridReporte, "Servicio", "Habitación", 22);
            if (_admin)
            {
                EstiloGrid.Columna(gridReporte, "Cliente", "Cliente", 20);
            }

            EstiloGrid.Columna(gridReporte, "FechaHora", "Entrada", EstiloGrid.FormatoFecha, 15);
            EstiloGrid.Columna(gridReporte, "FechaHoraFin", "Salida", EstiloGrid.FormatoFecha, 15);
            EstiloGrid.Columna(gridReporte, "Ingreso", "Ingreso", EstiloGrid.FormatoMoneda, 15,
                DataGridViewContentAlignment.MiddleRight);
            EstiloGrid.Columna(gridReporte, "Estado", "Estado", 16);
            EstiloGrid.PintarEstado(gridReporte, "Estado");
        }

        public override void Recargar()
        {
            _cargando = true;
            try
            {
                CargarClientes();
            }
            finally
            {
                _cargando = false;
            }

            Generar();
        }

        private void CargarClientes()
        {
            if (!_admin)
            {
                return;
            }

            // Todos los clientes, incluso desactivados: sus reservas siguen en el historial.
            ResultadoOperacion<List<Usuario>> resultado =
                Llamar(() => new UsuarioService().Listar(null, "Cliente", null));

            if (resultado == null)
            {
                return;
            }

            if (!resultado.Exito)
            {
                Mensajes.Mostrar(this, resultado);
                return;
            }

            Usuario anterior = comboUsuario.SelectedItem as Usuario;
            List<Usuario> opciones = new List<Usuario>();
            opciones.Add(new Usuario { IdUsuario = 0, Nombre = TodosLosClientes });
            opciones.AddRange(resultado.Datos);

            comboUsuario.DataSource = null;
            comboUsuario.DisplayMember = "Nombre";
            comboUsuario.DataSource = opciones;
            if (anterior != null)
            {
                Usuario igual = opciones.FirstOrDefault(u => u.IdUsuario == anterior.IdUsuario);
                if (igual != null)
                {
                    comboUsuario.SelectedItem = igual;
                }
            }
        }

        private void AlLimpiar(object sender, EventArgs e)
        {
            RestablecerFechas();
            comboEstado.SelectedIndex = 0;
            if (comboUsuario.Items.Count > 0)
            {
                comboUsuario.SelectedIndex = 0;
            }

            Generar();
        }

        private void Generar()
        {
            if (_cargando)
            {
                return;
            }

            DateTime? desde = dtpDesde.Checked ? (DateTime?)dtpDesde.Value.Date : null;
            DateTime? hasta = dtpHasta.Checked ? (DateTime?)dtpHasta.Value.Date : null;

            int? idUsuario = null;
            Usuario cliente = comboUsuario.SelectedItem as Usuario;
            if (_admin && cliente != null && cliente.IdUsuario > 0)
            {
                idUsuario = cliente.IdUsuario;
            }

            string estado = comboEstado.SelectedIndex > 0
                ? Convert.ToString(comboEstado.SelectedItem)
                : null;

            ResultadoOperacion<ReporteHotel> resultado =
                Llamar(() => new ReporteService().Consultar(idUsuario, desde, hasta, estado));

            if (resultado == null)
            {
                return;
            }

            if (!resultado.Exito)
            {
                Mensajes.Mostrar(this, resultado);
                return;
            }

            Mostrar(resultado.Datos);
        }

        private void Mostrar(ReporteHotel reporte)
        {
            _ultimo = reporte;
            ResumenReporte resumen = reporte.Resumen;
            CultureInfo cultura = CultureInfo.CurrentCulture;
            int efectivas = resumen.Confirmadas + resumen.Completadas;
            decimal promedio = efectivas > 0 ? resumen.Ingresos / efectivas : 0m;

            tarjetaIngresos.Valor = resumen.Ingresos.ToString(EstiloGrid.FormatoMoneda, cultura);
            tarjetaIngresos.Nota = resumen.Confirmadas + (resumen.Confirmadas == 1 ? " confirmada" : " confirmadas") +
                " · " + resumen.Completadas + (resumen.Completadas == 1 ? " completada" : " completadas");
            tarjetaNoches.Valor = resumen.NochesVendidas.ToString(cultura);
            tarjetaNoches.Nota = efectivas + (efectivas == 1 ? " reserva efectiva" : " reservas efectivas");
            tarjetaCancelacion.Valor = resumen.PorcentajeCancelacion.ToString("0.0", cultura) + " %";
            tarjetaCancelacion.Nota = resumen.Canceladas + " de " + resumen.Total + (resumen.Total == 1 ? " reserva" : " reservas");
            tarjetaPromedio.Valor = promedio.ToString(EstiloGrid.FormatoMoneda, cultura);
            tarjetaPromedio.Nota = "por reserva efectiva";

            bool hayDatos = resumen.Total > 0;
            gridReporte.Visible = hayDatos;
            lblSinDatos.Visible = !hayDatos;
            gridReporte.DataSource = reporte.Detalle;
            gridReporte.ClearSelection();
            lblContadorDetalle.Text = resumen.Total + (resumen.Total == 1 ? " reserva" : " reservas");

            barrasIngresos.Cargar(reporte.ReservasPorServicio
                .Where(d => d.Ingreso > 0m)
                .OrderByDescending(d => d.Ingreso)
                .Select(d => new KeyValuePair<string, decimal>(d.Clave, d.Ingreso)));

            chartEstados.Visible = hayDatos;
            Series dona = chartEstados.Series["Estados"];
            dona.Points.Clear();
            if (hayDatos)
            {
                foreach (DatoAgrupado d in reporte.ReservasPorEstado.Where(x => x.Cantidad > 0))
                {
                    int i = dona.Points.AddXY(d.Clave, d.Cantidad);
                    dona.Points[i].Color = ColorEstado(d.Clave);
                }
            }

            lblSubEstados.Text = "Desglose de " + (resumen.Total == 1 ? "la reserva registrada" : "las " + resumen.Total + " reservas registradas");
            MostrarEstado(lblEstConfirmadasCantidad, lblEstConfirmadasPorcentaje, resumen.Confirmadas, resumen.Total);
            MostrarEstado(lblEstCompletadasCantidad, lblEstCompletadasPorcentaje, resumen.Completadas, resumen.Total);
            MostrarEstado(lblEstCanceladasCantidad, lblEstCanceladasPorcentaje, resumen.Canceladas, resumen.Total);
        }

        private static Color ColorEstado(string estado)
        {
            switch (estado)
            {
                case "Confirmada": return Paleta.Secundario;
                case "Completada": return Paleta.Primario;
                default: return Paleta.Error;
            }
        }

        private static void MostrarEstado(Label cantidad, Label porcentaje, int valor, int total)
        {
            decimal pct = total > 0 ? valor * 100m / total : 0m;
            cantidad.Text = valor.ToString(CultureInfo.CurrentCulture);
            porcentaje.Text = pct.ToString("0.0", CultureInfo.CurrentCulture) + " %";
        }

        // ---- Exportación ----------------------------------------------------------------

        private void AlExportar(object sender, EventArgs e)
        {
            if (_ultimo == null || _ultimo.Detalle == null || _ultimo.Detalle.Rows.Count == 0)
            {
                Mensajes.Aviso(FindForm(), "No hay datos para exportar con los filtros seleccionados.");
                return;
            }

            using (SaveFileDialog dialogo = new SaveFileDialog())
            {
                dialogo.Title = "Exportar resumen";
                dialogo.Filter = "Archivo CSV (*.csv)|*.csv";
                dialogo.DefaultExt = "csv";
                dialogo.AddExtension = true;
                dialogo.FileName = "reporte-claria-" + DateTime.Today.ToString("yyyyMMdd", CultureInfo.InvariantCulture) + ".csv";
                if (dialogo.ShowDialog(FindForm()) != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    File.WriteAllText(dialogo.FileName, ConstruirCsv(_ultimo.Detalle), new UTF8Encoding(true));
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("No se pudo exportar el reporte: " + ex);
                    Mensajes.Error(FindForm(), "No se pudo guardar el archivo. Verifique la ubicación e intente de nuevo.");
                    return;
                }

                Mensajes.Info(FindForm(), "Resumen exportado correctamente.");
            }
        }

        private string ConstruirCsv(DataTable detalle)
        {
            // Mismas columnas que el grid, con sus encabezados.
            List<DataGridViewColumn> columnas = gridReporte.Columns.Cast<DataGridViewColumn>()
                .Where(c => detalle.Columns.Contains(c.DataPropertyName))
                .ToList();

            StringBuilder csv = new StringBuilder();
            csv.AppendLine(string.Join(",", columnas.Select(c => Escapar(c.HeaderText))));

            foreach (DataRow fila in detalle.Rows)
            {
                csv.AppendLine(string.Join(",", columnas.Select(c => Escapar(Formatear(fila[c.DataPropertyName])))));
            }

            return csv.ToString();
        }

        private static string Formatear(object valor)
        {
            if (valor == null || valor == DBNull.Value)
            {
                return string.Empty;
            }

            if (valor is DateTime)
            {
                return ((DateTime)valor).ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
            }

            if (valor is decimal)
            {
                return ((decimal)valor).ToString("0.00", CultureInfo.InvariantCulture);
            }

            return Convert.ToString(valor, CultureInfo.InvariantCulture);
        }

        private static string Escapar(string texto)
        {
            if (texto.IndexOfAny(new[] { ',', '"', '\r', '\n' }) < 0)
            {
                return texto;
            }

            return "\"" + texto.Replace("\"", "\"\"") + "\"";
        }
    }
}
