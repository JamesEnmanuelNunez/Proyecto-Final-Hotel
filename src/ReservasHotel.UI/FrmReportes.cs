using System;
using System.Collections.Generic;
using System.Drawing;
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
    /// Reportes: filtros, indicadores, detalle y dos gráficos. Los cálculos los hace la BL;
    /// aquí solo se presentan. Un cliente ve únicamente sus propias reservas.
    /// </summary>
    public partial class FrmReportes : FrmModulo
    {
        private const string TodosLosClientes = "Todos los clientes";

        private readonly bool _admin = SesionActual.Instancia.EsAdministrador;
        private bool _cargando = true;

        public FrmReportes()
        {
            InitializeComponent();
            ConfigurarEncabezado();
            ConfigurarFiltros();
            ConfigurarGrid();
            ConfigurarGraficos();

            botonGenerar.Click += delegate { Generar(); };
            botonLimpiar.Click += AlLimpiar;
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
            comboUsuario.Visible = _admin;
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

        private void ConfigurarGraficos()
        {
            // Barras horizontales: reservas por habitación.
            ChartArea areaBarras = new ChartArea("barras");
            areaBarras.BackColor = Color.White;
            areaBarras.AxisX.MajorGrid.Enabled = false;
            areaBarras.AxisX.Interval = 1;
            areaBarras.AxisX.IsReversed = true;
            areaBarras.AxisX.LabelStyle.Font = Tipografia.TextoPequeno;
            areaBarras.AxisX.LabelStyle.ForeColor = Paleta.TextoEtiqueta;
            areaBarras.AxisX.LineColor = Paleta.Borde;
            areaBarras.AxisY.MajorGrid.LineColor = Paleta.GrisSeparador;
            areaBarras.AxisY.LabelStyle.Font = Tipografia.Micro;
            areaBarras.AxisY.LabelStyle.ForeColor = Paleta.TextoSecundario;
            areaBarras.AxisY.LabelStyle.Format = "0";
            areaBarras.AxisY.LineColor = Paleta.Borde;
            chartServicios.ChartAreas.Add(areaBarras);

            Series barras = new Series("Reservas")
            {
                ChartType = SeriesChartType.Bar,
                Color = Paleta.Turquesa,
                IsValueShownAsLabel = true,
                Font = Tipografia.TextoPequeno,
                LabelForeColor = Paleta.TextoTitulo
            };
            barras["PixelPointWidth"] = "20";
            chartServicios.Series.Add(barras);

            // Dona: reservas por estado.
            ChartArea areaDona = new ChartArea("dona");
            areaDona.BackColor = Color.White;
            chartEstados.ChartAreas.Add(areaDona);

            Series dona = new Series("Estados")
            {
                ChartType = SeriesChartType.Doughnut
            };
            dona["DoughnutRadius"] = "55";
            dona["PieLabelStyle"] = "Disabled";
            chartEstados.Series.Add(dona);

            Legend leyenda = new Legend("leyenda")
            {
                Docking = Docking.Bottom,
                Font = Tipografia.TextoPequeno,
                ForeColor = Paleta.TextoEtiqueta,
                BackColor = Color.White
            };
            chartEstados.Legends.Add(leyenda);
            dona.Legend = "leyenda";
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
            ResumenReporte resumen = reporte.Resumen;
            CultureInfo cultura = CultureInfo.CurrentCulture;

            tarjetaTotal.Valor = resumen.Total.ToString(cultura);
            tarjetaCanceladas.Valor = resumen.Canceladas.ToString(cultura);
            tarjetaCanceladas.Nota = resumen.PorcentajeCancelacion.ToString("0.0", cultura) + " % del total";
            tarjetaConfirmadas.Valor = resumen.Confirmadas.ToString(cultura);
            tarjetaConfirmadas.Nota = resumen.Completadas + " completadas";
            tarjetaIngresos.Valor = resumen.Ingresos.ToString(EstiloGrid.FormatoMoneda, cultura);
            tarjetaNoches.Valor = resumen.NochesVendidas.ToString(cultura);

            bool hayDatos = resumen.Total > 0;
            gridReporte.Visible = hayDatos;
            lblSinDatos.Visible = !hayDatos;
            gridReporte.DataSource = reporte.Detalle;
            gridReporte.ClearSelection();

            LlenarBarras(reporte.ReservasPorServicio, hayDatos);
            LlenarDona(reporte.ReservasPorEstado, resumen.Total);
        }

        private void LlenarBarras(List<DatoAgrupado> datos, bool hayDatos)
        {
            Series serie = chartServicios.Series["Reservas"];
            serie.Points.Clear();
            chartServicios.Titles.Clear();

            foreach (DatoAgrupado dato in datos)
            {
                serie.Points.AddXY(dato.Clave, dato.Cantidad);
            }

            int maximo = datos.Count == 0 ? 0 : datos.Max(d => d.Cantidad);
            Axis ejeY = chartServicios.ChartAreas["barras"].AxisY;
            ejeY.Minimum = 0;
            ejeY.Interval = maximo <= 6 ? 1 : double.NaN;

            if (!hayDatos)
            {
                AgregarAvisoSinDatos(chartServicios);
            }
        }

        private void LlenarDona(List<DatoAgrupado> datos, int total)
        {
            Series serie = chartEstados.Series["Estados"];
            serie.Points.Clear();
            chartEstados.Titles.Clear();

            if (total == 0)
            {
                AgregarAvisoSinDatos(chartEstados);
                return;
            }

            foreach (DatoAgrupado dato in datos.Where(d => d.Cantidad > 0))
            {
                decimal porcentaje = dato.Cantidad * 100m / total;
                int indice = serie.Points.AddXY(dato.Clave, dato.Cantidad);
                DataPoint punto = serie.Points[indice];
                punto.Color = EstiloGrid.ColorDeEstado(dato.Clave);
                punto.BorderColor = Color.White;
                punto.BorderWidth = 2;
                punto.LegendText = dato.Clave + ": " + dato.Cantidad + " (" +
                    porcentaje.ToString("0", CultureInfo.CurrentCulture) + " %)";
            }
        }

        private static void AgregarAvisoSinDatos(Chart grafico)
        {
            Title aviso = new Title("Sin datos para los filtros seleccionados")
            {
                Docking = Docking.Top,
                Font = Tipografia.Texto,
                ForeColor = Paleta.TextoSecundario
            };
            grafico.Titles.Add(aviso);
        }
    }
}
