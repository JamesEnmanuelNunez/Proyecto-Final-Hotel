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
            this.encabezado = new ReservasHotel.UI.Controles.EncabezadoModulo();
            this.panelCuerpo = new System.Windows.Forms.Panel();
            this.tablaDetalle = new System.Windows.Forms.TableLayoutPanel();
            this.panelGrid = new ReservasHotel.UI.Controles.PanelRedondeado();
            this.gridReporte = new System.Windows.Forms.DataGridView();
            this.lblSinDatos = new System.Windows.Forms.Label();
            this.lblTituloDetalle = new System.Windows.Forms.Label();
            this.tablaGraficos = new System.Windows.Forms.TableLayoutPanel();
            this.panelBarras = new ReservasHotel.UI.Controles.PanelRedondeado();
            this.chartServicios = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblTituloBarras = new System.Windows.Forms.Label();
            this.panelDona = new ReservasHotel.UI.Controles.PanelRedondeado();
            this.chartEstados = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblTituloDona = new System.Windows.Forms.Label();
            this.espaciador2 = new System.Windows.Forms.Panel();
            this.tablaTarjetas = new System.Windows.Forms.TableLayoutPanel();
            this.tarjetaTotal = new ReservasHotel.UI.Controles.TarjetaIndicador();
            this.tarjetaCanceladas = new ReservasHotel.UI.Controles.TarjetaIndicador();
            this.tarjetaConfirmadas = new ReservasHotel.UI.Controles.TarjetaIndicador();
            this.tarjetaIngresos = new ReservasHotel.UI.Controles.TarjetaIndicador();
            this.tarjetaNoches = new ReservasHotel.UI.Controles.TarjetaIndicador();
            this.espaciador1 = new System.Windows.Forms.Panel();
            this.panelFiltros = new ReservasHotel.UI.Controles.PanelRedondeado();
            this.botonLimpiar = new ReservasHotel.UI.Controles.Boton();
            this.botonGenerar = new ReservasHotel.UI.Controles.Boton();
            this.comboEstado = new System.Windows.Forms.ComboBox();
            this.lblEstado = new ReservasHotel.UI.Controles.EtiquetaCampo();
            this.comboUsuario = new System.Windows.Forms.ComboBox();
            this.lblUsuario = new ReservasHotel.UI.Controles.EtiquetaCampo();
            this.dtpHasta = new System.Windows.Forms.DateTimePicker();
            this.lblHasta = new ReservasHotel.UI.Controles.EtiquetaCampo();
            this.dtpDesde = new System.Windows.Forms.DateTimePicker();
            this.lblDesde = new ReservasHotel.UI.Controles.EtiquetaCampo();
            this.panelCuerpo.SuspendLayout();
            this.tablaDetalle.SuspendLayout();
            this.panelGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridReporte)).BeginInit();
            this.tablaGraficos.SuspendLayout();
            this.panelBarras.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartServicios)).BeginInit();
            this.panelDona.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartEstados)).BeginInit();
            this.tablaTarjetas.SuspendLayout();
            this.panelFiltros.SuspendLayout();
            this.SuspendLayout();
            //
            // encabezado
            //
            this.encabezado.Name = "encabezado";
            this.encabezado.Subtitulo = "Indicadores, detalle y gráficos de las reservas";
            this.encabezado.TabIndex = 0;
            this.encabezado.Titulo = "Reportes";
            //
            // panelCuerpo
            //
            this.panelCuerpo.Controls.Add(this.tablaDetalle);
            this.panelCuerpo.Controls.Add(this.espaciador2);
            this.panelCuerpo.Controls.Add(this.tablaTarjetas);
            this.panelCuerpo.Controls.Add(this.espaciador1);
            this.panelCuerpo.Controls.Add(this.panelFiltros);
            this.panelCuerpo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCuerpo.Name = "panelCuerpo";
            this.panelCuerpo.Padding = new System.Windows.Forms.Padding(24, 20, 24, 24);
            this.panelCuerpo.TabIndex = 1;
            //
            // tablaDetalle
            //
            this.tablaDetalle.ColumnCount = 2;
            this.tablaDetalle.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tablaDetalle.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tablaDetalle.Controls.Add(this.panelGrid, 0, 0);
            this.tablaDetalle.Controls.Add(this.tablaGraficos, 1, 0);
            this.tablaDetalle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tablaDetalle.Name = "tablaDetalle";
            this.tablaDetalle.RowCount = 1;
            this.tablaDetalle.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tablaDetalle.TabIndex = 4;
            //
            // panelGrid
            //
            this.panelGrid.ColorBorde = ReservasHotel.UI.Controles.Paleta.BordeSuave;
            this.panelGrid.Controls.Add(this.gridReporte);
            this.panelGrid.Controls.Add(this.lblSinDatos);
            this.panelGrid.Controls.Add(this.lblTituloDetalle);
            this.panelGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelGrid.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.panelGrid.Name = "panelGrid";
            this.panelGrid.Padding = new System.Windows.Forms.Padding(14, 12, 14, 14);
            this.panelGrid.Radio = 10;
            this.panelGrid.TabIndex = 0;
            //
            // gridReporte
            //
            this.gridReporte.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridReporte.Name = "gridReporte";
            this.gridReporte.TabIndex = 2;
            //
            // lblSinDatos
            //
            this.lblSinDatos.BackColor = System.Drawing.Color.White;
            this.lblSinDatos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSinDatos.Font = ReservasHotel.UI.Controles.Tipografia.Subtitulo;
            this.lblSinDatos.ForeColor = ReservasHotel.UI.Controles.Paleta.TextoSecundario;
            this.lblSinDatos.Name = "lblSinDatos";
            this.lblSinDatos.TabIndex = 1;
            this.lblSinDatos.Text = "Sin datos para los filtros seleccionados";
            this.lblSinDatos.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblSinDatos.Visible = false;
            //
            // lblTituloDetalle
            //
            this.lblTituloDetalle.BackColor = System.Drawing.Color.White;
            this.lblTituloDetalle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTituloDetalle.Font = ReservasHotel.UI.Controles.Tipografia.BotonMediano;
            this.lblTituloDetalle.ForeColor = ReservasHotel.UI.Controles.Paleta.TextoTitulo;
            this.lblTituloDetalle.Height = 32;
            this.lblTituloDetalle.Name = "lblTituloDetalle";
            this.lblTituloDetalle.TabIndex = 0;
            this.lblTituloDetalle.Text = "Detalle de reservas";
            this.lblTituloDetalle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // tablaGraficos
            //
            this.tablaGraficos.ColumnCount = 1;
            this.tablaGraficos.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tablaGraficos.Controls.Add(this.panelBarras, 0, 0);
            this.tablaGraficos.Controls.Add(this.panelDona, 0, 1);
            this.tablaGraficos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tablaGraficos.Margin = new System.Windows.Forms.Padding(0);
            this.tablaGraficos.Name = "tablaGraficos";
            this.tablaGraficos.RowCount = 2;
            this.tablaGraficos.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tablaGraficos.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tablaGraficos.TabIndex = 1;
            //
            // panelBarras
            //
            this.panelBarras.ColorBorde = ReservasHotel.UI.Controles.Paleta.BordeSuave;
            this.panelBarras.Controls.Add(this.chartServicios);
            this.panelBarras.Controls.Add(this.lblTituloBarras);
            this.panelBarras.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBarras.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.panelBarras.Name = "panelBarras";
            this.panelBarras.Padding = new System.Windows.Forms.Padding(12, 10, 12, 10);
            this.panelBarras.Radio = 10;
            this.panelBarras.TabIndex = 0;
            //
            // chartServicios
            //
            this.chartServicios.BackColor = System.Drawing.Color.White;
            this.chartServicios.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartServicios.Name = "chartServicios";
            this.chartServicios.TabIndex = 1;
            //
            // lblTituloBarras
            //
            this.lblTituloBarras.BackColor = System.Drawing.Color.White;
            this.lblTituloBarras.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTituloBarras.Font = ReservasHotel.UI.Controles.Tipografia.BotonMediano;
            this.lblTituloBarras.ForeColor = ReservasHotel.UI.Controles.Paleta.TextoTitulo;
            this.lblTituloBarras.Height = 28;
            this.lblTituloBarras.Name = "lblTituloBarras";
            this.lblTituloBarras.TabIndex = 0;
            this.lblTituloBarras.Text = "Reservas por habitación";
            this.lblTituloBarras.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // panelDona
            //
            this.panelDona.ColorBorde = ReservasHotel.UI.Controles.Paleta.BordeSuave;
            this.panelDona.Controls.Add(this.chartEstados);
            this.panelDona.Controls.Add(this.lblTituloDona);
            this.panelDona.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelDona.Margin = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.panelDona.Name = "panelDona";
            this.panelDona.Padding = new System.Windows.Forms.Padding(12, 10, 12, 10);
            this.panelDona.Radio = 10;
            this.panelDona.TabIndex = 1;
            //
            // chartEstados
            //
            this.chartEstados.BackColor = System.Drawing.Color.White;
            this.chartEstados.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartEstados.Name = "chartEstados";
            this.chartEstados.TabIndex = 1;
            //
            // lblTituloDona
            //
            this.lblTituloDona.BackColor = System.Drawing.Color.White;
            this.lblTituloDona.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTituloDona.Font = ReservasHotel.UI.Controles.Tipografia.BotonMediano;
            this.lblTituloDona.ForeColor = ReservasHotel.UI.Controles.Paleta.TextoTitulo;
            this.lblTituloDona.Height = 28;
            this.lblTituloDona.Name = "lblTituloDona";
            this.lblTituloDona.TabIndex = 0;
            this.lblTituloDona.Text = "Reservas por estado";
            this.lblTituloDona.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // espaciador2
            //
            this.espaciador2.Dock = System.Windows.Forms.DockStyle.Top;
            this.espaciador2.Height = 16;
            this.espaciador2.Name = "espaciador2";
            this.espaciador2.TabIndex = 3;
            //
            // tablaTarjetas
            //
            this.tablaTarjetas.ColumnCount = 5;
            this.tablaTarjetas.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tablaTarjetas.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tablaTarjetas.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tablaTarjetas.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tablaTarjetas.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tablaTarjetas.Controls.Add(this.tarjetaTotal, 0, 0);
            this.tablaTarjetas.Controls.Add(this.tarjetaCanceladas, 1, 0);
            this.tablaTarjetas.Controls.Add(this.tarjetaConfirmadas, 2, 0);
            this.tablaTarjetas.Controls.Add(this.tarjetaIngresos, 3, 0);
            this.tablaTarjetas.Controls.Add(this.tarjetaNoches, 4, 0);
            this.tablaTarjetas.Dock = System.Windows.Forms.DockStyle.Top;
            this.tablaTarjetas.Height = 96;
            this.tablaTarjetas.Name = "tablaTarjetas";
            this.tablaTarjetas.RowCount = 1;
            this.tablaTarjetas.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tablaTarjetas.TabIndex = 2;
            //
            // tarjetaTotal
            //
            this.tarjetaTotal.ColorAcento = ReservasHotel.UI.Controles.Paleta.Turquesa;
            this.tarjetaTotal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tarjetaTotal.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.tarjetaTotal.Name = "tarjetaTotal";
            this.tarjetaTotal.TabIndex = 0;
            this.tarjetaTotal.Titulo = "Total de reservas";
            //
            // tarjetaCanceladas
            //
            this.tarjetaCanceladas.ColorAcento = ReservasHotel.UI.Controles.Paleta.Peligro;
            this.tarjetaCanceladas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tarjetaCanceladas.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.tarjetaCanceladas.Name = "tarjetaCanceladas";
            this.tarjetaCanceladas.TabIndex = 1;
            this.tarjetaCanceladas.Titulo = "Canceladas";
            //
            // tarjetaConfirmadas
            //
            this.tarjetaConfirmadas.ColorAcento = ReservasHotel.UI.Controles.Paleta.AzulIcono;
            this.tarjetaConfirmadas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tarjetaConfirmadas.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.tarjetaConfirmadas.Name = "tarjetaConfirmadas";
            this.tarjetaConfirmadas.TabIndex = 2;
            this.tarjetaConfirmadas.Titulo = "Confirmadas";
            //
            // tarjetaIngresos
            //
            this.tarjetaIngresos.ColorAcento = ReservasHotel.UI.Controles.Paleta.Dorado;
            this.tarjetaIngresos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tarjetaIngresos.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.tarjetaIngresos.Name = "tarjetaIngresos";
            this.tarjetaIngresos.TabIndex = 3;
            this.tarjetaIngresos.Titulo = "Ingresos estimados";
            //
            // tarjetaNoches
            //
            this.tarjetaNoches.ColorAcento = ReservasHotel.UI.Controles.Paleta.Neutro;
            this.tarjetaNoches.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tarjetaNoches.Margin = new System.Windows.Forms.Padding(0);
            this.tarjetaNoches.Name = "tarjetaNoches";
            this.tarjetaNoches.TabIndex = 4;
            this.tarjetaNoches.Titulo = "Noches vendidas";
            //
            // espaciador1
            //
            this.espaciador1.Dock = System.Windows.Forms.DockStyle.Top;
            this.espaciador1.Height = 16;
            this.espaciador1.Name = "espaciador1";
            this.espaciador1.TabIndex = 1;
            //
            // panelFiltros
            //
            this.panelFiltros.ColorBorde = ReservasHotel.UI.Controles.Paleta.BordeSuave;
            this.panelFiltros.Controls.Add(this.botonLimpiar);
            this.panelFiltros.Controls.Add(this.botonGenerar);
            this.panelFiltros.Controls.Add(this.comboEstado);
            this.panelFiltros.Controls.Add(this.lblEstado);
            this.panelFiltros.Controls.Add(this.comboUsuario);
            this.panelFiltros.Controls.Add(this.lblUsuario);
            this.panelFiltros.Controls.Add(this.dtpHasta);
            this.panelFiltros.Controls.Add(this.lblHasta);
            this.panelFiltros.Controls.Add(this.dtpDesde);
            this.panelFiltros.Controls.Add(this.lblDesde);
            this.panelFiltros.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelFiltros.Height = 80;
            this.panelFiltros.Name = "panelFiltros";
            this.panelFiltros.Radio = 10;
            this.panelFiltros.TabIndex = 0;
            //
            // botonLimpiar
            //
            this.botonLimpiar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.botonLimpiar.BackColor = System.Drawing.Color.White;
            this.botonLimpiar.Font = ReservasHotel.UI.Controles.Tipografia.BotonMediano;
            this.botonLimpiar.Location = new System.Drawing.Point(766, 28);
            this.botonLimpiar.Name = "botonLimpiar";
            this.botonLimpiar.Primario = false;
            this.botonLimpiar.Size = new System.Drawing.Size(110, 38);
            this.botonLimpiar.TabIndex = 9;
            this.botonLimpiar.Text = "Limpiar";
            //
            // botonGenerar
            //
            this.botonGenerar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.botonGenerar.BackColor = System.Drawing.Color.White;
            this.botonGenerar.Font = ReservasHotel.UI.Controles.Tipografia.BotonMediano;
            this.botonGenerar.Location = new System.Drawing.Point(626, 28);
            this.botonGenerar.Name = "botonGenerar";
            this.botonGenerar.Size = new System.Drawing.Size(130, 38);
            this.botonGenerar.TabIndex = 8;
            this.botonGenerar.Text = "Generar";
            //
            // comboEstado
            //
            this.comboEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboEstado.Font = ReservasHotel.UI.Controles.Tipografia.Texto;
            this.comboEstado.Location = new System.Drawing.Point(462, 34);
            this.comboEstado.Name = "comboEstado";
            this.comboEstado.Size = new System.Drawing.Size(130, 25);
            this.comboEstado.TabIndex = 7;
            //
            // lblEstado
            //
            this.lblEstado.BackColor = System.Drawing.Color.White;
            this.lblEstado.Location = new System.Drawing.Point(462, 12);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(130, 18);
            this.lblEstado.TabIndex = 6;
            this.lblEstado.Text = "Estado";
            //
            // comboUsuario
            //
            this.comboUsuario.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboUsuario.Font = ReservasHotel.UI.Controles.Tipografia.Texto;
            this.comboUsuario.Location = new System.Drawing.Point(280, 34);
            this.comboUsuario.Name = "comboUsuario";
            this.comboUsuario.Size = new System.Drawing.Size(170, 25);
            this.comboUsuario.TabIndex = 5;
            //
            // lblUsuario
            //
            this.lblUsuario.BackColor = System.Drawing.Color.White;
            this.lblUsuario.Location = new System.Drawing.Point(280, 12);
            this.lblUsuario.Name = "lblUsuario";
            this.lblUsuario.Size = new System.Drawing.Size(170, 18);
            this.lblUsuario.TabIndex = 4;
            this.lblUsuario.Text = "Cliente";
            //
            // dtpHasta
            //
            this.dtpHasta.Font = ReservasHotel.UI.Controles.Tipografia.Texto;
            this.dtpHasta.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpHasta.Location = new System.Drawing.Point(148, 34);
            this.dtpHasta.Name = "dtpHasta";
            this.dtpHasta.ShowCheckBox = true;
            this.dtpHasta.Size = new System.Drawing.Size(120, 25);
            this.dtpHasta.TabIndex = 3;
            //
            // lblHasta
            //
            this.lblHasta.BackColor = System.Drawing.Color.White;
            this.lblHasta.Location = new System.Drawing.Point(148, 12);
            this.lblHasta.Name = "lblHasta";
            this.lblHasta.Size = new System.Drawing.Size(120, 18);
            this.lblHasta.TabIndex = 2;
            this.lblHasta.Text = "Hasta";
            //
            // dtpDesde
            //
            this.dtpDesde.Font = ReservasHotel.UI.Controles.Tipografia.Texto;
            this.dtpDesde.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDesde.Location = new System.Drawing.Point(16, 34);
            this.dtpDesde.Name = "dtpDesde";
            this.dtpDesde.ShowCheckBox = true;
            this.dtpDesde.Size = new System.Drawing.Size(120, 25);
            this.dtpDesde.TabIndex = 1;
            //
            // lblDesde
            //
            this.lblDesde.BackColor = System.Drawing.Color.White;
            this.lblDesde.Location = new System.Drawing.Point(16, 12);
            this.lblDesde.Name = "lblDesde";
            this.lblDesde.Size = new System.Drawing.Size(120, 18);
            this.lblDesde.TabIndex = 0;
            this.lblDesde.Text = "Desde";
            //
            // FrmReportes
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1040, 760);
            this.Controls.Add(this.panelCuerpo);
            this.Controls.Add(this.encabezado);
            this.Name = "FrmReportes";
            this.Text = "Reportes";
            this.panelCuerpo.ResumeLayout(false);
            this.tablaDetalle.ResumeLayout(false);
            this.panelGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridReporte)).EndInit();
            this.tablaGraficos.ResumeLayout(false);
            this.panelBarras.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartServicios)).EndInit();
            this.panelDona.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartEstados)).EndInit();
            this.tablaTarjetas.ResumeLayout(false);
            this.panelFiltros.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private ReservasHotel.UI.Controles.EncabezadoModulo encabezado;
        private System.Windows.Forms.Panel panelCuerpo;
        private System.Windows.Forms.TableLayoutPanel tablaDetalle;
        private ReservasHotel.UI.Controles.PanelRedondeado panelGrid;
        private System.Windows.Forms.DataGridView gridReporte;
        private System.Windows.Forms.Label lblSinDatos;
        private System.Windows.Forms.Label lblTituloDetalle;
        private System.Windows.Forms.TableLayoutPanel tablaGraficos;
        private ReservasHotel.UI.Controles.PanelRedondeado panelBarras;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartServicios;
        private System.Windows.Forms.Label lblTituloBarras;
        private ReservasHotel.UI.Controles.PanelRedondeado panelDona;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartEstados;
        private System.Windows.Forms.Label lblTituloDona;
        private System.Windows.Forms.Panel espaciador2;
        private System.Windows.Forms.TableLayoutPanel tablaTarjetas;
        private ReservasHotel.UI.Controles.TarjetaIndicador tarjetaTotal;
        private ReservasHotel.UI.Controles.TarjetaIndicador tarjetaCanceladas;
        private ReservasHotel.UI.Controles.TarjetaIndicador tarjetaConfirmadas;
        private ReservasHotel.UI.Controles.TarjetaIndicador tarjetaIngresos;
        private ReservasHotel.UI.Controles.TarjetaIndicador tarjetaNoches;
        private System.Windows.Forms.Panel espaciador1;
        private ReservasHotel.UI.Controles.PanelRedondeado panelFiltros;
        private ReservasHotel.UI.Controles.Boton botonLimpiar;
        private ReservasHotel.UI.Controles.Boton botonGenerar;
        private System.Windows.Forms.ComboBox comboEstado;
        private ReservasHotel.UI.Controles.EtiquetaCampo lblEstado;
        private System.Windows.Forms.ComboBox comboUsuario;
        private ReservasHotel.UI.Controles.EtiquetaCampo lblUsuario;
        private System.Windows.Forms.DateTimePicker dtpHasta;
        private ReservasHotel.UI.Controles.EtiquetaCampo lblHasta;
        private System.Windows.Forms.DateTimePicker dtpDesde;
        private ReservasHotel.UI.Controles.EtiquetaCampo lblDesde;
    }
}
