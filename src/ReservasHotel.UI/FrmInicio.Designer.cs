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
            this.gridProximas = new System.Windows.Forms.DataGridView();
            this.lblProximas = new System.Windows.Forms.Label();
            this.espaciador = new System.Windows.Forms.Panel();
            this.tablaTarjetas = new System.Windows.Forms.TableLayoutPanel();
            this.tarjetaConfirmadas = new ReservasHotel.UI.Controles.TarjetaIndicador();
            this.tarjetaProximas = new ReservasHotel.UI.Controles.TarjetaIndicador();
            this.tarjetaCancelacion = new ReservasHotel.UI.Controles.TarjetaIndicador();
            this.tarjetaIngresos = new ReservasHotel.UI.Controles.TarjetaIndicador();
            this.panelCuerpo.SuspendLayout();
            this.panelGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridProximas)).BeginInit();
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
            this.botonNueva.BackColor = ReservasHotel.UI.Controles.Paleta.FondoContenido;
            this.botonNueva.Font = ReservasHotel.UI.Controles.Tipografia.BotonMediano;
            this.botonNueva.Name = "botonNueva";
            this.botonNueva.Size = new System.Drawing.Size(170, 38);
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
            this.panelCuerpo.Padding = new System.Windows.Forms.Padding(24, 20, 24, 24);
            this.panelCuerpo.TabIndex = 1;
            //
            // panelGrid
            //
            this.panelGrid.ColorBorde = ReservasHotel.UI.Controles.Paleta.BordeSuave;
            this.panelGrid.Controls.Add(this.gridProximas);
            this.panelGrid.Controls.Add(this.lblProximas);
            this.panelGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelGrid.Name = "panelGrid";
            this.panelGrid.Padding = new System.Windows.Forms.Padding(14, 12, 14, 14);
            this.panelGrid.Radio = 10;
            this.panelGrid.TabIndex = 2;
            //
            // gridProximas
            //
            this.gridProximas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridProximas.Name = "gridProximas";
            this.gridProximas.TabIndex = 1;
            //
            // lblProximas
            //
            this.lblProximas.BackColor = System.Drawing.Color.White;
            this.lblProximas.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblProximas.Font = ReservasHotel.UI.Controles.Tipografia.BotonMediano;
            this.lblProximas.ForeColor = ReservasHotel.UI.Controles.Paleta.TextoTitulo;
            this.lblProximas.Height = 32;
            this.lblProximas.Name = "lblProximas";
            this.lblProximas.TabIndex = 0;
            this.lblProximas.Text = "Próximas reservas";
            this.lblProximas.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // espaciador
            //
            this.espaciador.Dock = System.Windows.Forms.DockStyle.Top;
            this.espaciador.Height = 16;
            this.espaciador.Name = "espaciador";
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
            this.tablaTarjetas.Height = 100;
            this.tablaTarjetas.Name = "tablaTarjetas";
            this.tablaTarjetas.RowCount = 1;
            this.tablaTarjetas.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tablaTarjetas.TabIndex = 0;
            //
            // tarjetaConfirmadas
            //
            this.tarjetaConfirmadas.ColorAcento = ReservasHotel.UI.Controles.Paleta.Turquesa;
            this.tarjetaConfirmadas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tarjetaConfirmadas.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.tarjetaConfirmadas.Name = "tarjetaConfirmadas";
            this.tarjetaConfirmadas.TabIndex = 0;
            this.tarjetaConfirmadas.Titulo = "Reservas confirmadas";
            //
            // tarjetaProximas
            //
            this.tarjetaProximas.ColorAcento = ReservasHotel.UI.Controles.Paleta.AzulIcono;
            this.tarjetaProximas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tarjetaProximas.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.tarjetaProximas.Name = "tarjetaProximas";
            this.tarjetaProximas.TabIndex = 1;
            this.tarjetaProximas.Titulo = "Próximas llegadas";
            //
            // tarjetaCancelacion
            //
            this.tarjetaCancelacion.ColorAcento = ReservasHotel.UI.Controles.Paleta.Peligro;
            this.tarjetaCancelacion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tarjetaCancelacion.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.tarjetaCancelacion.Name = "tarjetaCancelacion";
            this.tarjetaCancelacion.TabIndex = 2;
            this.tarjetaCancelacion.Titulo = "Cancelaciones";
            //
            // tarjetaIngresos
            //
            this.tarjetaIngresos.ColorAcento = ReservasHotel.UI.Controles.Paleta.Dorado;
            this.tarjetaIngresos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tarjetaIngresos.Margin = new System.Windows.Forms.Padding(0);
            this.tarjetaIngresos.Name = "tarjetaIngresos";
            this.tarjetaIngresos.TabIndex = 3;
            this.tarjetaIngresos.Titulo = "Ingresos estimados";
            //
            // FrmInicio
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1040, 760);
            this.Controls.Add(this.panelCuerpo);
            this.Controls.Add(this.encabezado);
            this.Name = "FrmInicio";
            this.Text = "Inicio";
            this.panelCuerpo.ResumeLayout(false);
            this.panelGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridProximas)).EndInit();
            this.tablaTarjetas.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private ReservasHotel.UI.Controles.EncabezadoModulo encabezado;
        private ReservasHotel.UI.Controles.Boton botonNueva;
        private System.Windows.Forms.Panel panelCuerpo;
        private ReservasHotel.UI.Controles.PanelRedondeado panelGrid;
        private System.Windows.Forms.DataGridView gridProximas;
        private System.Windows.Forms.Label lblProximas;
        private System.Windows.Forms.Panel espaciador;
        private System.Windows.Forms.TableLayoutPanel tablaTarjetas;
        private ReservasHotel.UI.Controles.TarjetaIndicador tarjetaConfirmadas;
        private ReservasHotel.UI.Controles.TarjetaIndicador tarjetaProximas;
        private ReservasHotel.UI.Controles.TarjetaIndicador tarjetaCancelacion;
        private ReservasHotel.UI.Controles.TarjetaIndicador tarjetaIngresos;
    }
}
