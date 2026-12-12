namespace ReservasHotel.UI
{
    partial class FrmInicio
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
            this.botonNueva = new ReservasHotel.UI.Controles.Boton();
            this.panelCuerpo = new System.Windows.Forms.Panel();
            this.panelGrid = new ReservasHotel.UI.Controles.PanelRedondeado();
            this.marcoGrid = new ReservasHotel.UI.Controles.PanelRedondeado();
            this.gridProximas = new System.Windows.Forms.DataGridView();
            this.panelTituloProximas = new System.Windows.Forms.Panel();
            this.botonVerTodas = new ReservasHotel.UI.Controles.Boton();
            this.lblSubProximas = new System.Windows.Forms.Label();
            this.lblProximas = new System.Windows.Forms.Label();
            this.espaciador = new System.Windows.Forms.Panel();
            this.tablaTarjetas = new System.Windows.Forms.TableLayoutPanel();
            this.tarjetaConfirmadas = new ReservasHotel.UI.Controles.TarjetaIndicador();
            this.tarjetaProximas = new ReservasHotel.UI.Controles.TarjetaIndicador();
            this.tarjetaCancelacion = new ReservasHotel.UI.Controles.TarjetaIndicador();
            this.tarjetaIngresos = new ReservasHotel.UI.Controles.TarjetaIndicador();
            this.panelCuerpo.SuspendLayout();
            this.panelGrid.SuspendLayout();
            this.marcoGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridProximas)).BeginInit();
            this.panelTituloProximas.SuspendLayout();
            this.tablaTarjetas.SuspendLayout();
            this.SuspendLayout();
            //
            // encabezado
            //
            this.encabezado.Name = "encabezado";
            this.encabezado.Subtitulo = "";
            this.encabezado.TabIndex = 0;
            this.encabezado.Titulo = "Inicio";
            //
            // botonNueva
            //
            this.botonNueva.Icono = ReservasHotel.UI.Controles.Icono.Agregar;
            this.botonNueva.Name = "botonNueva";
            this.botonNueva.Size = new System.Drawing.Size(168, 40);
            this.botonNueva.TabIndex = 0;
            this.botonNueva.Text = "Nueva reserva";
            //
            // panelCuerpo
            //
            this.panelCuerpo.Controls.Add(this.panelGrid);
            this.panelCuerpo.Controls.Add(this.espaciador);
            this.panelCuerpo.Controls.Add(this.tablaTarjetas);
            this.panelCuerpo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCuerpo.Name = "panelCuerpo";
            this.panelCuerpo.Padding = new System.Windows.Forms.Padding(24);
            this.panelCuerpo.TabIndex = 1;
            //
            // panelGrid
            //
            this.panelGrid.Controls.Add(this.marcoGrid);
            this.panelGrid.Controls.Add(this.panelTituloProximas);
            this.panelGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelGrid.Name = "panelGrid";
            this.panelGrid.Padding = new System.Windows.Forms.Padding(24);
            this.panelGrid.TabIndex = 2;
            //
            // marcoGrid
            //
            this.marcoGrid.Controls.Add(this.gridProximas);
            this.marcoGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.marcoGrid.Name = "marcoGrid";
            this.marcoGrid.Padding = new System.Windows.Forms.Padding(1);
            this.marcoGrid.Radio = 12;
            this.marcoGrid.TabIndex = 1;
            //
            // gridProximas
            //
            this.gridProximas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridProximas.Name = "gridProximas";
            this.gridProximas.TabIndex = 0;
            //
            // panelTituloProximas
            //
            this.panelTituloProximas.Controls.Add(this.botonVerTodas);
            this.panelTituloProximas.Controls.Add(this.lblSubProximas);
            this.panelTituloProximas.Controls.Add(this.lblProximas);
            this.panelTituloProximas.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTituloProximas.Name = "panelTituloProximas";
            this.panelTituloProximas.Size = new System.Drawing.Size(100, 64);
            this.panelTituloProximas.TabIndex = 0;
            //
            // botonVerTodas
            //
            this.botonVerTodas.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.botonVerTodas.Estilo = ReservasHotel.UI.Controles.EstiloBoton.Secundario;
            this.botonVerTodas.Location = new System.Drawing.Point(480, 0);
            this.botonVerTodas.Name = "botonVerTodas";
            this.botonVerTodas.Size = new System.Drawing.Size(176, 40);
            this.botonVerTodas.TabIndex = 2;
            this.botonVerTodas.Text = "Ver todas las reservas";
            //
            // lblSubProximas
            //
            this.lblSubProximas.Font = ReservasHotel.UI.Controles.Tipografia.TextoPequeno;
            this.lblSubProximas.ForeColor = ReservasHotel.UI.Controles.Paleta.TextoSecundario;
            this.lblSubProximas.Location = new System.Drawing.Point(0, 28);
            this.lblSubProximas.Name = "lblSubProximas";
            this.lblSubProximas.Size = new System.Drawing.Size(440, 20);
            this.lblSubProximas.TabIndex = 1;
            this.lblSubProximas.Text = "Llegadas confirmadas ordenadas cronológicamente";
            this.lblSubProximas.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblProximas
            //
            this.lblProximas.Font = ReservasHotel.UI.Controles.Tipografia.Subtitulo;
            this.lblProximas.ForeColor = ReservasHotel.UI.Controles.Paleta.Texto;
            this.lblProximas.Location = new System.Drawing.Point(0, 0);
            this.lblProximas.Name = "lblProximas";
            this.lblProximas.Size = new System.Drawing.Size(440, 28);
            this.lblProximas.TabIndex = 0;
            this.lblProximas.Text = "Próximas reservas";
            this.lblProximas.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // espaciador
            //
            this.espaciador.Dock = System.Windows.Forms.DockStyle.Top;
            this.espaciador.Name = "espaciador";
            this.espaciador.Size = new System.Drawing.Size(100, 24);
            this.espaciador.TabIndex = 1;
            //
            // tablaTarjetas
            //
            this.tablaTarjetas.ColumnCount = 4;
            this.tablaTarjetas.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tablaTarjetas.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tablaTarjetas.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tablaTarjetas.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tablaTarjetas.Controls.Add(this.tarjetaConfirmadas, 0, 0);
            this.tablaTarjetas.Controls.Add(this.tarjetaProximas, 1, 0);
            this.tablaTarjetas.Controls.Add(this.tarjetaCancelacion, 2, 0);
            this.tablaTarjetas.Controls.Add(this.tarjetaIngresos, 3, 0);
            this.tablaTarjetas.Dock = System.Windows.Forms.DockStyle.Top;
            this.tablaTarjetas.Name = "tablaTarjetas";
            this.tablaTarjetas.RowCount = 1;
            this.tablaTarjetas.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tablaTarjetas.Size = new System.Drawing.Size(100, 120);
            this.tablaTarjetas.TabIndex = 0;
            //
            // tarjetaConfirmadas
            //
            this.tarjetaConfirmadas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tarjetaConfirmadas.Icono = ReservasHotel.UI.Controles.Icono.EventoOk;
            this.tarjetaConfirmadas.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.tarjetaConfirmadas.Name = "tarjetaConfirmadas";
            this.tarjetaConfirmadas.TabIndex = 0;
            this.tarjetaConfirmadas.Titulo = "Reservas confirmadas";
            this.tarjetaConfirmadas.Tono = ReservasHotel.UI.Controles.TonoPastel.Menta;
            //
            // tarjetaProximas
            //
            this.tarjetaProximas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tarjetaProximas.Icono = ReservasHotel.UI.Controles.Icono.Maleta;
            this.tarjetaProximas.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.tarjetaProximas.Name = "tarjetaProximas";
            this.tarjetaProximas.TabIndex = 1;
            this.tarjetaProximas.Titulo = "Próximas llegadas";
            this.tarjetaProximas.Tono = ReservasHotel.UI.Controles.TonoPastel.Cielo;
            //
            // tarjetaCancelacion
            //
            this.tarjetaCancelacion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tarjetaCancelacion.Icono = ReservasHotel.UI.Controles.Icono.EventoCancelado;
            this.tarjetaCancelacion.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.tarjetaCancelacion.Name = "tarjetaCancelacion";
            this.tarjetaCancelacion.TabIndex = 2;
            this.tarjetaCancelacion.Titulo = "Cancelaciones";
            this.tarjetaCancelacion.Tono = ReservasHotel.UI.Controles.TonoPastel.Rosa;
            //
            // tarjetaIngresos
            //
            this.tarjetaIngresos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tarjetaIngresos.Icono = ReservasHotel.UI.Controles.Icono.Pagos;
            this.tarjetaIngresos.Margin = new System.Windows.Forms.Padding(0);
            this.tarjetaIngresos.Name = "tarjetaIngresos";
            this.tarjetaIngresos.TabIndex = 3;
            this.tarjetaIngresos.Titulo = "Ingresos estimados";
            this.tarjetaIngresos.Tono = ReservasHotel.UI.Controles.TonoPastel.Ambar;
            //
            // FrmInicio
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1047, 760);
            this.Controls.Add(this.panelCuerpo);
            this.Controls.Add(this.encabezado);
            this.Name = "FrmInicio";
            this.Text = "Inicio";
            this.panelCuerpo.ResumeLayout(false);
            this.panelGrid.ResumeLayout(false);
            this.marcoGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridProximas)).EndInit();
            this.panelTituloProximas.ResumeLayout(false);
            this.tablaTarjetas.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private ReservasHotel.UI.Controles.EncabezadoModulo encabezado;
        private ReservasHotel.UI.Controles.Boton botonNueva;
        private System.Windows.Forms.Panel panelCuerpo;
        private ReservasHotel.UI.Controles.PanelRedondeado panelGrid;
        private ReservasHotel.UI.Controles.PanelRedondeado marcoGrid;
        private System.Windows.Forms.DataGridView gridProximas;
        private System.Windows.Forms.Panel panelTituloProximas;
        private ReservasHotel.UI.Controles.Boton botonVerTodas;
        private System.Windows.Forms.Label lblSubProximas;
        private System.Windows.Forms.Label lblProximas;
        private System.Windows.Forms.Panel espaciador;
        private System.Windows.Forms.TableLayoutPanel tablaTarjetas;
        private ReservasHotel.UI.Controles.TarjetaIndicador tarjetaConfirmadas;
        private ReservasHotel.UI.Controles.TarjetaIndicador tarjetaProximas;
        private ReservasHotel.UI.Controles.TarjetaIndicador tarjetaCancelacion;
        private ReservasHotel.UI.Controles.TarjetaIndicador tarjetaIngresos;
    }
}
