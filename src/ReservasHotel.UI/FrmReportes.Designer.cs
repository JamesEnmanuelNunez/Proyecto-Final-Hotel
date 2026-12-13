namespace ReservasHotel.UI
{
    partial class FrmReportes
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Código generado por el diseñador

        private void InitializeComponent()
        {
            this.panelCuerpo = new System.Windows.Forms.Panel();
            this.panelGrid = new ReservasHotel.UI.Controles.PanelRedondeado();
            this.marcoGrid = new ReservasHotel.UI.Controles.PanelRedondeado();
            this.gridReporte = new System.Windows.Forms.DataGridView();
            this.lblSinDatos = new System.Windows.Forms.Label();
            this.panelTituloDetalle = new System.Windows.Forms.Panel();
            this.lblContadorDetalle = new System.Windows.Forms.Label();
            this.lblTituloDetalle = new System.Windows.Forms.Label();
            this.espaciador3 = new System.Windows.Forms.Panel();
            this.tablaGraficos = new System.Windows.Forms.TableLayoutPanel();
            this.panelBarras = new ReservasHotel.UI.Controles.PanelRedondeado();
            this.hostBarras = new System.Windows.Forms.Panel();
            this.barrasIngresos = new ReservasHotel.UI.Controles.BarrasProgreso();
            this.lblSubBarras = new System.Windows.Forms.Label();
            this.lblTituloBarras = new System.Windows.Forms.Label();
            this.panelEstados = new ReservasHotel.UI.Controles.PanelRedondeado();
            this.tablaEstados = new System.Windows.Forms.TableLayoutPanel();
            this.chartEstados = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.cajaConfirmadas = new ReservasHotel.UI.Controles.PanelRedondeado();
            this.lblEstConfirmadasPorcentaje = new System.Windows.Forms.Label();
            this.lblEstConfirmadasCantidad = new System.Windows.Forms.Label();
            this.lblEstConfirmadasNombre = new System.Windows.Forms.Label();
            this.cajaCompletadas = new ReservasHotel.UI.Controles.PanelRedondeado();
            this.lblEstCompletadasPorcentaje = new System.Windows.Forms.Label();
            this.lblEstCompletadasCantidad = new System.Windows.Forms.Label();
            this.lblEstCompletadasNombre = new System.Windows.Forms.Label();
            this.cajaCanceladas = new ReservasHotel.UI.Controles.PanelRedondeado();
            this.lblEstCanceladasPorcentaje = new System.Windows.Forms.Label();
            this.lblEstCanceladasCantidad = new System.Windows.Forms.Label();
            this.lblEstCanceladasNombre = new System.Windows.Forms.Label();
            this.lblSubEstados = new System.Windows.Forms.Label();
            this.lblTituloEstados = new System.Windows.Forms.Label();
            this.espaciador2 = new System.Windows.Forms.Panel();
            this.tablaTarjetas = new System.Windows.Forms.TableLayoutPanel();
            this.tarjetaIngresos = new ReservasHotel.UI.Controles.TarjetaIndicador();
            this.tarjetaNoches = new ReservasHotel.UI.Controles.TarjetaIndicador();
            this.tarjetaCancelacion = new ReservasHotel.UI.Controles.TarjetaIndicador();
            this.tarjetaPromedio = new ReservasHotel.UI.Controles.TarjetaIndicador();
            this.espaciador1 = new System.Windows.Forms.Panel();
            this.panelFiltros = new ReservasHotel.UI.Controles.PanelRedondeado();
            this.botonLimpiar = new ReservasHotel.UI.Controles.Boton();
            this.botonGenerar = new ReservasHotel.UI.Controles.Boton();
            this.marcoEstado = new ReservasHotel.UI.Controles.MarcoEntrada();
            this.comboEstado = new System.Windows.Forms.ComboBox();
            this.lblEstado = new ReservasHotel.UI.Controles.EtiquetaCampo();
            this.marcoUsuario = new ReservasHotel.UI.Controles.MarcoEntrada();
            this.comboUsuario = new System.Windows.Forms.ComboBox();
            this.lblUsuario = new ReservasHotel.UI.Controles.EtiquetaCampo();
            this.marcoHasta = new ReservasHotel.UI.Controles.MarcoEntrada();
            this.dtpHasta = new System.Windows.Forms.DateTimePicker();
            this.lblHasta = new ReservasHotel.UI.Controles.EtiquetaCampo();
            this.marcoDesde = new ReservasHotel.UI.Controles.MarcoEntrada();
            this.dtpDesde = new System.Windows.Forms.DateTimePicker();
            this.lblDesde = new ReservasHotel.UI.Controles.EtiquetaCampo();
            this.encabezado = new ReservasHotel.UI.Controles.EncabezadoModulo();
            this.botonExportar = new ReservasHotel.UI.Controles.Boton();
            ((System.ComponentModel.ISupportInitialize)(this.chartEstados)).BeginInit();
            this.panelCuerpo.SuspendLayout();
            this.panelGrid.SuspendLayout();
            this.marcoGrid.SuspendLayout();
            this.panelTituloDetalle.SuspendLayout();
            this.tablaGraficos.SuspendLayout();
            this.panelBarras.SuspendLayout();
            this.hostBarras.SuspendLayout();
            this.panelEstados.SuspendLayout();
            this.tablaEstados.SuspendLayout();
            this.cajaConfirmadas.SuspendLayout();
            this.cajaCompletadas.SuspendLayout();
            this.cajaCanceladas.SuspendLayout();
            this.tablaTarjetas.SuspendLayout();
            this.panelFiltros.SuspendLayout();
            this.marcoEstado.SuspendLayout();
            this.marcoUsuario.SuspendLayout();
            this.marcoHasta.SuspendLayout();
            this.marcoDesde.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridReporte)).BeginInit();
            this.SuspendLayout();
            //
            // panelCuerpo
            //
            this.panelCuerpo.AutoScroll = true;
            this.panelCuerpo.AutoScrollMinSize = new System.Drawing.Size(0, 1040);
            this.panelCuerpo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCuerpo.Name = "panelCuerpo";
            this.panelCuerpo.Padding = new System.Windows.Forms.Padding(24);
            this.panelCuerpo.TabIndex = 1;
            this.panelCuerpo.Controls.Add(this.panelGrid);
            this.panelCuerpo.Controls.Add(this.espaciador3);
            this.panelCuerpo.Controls.Add(this.tablaGraficos);
            this.panelCuerpo.Controls.Add(this.espaciador2);
            this.panelCuerpo.Controls.Add(this.tablaTarjetas);
            this.panelCuerpo.Controls.Add(this.espaciador1);
            this.panelCuerpo.Controls.Add(this.panelFiltros);
            //
            // panelGrid
            //
            this.panelGrid.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelGrid.Name = "panelGrid";
            this.panelGrid.Padding = new System.Windows.Forms.Padding(24);
            this.panelGrid.Size = new System.Drawing.Size(999, 380);
            this.panelGrid.TabIndex = 6;
            this.panelGrid.Controls.Add(this.marcoGrid);
            this.panelGrid.Controls.Add(this.panelTituloDetalle);
            //
            // marcoGrid
            //
            this.marcoGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.marcoGrid.Name = "marcoGrid";
            this.marcoGrid.Padding = new System.Windows.Forms.Padding(1);
            this.marcoGrid.Radio = 12;
            this.marcoGrid.TabIndex = 1;
            this.marcoGrid.Controls.Add(this.gridReporte);
            this.marcoGrid.Controls.Add(this.lblSinDatos);
            //
            // gridReporte
            //
            this.gridReporte.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridReporte.Name = "gridReporte";
            this.gridReporte.TabIndex = 0;
            //
            // lblSinDatos
            //
            this.lblSinDatos.Font = ReservasHotel.UI.Controles.Tipografia.Texto;
            this.lblSinDatos.ForeColor = ReservasHotel.UI.Controles.Paleta.TextoSecundario;
            this.lblSinDatos.Name = "lblSinDatos";
            this.lblSinDatos.TabIndex = 1;
            this.lblSinDatos.Text = "Sin datos para los filtros seleccionados.";
            this.lblSinDatos.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblSinDatos.Visible = false;
            this.lblSinDatos.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // panelTituloDetalle
            //
            this.panelTituloDetalle.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTituloDetalle.Name = "panelTituloDetalle";
            this.panelTituloDetalle.Size = new System.Drawing.Size(100, 48);
            this.panelTituloDetalle.TabIndex = 0;
            this.panelTituloDetalle.Controls.Add(this.lblContadorDetalle);
            this.panelTituloDetalle.Controls.Add(this.lblTituloDetalle);
            //
            // lblContadorDetalle
            //
            this.lblContadorDetalle.Font = ReservasHotel.UI.Controles.Tipografia.TextoPequeno;
            this.lblContadorDetalle.ForeColor = ReservasHotel.UI.Controles.Paleta.TextoSecundario;
            this.lblContadorDetalle.Location = new System.Drawing.Point(600, 0);
            this.lblContadorDetalle.Name = "lblContadorDetalle";
            this.lblContadorDetalle.Size = new System.Drawing.Size(200, 30);
            this.lblContadorDetalle.TabIndex = 1;
            this.lblContadorDetalle.Text = "0 reservas";
            this.lblContadorDetalle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblContadorDetalle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            //
            // lblTituloDetalle
            //
            this.lblTituloDetalle.Font = ReservasHotel.UI.Controles.Tipografia.Subtitulo;
            this.lblTituloDetalle.ForeColor = ReservasHotel.UI.Controles.Paleta.Texto;
            this.lblTituloDetalle.Location = new System.Drawing.Point(0, 0);
            this.lblTituloDetalle.Name = "lblTituloDetalle";
            this.lblTituloDetalle.Size = new System.Drawing.Size(400, 30);
            this.lblTituloDetalle.TabIndex = 0;
            this.lblTituloDetalle.Text = "Detalle de reservas";
            this.lblTituloDetalle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // espaciador3
            //
            this.espaciador3.Dock = System.Windows.Forms.DockStyle.Top;
            this.espaciador3.Name = "espaciador3";
            this.espaciador3.Size = new System.Drawing.Size(100, 24);
            this.espaciador3.TabIndex = 5;
            //
            // tablaGraficos
            //
            this.tablaGraficos.ColumnCount = 2;
            this.tablaGraficos.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58.33F));
            this.tablaGraficos.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 41.67F));
            this.tablaGraficos.Dock = System.Windows.Forms.DockStyle.Top;
            this.tablaGraficos.Name = "tablaGraficos";
            this.tablaGraficos.RowCount = 1;
            this.tablaGraficos.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tablaGraficos.Size = new System.Drawing.Size(999, 520);
            this.tablaGraficos.TabIndex = 4;
            this.tablaGraficos.Controls.Add(this.panelBarras, 0, 0);
            this.tablaGraficos.Controls.Add(this.panelEstados, 1, 0);
            //
            // panelBarras
            //
            this.panelBarras.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBarras.Margin = new System.Windows.Forms.Padding(0, 0, 24, 0);
            this.panelBarras.Name = "panelBarras";
            this.panelBarras.Padding = new System.Windows.Forms.Padding(24, 80, 24, 24);
            this.panelBarras.TabIndex = 0;
            this.panelBarras.Controls.Add(this.hostBarras);
            this.panelBarras.Controls.Add(this.lblSubBarras);
            this.panelBarras.Controls.Add(this.lblTituloBarras);
            //
            // hostBarras
            //
            this.hostBarras.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hostBarras.Name = "hostBarras";
            this.hostBarras.Padding = new System.Windows.Forms.Padding(0, 16, 0, 0);
            this.hostBarras.TabIndex = 0;
            this.hostBarras.Controls.Add(this.barrasIngresos);
            //
            // barrasIngresos
            //
            this.barrasIngresos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.barrasIngresos.Name = "barrasIngresos";
            this.barrasIngresos.TabIndex = 2;
            //
            // lblSubBarras
            //
            this.lblSubBarras.Font = ReservasHotel.UI.Controles.Tipografia.TextoPequeno;
            this.lblSubBarras.ForeColor = ReservasHotel.UI.Controles.Paleta.TextoSecundario;
            this.lblSubBarras.Location = new System.Drawing.Point(24, 56);
            this.lblSubBarras.Name = "lblSubBarras";
            this.lblSubBarras.Size = new System.Drawing.Size(400, 20);
            this.lblSubBarras.TabIndex = 1;
            this.lblSubBarras.Text = "Gráfico de barras: ingresos acumulados por espacio reservable";
            this.lblSubBarras.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblTituloBarras
            //
            this.lblTituloBarras.Font = ReservasHotel.UI.Controles.Tipografia.Subtitulo;
            this.lblTituloBarras.ForeColor = ReservasHotel.UI.Controles.Paleta.Texto;
            this.lblTituloBarras.Location = new System.Drawing.Point(24, 24);
            this.lblTituloBarras.Name = "lblTituloBarras";
            this.lblTituloBarras.Size = new System.Drawing.Size(400, 30);
            this.lblTituloBarras.TabIndex = 0;
            this.lblTituloBarras.Text = "Ingresos por habitación";
            this.lblTituloBarras.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // panelEstados
            //
            this.panelEstados.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelEstados.Name = "panelEstados";
            this.panelEstados.Padding = new System.Windows.Forms.Padding(24, 92, 24, 24);
            this.panelEstados.TabIndex = 1;
            this.panelEstados.Controls.Add(this.tablaEstados);
            this.panelEstados.Controls.Add(this.chartEstados);
            this.panelEstados.Controls.Add(this.lblSubEstados);
            this.panelEstados.Controls.Add(this.lblTituloEstados);
            //
            // tablaEstados
            //
            this.tablaEstados.ColumnCount = 1;
            this.tablaEstados.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tablaEstados.Dock = System.Windows.Forms.DockStyle.Top;
            this.tablaEstados.Name = "tablaEstados";
            this.tablaEstados.RowCount = 3;
            this.tablaEstados.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 64F));
            this.tablaEstados.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 64F));
            this.tablaEstados.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 64F));
            this.tablaEstados.Size = new System.Drawing.Size(368, 192);
            this.tablaEstados.TabIndex = 2;
            this.tablaEstados.Controls.Add(this.cajaConfirmadas, 0, 0);
            this.tablaEstados.Controls.Add(this.cajaCompletadas, 0, 1);
            this.tablaEstados.Controls.Add(this.cajaCanceladas, 0, 2);
            //
            // chartEstados
            //
            this.chartEstados.BackColor = ReservasHotel.UI.Controles.Paleta.Superficie;
            this.chartEstados.BorderlineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.NotSet;
            this.chartEstados.Dock = System.Windows.Forms.DockStyle.Top;
            this.chartEstados.Name = "chartEstados";
            this.chartEstados.Size = new System.Drawing.Size(368, 200);
            this.chartEstados.TabIndex = 3;
            //
            // cajaConfirmadas
            //
            this.cajaConfirmadas.ColorRelleno = ReservasHotel.UI.Controles.Paleta.SuperficieBaja;
            this.cajaConfirmadas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cajaConfirmadas.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.cajaConfirmadas.Name = "cajaConfirmadas";
            this.cajaConfirmadas.Radio = 12;
            this.cajaConfirmadas.TabIndex = 0;
            this.cajaConfirmadas.Controls.Add(this.lblEstConfirmadasPorcentaje);
            this.cajaConfirmadas.Controls.Add(this.lblEstConfirmadasCantidad);
            this.cajaConfirmadas.Controls.Add(this.lblEstConfirmadasNombre);
            //
            // lblEstConfirmadasPorcentaje
            //
            this.lblEstConfirmadasPorcentaje.Font = ReservasHotel.UI.Controles.Tipografia.Mono;
            this.lblEstConfirmadasPorcentaje.ForeColor = ReservasHotel.UI.Controles.Paleta.TextoSecundario;
            this.lblEstConfirmadasPorcentaje.Name = "lblEstConfirmadasPorcentaje";
            this.lblEstConfirmadasPorcentaje.Size = new System.Drawing.Size(74, 56);
            this.lblEstConfirmadasPorcentaje.TabIndex = 2;
            this.lblEstConfirmadasPorcentaje.Text = "0.0 %";
            this.lblEstConfirmadasPorcentaje.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblEstConfirmadasPorcentaje.Location = new System.Drawing.Point(278, 0);
            this.lblEstConfirmadasPorcentaje.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            //
            // lblEstConfirmadasCantidad
            //
            this.lblEstConfirmadasCantidad.Font = ReservasHotel.UI.Controles.Tipografia.Subtitulo;
            this.lblEstConfirmadasCantidad.ForeColor = ReservasHotel.UI.Controles.Paleta.Texto;
            this.lblEstConfirmadasCantidad.Name = "lblEstConfirmadasCantidad";
            this.lblEstConfirmadasCantidad.Size = new System.Drawing.Size(44, 56);
            this.lblEstConfirmadasCantidad.TabIndex = 1;
            this.lblEstConfirmadasCantidad.Text = "0";
            this.lblEstConfirmadasCantidad.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblEstConfirmadasCantidad.Location = new System.Drawing.Point(230, 0);
            this.lblEstConfirmadasCantidad.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            //
            // lblEstConfirmadasNombre
            //
            this.lblEstConfirmadasNombre.Font = ReservasHotel.UI.Controles.Tipografia.EtiquetaPequena;
            this.lblEstConfirmadasNombre.ForeColor = ReservasHotel.UI.Controles.Paleta.Secundario;
            this.lblEstConfirmadasNombre.Location = new System.Drawing.Point(16, 0);
            this.lblEstConfirmadasNombre.Name = "lblEstConfirmadasNombre";
            this.lblEstConfirmadasNombre.Size = new System.Drawing.Size(140, 56);
            this.lblEstConfirmadasNombre.TabIndex = 0;
            this.lblEstConfirmadasNombre.Text = "Confirmadas";
            this.lblEstConfirmadasNombre.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // cajaCompletadas
            //
            this.cajaCompletadas.ColorRelleno = ReservasHotel.UI.Controles.Paleta.SuperficieBaja;
            this.cajaCompletadas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cajaCompletadas.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.cajaCompletadas.Name = "cajaCompletadas";
            this.cajaCompletadas.Radio = 12;
            this.cajaCompletadas.TabIndex = 1;
            this.cajaCompletadas.Controls.Add(this.lblEstCompletadasPorcentaje);
            this.cajaCompletadas.Controls.Add(this.lblEstCompletadasCantidad);
            this.cajaCompletadas.Controls.Add(this.lblEstCompletadasNombre);
            //
            // lblEstCompletadasPorcentaje
            //
            this.lblEstCompletadasPorcentaje.Font = ReservasHotel.UI.Controles.Tipografia.Mono;
            this.lblEstCompletadasPorcentaje.ForeColor = ReservasHotel.UI.Controles.Paleta.TextoSecundario;
            this.lblEstCompletadasPorcentaje.Name = "lblEstCompletadasPorcentaje";
            this.lblEstCompletadasPorcentaje.Size = new System.Drawing.Size(74, 56);
            this.lblEstCompletadasPorcentaje.TabIndex = 2;
            this.lblEstCompletadasPorcentaje.Text = "0.0 %";
            this.lblEstCompletadasPorcentaje.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblEstCompletadasPorcentaje.Location = new System.Drawing.Point(278, 0);
            this.lblEstCompletadasPorcentaje.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            //
            // lblEstCompletadasCantidad
            //
            this.lblEstCompletadasCantidad.Font = ReservasHotel.UI.Controles.Tipografia.Subtitulo;
            this.lblEstCompletadasCantidad.ForeColor = ReservasHotel.UI.Controles.Paleta.Texto;
            this.lblEstCompletadasCantidad.Name = "lblEstCompletadasCantidad";
            this.lblEstCompletadasCantidad.Size = new System.Drawing.Size(44, 56);
            this.lblEstCompletadasCantidad.TabIndex = 1;
            this.lblEstCompletadasCantidad.Text = "0";
            this.lblEstCompletadasCantidad.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblEstCompletadasCantidad.Location = new System.Drawing.Point(230, 0);
            this.lblEstCompletadasCantidad.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            //
            // lblEstCompletadasNombre
            //
            this.lblEstCompletadasNombre.Font = ReservasHotel.UI.Controles.Tipografia.EtiquetaPequena;
            this.lblEstCompletadasNombre.ForeColor = ReservasHotel.UI.Controles.Paleta.Primario;
            this.lblEstCompletadasNombre.Location = new System.Drawing.Point(16, 0);
            this.lblEstCompletadasNombre.Name = "lblEstCompletadasNombre";
            this.lblEstCompletadasNombre.Size = new System.Drawing.Size(140, 56);
            this.lblEstCompletadasNombre.TabIndex = 0;
            this.lblEstCompletadasNombre.Text = "Completadas";
            this.lblEstCompletadasNombre.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // cajaCanceladas
            //
            this.cajaCanceladas.ColorRelleno = ReservasHotel.UI.Controles.Paleta.SuperficieBaja;
            this.cajaCanceladas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cajaCanceladas.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.cajaCanceladas.Name = "cajaCanceladas";
            this.cajaCanceladas.Radio = 12;
            this.cajaCanceladas.TabIndex = 2;
            this.cajaCanceladas.Controls.Add(this.lblEstCanceladasPorcentaje);
            this.cajaCanceladas.Controls.Add(this.lblEstCanceladasCantidad);
            this.cajaCanceladas.Controls.Add(this.lblEstCanceladasNombre);
            //
            // lblEstCanceladasPorcentaje
            //
            this.lblEstCanceladasPorcentaje.Font = ReservasHotel.UI.Controles.Tipografia.Mono;
            this.lblEstCanceladasPorcentaje.ForeColor = ReservasHotel.UI.Controles.Paleta.TextoSecundario;
            this.lblEstCanceladasPorcentaje.Name = "lblEstCanceladasPorcentaje";
            this.lblEstCanceladasPorcentaje.Size = new System.Drawing.Size(74, 56);
            this.lblEstCanceladasPorcentaje.TabIndex = 2;
            this.lblEstCanceladasPorcentaje.Text = "0.0 %";
            this.lblEstCanceladasPorcentaje.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblEstCanceladasPorcentaje.Location = new System.Drawing.Point(278, 0);
            this.lblEstCanceladasPorcentaje.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            //
            // lblEstCanceladasCantidad
            //
            this.lblEstCanceladasCantidad.Font = ReservasHotel.UI.Controles.Tipografia.Subtitulo;
            this.lblEstCanceladasCantidad.ForeColor = ReservasHotel.UI.Controles.Paleta.Texto;
            this.lblEstCanceladasCantidad.Name = "lblEstCanceladasCantidad";
            this.lblEstCanceladasCantidad.Size = new System.Drawing.Size(44, 56);
            this.lblEstCanceladasCantidad.TabIndex = 1;
            this.lblEstCanceladasCantidad.Text = "0";
            this.lblEstCanceladasCantidad.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblEstCanceladasCantidad.Location = new System.Drawing.Point(230, 0);
            this.lblEstCanceladasCantidad.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            //
            // lblEstCanceladasNombre
            //
            this.lblEstCanceladasNombre.Font = ReservasHotel.UI.Controles.Tipografia.EtiquetaPequena;
            this.lblEstCanceladasNombre.ForeColor = ReservasHotel.UI.Controles.Paleta.Error;
            this.lblEstCanceladasNombre.Location = new System.Drawing.Point(16, 0);
            this.lblEstCanceladasNombre.Name = "lblEstCanceladasNombre";
            this.lblEstCanceladasNombre.Size = new System.Drawing.Size(140, 56);
            this.lblEstCanceladasNombre.TabIndex = 0;
            this.lblEstCanceladasNombre.Text = "Canceladas";
            this.lblEstCanceladasNombre.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblSubEstados
            //
            this.lblSubEstados.Font = ReservasHotel.UI.Controles.Tipografia.TextoPequeno;
            this.lblSubEstados.ForeColor = ReservasHotel.UI.Controles.Paleta.TextoSecundario;
            this.lblSubEstados.Location = new System.Drawing.Point(24, 56);
            this.lblSubEstados.Name = "lblSubEstados";
            this.lblSubEstados.Size = new System.Drawing.Size(400, 20);
            this.lblSubEstados.TabIndex = 1;
            this.lblSubEstados.Text = "Desglose de las 0 reservas registradas";
            this.lblSubEstados.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblTituloEstados
            //
            this.lblTituloEstados.Font = ReservasHotel.UI.Controles.Tipografia.Subtitulo;
            this.lblTituloEstados.ForeColor = ReservasHotel.UI.Controles.Paleta.Texto;
            this.lblTituloEstados.Location = new System.Drawing.Point(24, 24);
            this.lblTituloEstados.Name = "lblTituloEstados";
            this.lblTituloEstados.Size = new System.Drawing.Size(400, 30);
            this.lblTituloEstados.TabIndex = 0;
            this.lblTituloEstados.Text = "Estado de reservas";
            this.lblTituloEstados.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // espaciador2
            //
            this.espaciador2.Dock = System.Windows.Forms.DockStyle.Top;
            this.espaciador2.Name = "espaciador2";
            this.espaciador2.Size = new System.Drawing.Size(100, 24);
            this.espaciador2.TabIndex = 3;
            //
            // tablaTarjetas
            //
            this.tablaTarjetas.ColumnCount = 4;
            this.tablaTarjetas.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tablaTarjetas.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tablaTarjetas.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tablaTarjetas.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tablaTarjetas.Dock = System.Windows.Forms.DockStyle.Top;
            this.tablaTarjetas.Name = "tablaTarjetas";
            this.tablaTarjetas.RowCount = 1;
            this.tablaTarjetas.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tablaTarjetas.Size = new System.Drawing.Size(999, 120);
            this.tablaTarjetas.TabIndex = 2;
            this.tablaTarjetas.Controls.Add(this.tarjetaIngresos, 0, 0);
            this.tablaTarjetas.Controls.Add(this.tarjetaNoches, 1, 0);
            this.tablaTarjetas.Controls.Add(this.tarjetaCancelacion, 2, 0);
            this.tablaTarjetas.Controls.Add(this.tarjetaPromedio, 3, 0);
            //
            // tarjetaIngresos
            //
            this.tarjetaIngresos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tarjetaIngresos.Icono = ReservasHotel.UI.Controles.Icono.Pagos;
            this.tarjetaIngresos.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.tarjetaIngresos.Name = "tarjetaIngresos";
            this.tarjetaIngresos.TabIndex = 0;
            this.tarjetaIngresos.Titulo = "Ingresos totales";
            this.tarjetaIngresos.Tono = ReservasHotel.UI.Controles.TonoPastel.Cielo;
            //
            // tarjetaNoches
            //
            this.tarjetaNoches.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tarjetaNoches.Icono = ReservasHotel.UI.Controles.Icono.Hotel;
            this.tarjetaNoches.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.tarjetaNoches.Name = "tarjetaNoches";
            this.tarjetaNoches.TabIndex = 1;
            this.tarjetaNoches.Titulo = "Noches vendidas";
            this.tarjetaNoches.Tono = ReservasHotel.UI.Controles.TonoPastel.Menta;
            //
            // tarjetaCancelacion
            //
            this.tarjetaCancelacion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tarjetaCancelacion.Icono = ReservasHotel.UI.Controles.Icono.EventoCancelado;
            this.tarjetaCancelacion.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.tarjetaCancelacion.Name = "tarjetaCancelacion";
            this.tarjetaCancelacion.TabIndex = 2;
            this.tarjetaCancelacion.Titulo = "Tasa de cancelación";
            this.tarjetaCancelacion.Tono = ReservasHotel.UI.Controles.TonoPastel.Rosa;
            //
            // tarjetaPromedio
            //
            this.tarjetaPromedio.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tarjetaPromedio.Icono = ReservasHotel.UI.Controles.Icono.Tendencia;
            this.tarjetaPromedio.Margin = new System.Windows.Forms.Padding(0);
            this.tarjetaPromedio.Name = "tarjetaPromedio";
            this.tarjetaPromedio.TabIndex = 3;
            this.tarjetaPromedio.Titulo = "Ingreso promedio";
            this.tarjetaPromedio.Tono = ReservasHotel.UI.Controles.TonoPastel.Ambar;
            //
            // espaciador1
            //
            this.espaciador1.Dock = System.Windows.Forms.DockStyle.Top;
            this.espaciador1.Name = "espaciador1";
            this.espaciador1.Size = new System.Drawing.Size(100, 24);
            this.espaciador1.TabIndex = 1;
            //
            // panelFiltros
            //
            this.panelFiltros.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelFiltros.Name = "panelFiltros";
            this.panelFiltros.Size = new System.Drawing.Size(999, 96);
            this.panelFiltros.TabIndex = 0;
            this.panelFiltros.Controls.Add(this.botonLimpiar);
            this.panelFiltros.Controls.Add(this.botonGenerar);
            this.panelFiltros.Controls.Add(this.marcoEstado);
            this.panelFiltros.Controls.Add(this.lblEstado);
            this.panelFiltros.Controls.Add(this.marcoUsuario);
            this.panelFiltros.Controls.Add(this.lblUsuario);
            this.panelFiltros.Controls.Add(this.marcoHasta);
            this.panelFiltros.Controls.Add(this.lblHasta);
            this.panelFiltros.Controls.Add(this.marcoDesde);
            this.panelFiltros.Controls.Add(this.lblDesde);
            //
            // botonLimpiar
            //
            this.botonLimpiar.Estilo = ReservasHotel.UI.Controles.EstiloBoton.Secundario;
            this.botonLimpiar.Name = "botonLimpiar";
            this.botonLimpiar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.botonLimpiar.Location = new System.Drawing.Point(879, 38);
            this.botonLimpiar.Size = new System.Drawing.Size(96, 40);
            this.botonLimpiar.TabIndex = 9;
            this.botonLimpiar.Text = "Limpiar";
            //
            // botonGenerar
            //
            this.botonGenerar.Name = "botonGenerar";
            this.botonGenerar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.botonGenerar.Location = new System.Drawing.Point(767, 38);
            this.botonGenerar.Size = new System.Drawing.Size(104, 40);
            this.botonGenerar.TabIndex = 8;
            this.botonGenerar.Text = "Generar";
            //
            // marcoEstado
            //
            this.marcoEstado.Location = new System.Drawing.Point(520, 38);
            this.marcoEstado.Name = "marcoEstado";
            this.marcoEstado.Size = new System.Drawing.Size(140, 40);
            this.marcoEstado.TabIndex = 7;
            this.marcoEstado.Controls.Add(this.comboEstado);
            //
            // comboEstado
            //
            this.comboEstado.BackColor = ReservasHotel.UI.Controles.Paleta.SuperficieBaja;
            this.comboEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboEstado.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.comboEstado.Font = ReservasHotel.UI.Controles.Tipografia.Entrada;
            this.comboEstado.ForeColor = ReservasHotel.UI.Controles.Paleta.Texto;
            this.comboEstado.FormattingEnabled = true;
            this.comboEstado.Location = new System.Drawing.Point(10, 6);
            this.comboEstado.Name = "comboEstado";
            this.comboEstado.Size = new System.Drawing.Size(120, 27);
            this.comboEstado.TabIndex = 0;
            //
            // lblEstado
            //
            this.lblEstado.Location = new System.Drawing.Point(520, 16);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(140, 20);
            this.lblEstado.TabIndex = 6;
            this.lblEstado.Text = "Estado";
            //
            // marcoUsuario
            //
            this.marcoUsuario.Location = new System.Drawing.Point(348, 38);
            this.marcoUsuario.Name = "marcoUsuario";
            this.marcoUsuario.Size = new System.Drawing.Size(160, 40);
            this.marcoUsuario.TabIndex = 5;
            this.marcoUsuario.Controls.Add(this.comboUsuario);
            //
            // comboUsuario
            //
            this.comboUsuario.BackColor = ReservasHotel.UI.Controles.Paleta.SuperficieBaja;
            this.comboUsuario.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboUsuario.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.comboUsuario.Font = ReservasHotel.UI.Controles.Tipografia.Entrada;
            this.comboUsuario.ForeColor = ReservasHotel.UI.Controles.Paleta.Texto;
            this.comboUsuario.FormattingEnabled = true;
            this.comboUsuario.Location = new System.Drawing.Point(10, 6);
            this.comboUsuario.Name = "comboUsuario";
            this.comboUsuario.Size = new System.Drawing.Size(140, 27);
            this.comboUsuario.TabIndex = 0;
            //
            // lblUsuario
            //
            this.lblUsuario.Location = new System.Drawing.Point(348, 16);
            this.lblUsuario.Name = "lblUsuario";
            this.lblUsuario.Size = new System.Drawing.Size(160, 20);
            this.lblUsuario.TabIndex = 4;
            this.lblUsuario.Text = "Cliente";
            //
            // marcoHasta
            //
            this.marcoHasta.Location = new System.Drawing.Point(186, 38);
            this.marcoHasta.Name = "marcoHasta";
            this.marcoHasta.Size = new System.Drawing.Size(150, 40);
            this.marcoHasta.TabIndex = 3;
            this.marcoHasta.Controls.Add(this.dtpHasta);
            //
            // dtpHasta
            //
            this.dtpHasta.Font = ReservasHotel.UI.Controles.Tipografia.Entrada;
            this.dtpHasta.Location = new System.Drawing.Point(10, 8);
            this.dtpHasta.Name = "dtpHasta";
            this.dtpHasta.Size = new System.Drawing.Size(130, 25);
            this.dtpHasta.TabIndex = 0;
            this.dtpHasta.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpHasta.ShowCheckBox = true;
            //
            // lblHasta
            //
            this.lblHasta.Location = new System.Drawing.Point(186, 16);
            this.lblHasta.Name = "lblHasta";
            this.lblHasta.Size = new System.Drawing.Size(150, 20);
            this.lblHasta.TabIndex = 2;
            this.lblHasta.Text = "Hasta";
            //
            // marcoDesde
            //
            this.marcoDesde.Location = new System.Drawing.Point(24, 38);
            this.marcoDesde.Name = "marcoDesde";
            this.marcoDesde.Size = new System.Drawing.Size(150, 40);
            this.marcoDesde.TabIndex = 1;
            this.marcoDesde.Controls.Add(this.dtpDesde);
            //
            // dtpDesde
            //
            this.dtpDesde.Font = ReservasHotel.UI.Controles.Tipografia.Entrada;
            this.dtpDesde.Location = new System.Drawing.Point(10, 8);
            this.dtpDesde.Name = "dtpDesde";
            this.dtpDesde.Size = new System.Drawing.Size(130, 25);
            this.dtpDesde.TabIndex = 0;
            this.dtpDesde.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDesde.ShowCheckBox = true;
            //
            // lblDesde
            //
            this.lblDesde.Location = new System.Drawing.Point(24, 16);
            this.lblDesde.Name = "lblDesde";
            this.lblDesde.Size = new System.Drawing.Size(150, 20);
            this.lblDesde.TabIndex = 0;
            this.lblDesde.Text = "Desde";
            //
            // encabezado
            //
            this.encabezado.Name = "encabezado";
            this.encabezado.Subtitulo = "Resumen de ocupación, ingresos y cancelaciones por período";
            this.encabezado.TabIndex = 0;
            this.encabezado.Titulo = "Reportes";
            //
            // botonExportar
            //
            this.botonExportar.Estilo = ReservasHotel.UI.Controles.EstiloBoton.Secundario;
            this.botonExportar.Icono = ReservasHotel.UI.Controles.Icono.Descargar;
            this.botonExportar.Name = "botonExportar";
            this.botonExportar.Size = new System.Drawing.Size(184, 40);
            this.botonExportar.TabIndex = 0;
            this.botonExportar.Text = "Exportar resumen";
            //
            // FrmReportes
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1047, 760);
            this.Name = "FrmReportes";
            this.Text = "Reportes";
            this.Controls.Add(this.panelCuerpo);
            this.Controls.Add(this.encabezado);
            ((System.ComponentModel.ISupportInitialize)(this.chartEstados)).EndInit();
            this.panelCuerpo.ResumeLayout(false);
            this.panelGrid.ResumeLayout(false);
            this.marcoGrid.ResumeLayout(false);
            this.panelTituloDetalle.ResumeLayout(false);
            this.tablaGraficos.ResumeLayout(false);
            this.panelBarras.ResumeLayout(false);
            this.hostBarras.ResumeLayout(false);
            this.panelEstados.ResumeLayout(false);
            this.tablaEstados.ResumeLayout(false);
            this.cajaConfirmadas.ResumeLayout(false);
            this.cajaCompletadas.ResumeLayout(false);
            this.cajaCanceladas.ResumeLayout(false);
            this.tablaTarjetas.ResumeLayout(false);
            this.panelFiltros.ResumeLayout(false);
            this.marcoEstado.ResumeLayout(false);
            this.marcoUsuario.ResumeLayout(false);
            this.marcoHasta.ResumeLayout(false);
            this.marcoDesde.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridReporte)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelCuerpo;
        private ReservasHotel.UI.Controles.PanelRedondeado panelGrid;
        private ReservasHotel.UI.Controles.PanelRedondeado marcoGrid;
        private System.Windows.Forms.DataGridView gridReporte;
        private System.Windows.Forms.Label lblSinDatos;
        private System.Windows.Forms.Panel panelTituloDetalle;
        private System.Windows.Forms.Label lblContadorDetalle;
        private System.Windows.Forms.Label lblTituloDetalle;
        private System.Windows.Forms.Panel espaciador3;
        private System.Windows.Forms.TableLayoutPanel tablaGraficos;
        private ReservasHotel.UI.Controles.PanelRedondeado panelBarras;
        private System.Windows.Forms.Panel hostBarras;
        private ReservasHotel.UI.Controles.BarrasProgreso barrasIngresos;
        private System.Windows.Forms.Label lblSubBarras;
        private System.Windows.Forms.Label lblTituloBarras;
        private ReservasHotel.UI.Controles.PanelRedondeado panelEstados;
        private System.Windows.Forms.TableLayoutPanel tablaEstados;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartEstados;
        private ReservasHotel.UI.Controles.PanelRedondeado cajaConfirmadas;
        private System.Windows.Forms.Label lblEstConfirmadasPorcentaje;
        private System.Windows.Forms.Label lblEstConfirmadasCantidad;
        private System.Windows.Forms.Label lblEstConfirmadasNombre;
        private ReservasHotel.UI.Controles.PanelRedondeado cajaCompletadas;
        private System.Windows.Forms.Label lblEstCompletadasPorcentaje;
        private System.Windows.Forms.Label lblEstCompletadasCantidad;
        private System.Windows.Forms.Label lblEstCompletadasNombre;
        private ReservasHotel.UI.Controles.PanelRedondeado cajaCanceladas;
        private System.Windows.Forms.Label lblEstCanceladasPorcentaje;
        private System.Windows.Forms.Label lblEstCanceladasCantidad;
        private System.Windows.Forms.Label lblEstCanceladasNombre;
        private System.Windows.Forms.Label lblSubEstados;
        private System.Windows.Forms.Label lblTituloEstados;
        private System.Windows.Forms.Panel espaciador2;
        private System.Windows.Forms.TableLayoutPanel tablaTarjetas;
        private ReservasHotel.UI.Controles.TarjetaIndicador tarjetaIngresos;
        private ReservasHotel.UI.Controles.TarjetaIndicador tarjetaNoches;
        private ReservasHotel.UI.Controles.TarjetaIndicador tarjetaCancelacion;
        private ReservasHotel.UI.Controles.TarjetaIndicador tarjetaPromedio;
        private System.Windows.Forms.Panel espaciador1;
        private ReservasHotel.UI.Controles.PanelRedondeado panelFiltros;
        private ReservasHotel.UI.Controles.Boton botonLimpiar;
        private ReservasHotel.UI.Controles.Boton botonGenerar;
        private ReservasHotel.UI.Controles.MarcoEntrada marcoEstado;
        private System.Windows.Forms.ComboBox comboEstado;
        private ReservasHotel.UI.Controles.EtiquetaCampo lblEstado;
        private ReservasHotel.UI.Controles.MarcoEntrada marcoUsuario;
        private System.Windows.Forms.ComboBox comboUsuario;
        private ReservasHotel.UI.Controles.EtiquetaCampo lblUsuario;
        private ReservasHotel.UI.Controles.MarcoEntrada marcoHasta;
        private System.Windows.Forms.DateTimePicker dtpHasta;
        private ReservasHotel.UI.Controles.EtiquetaCampo lblHasta;
        private ReservasHotel.UI.Controles.MarcoEntrada marcoDesde;
        private System.Windows.Forms.DateTimePicker dtpDesde;
        private ReservasHotel.UI.Controles.EtiquetaCampo lblDesde;
        private ReservasHotel.UI.Controles.EncabezadoModulo encabezado;
        private ReservasHotel.UI.Controles.Boton botonExportar;
    }
}
