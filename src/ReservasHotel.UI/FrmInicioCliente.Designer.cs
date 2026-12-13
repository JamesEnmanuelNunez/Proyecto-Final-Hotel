namespace ReservasHotel.UI
{
    partial class FrmInicioCliente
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
            this.tablaColumnas = new System.Windows.Forms.TableLayoutPanel();
            this.tarjetaCalendario = new ReservasHotel.UI.Controles.PanelRedondeado();
            this.calendario = new ReservasHotel.UI.Controles.CalendarioReservas();
            this.lblCalendario = new System.Windows.Forms.Label();
            this.tarjetaReservas = new ReservasHotel.UI.Controles.PanelRedondeado();
            this.panelLista = new System.Windows.Forms.FlowLayoutPanel();
            this.botonVerMas = new ReservasHotel.UI.Controles.Boton();
            this.panelTituloReservas = new System.Windows.Forms.Panel();
            this.lblContador = new System.Windows.Forms.Label();
            this.lblSubReservas = new System.Windows.Forms.Label();
            this.lblReservas = new System.Windows.Forms.Label();
            this.espaciador = new System.Windows.Forms.Panel();
            this.tablaTarjetas = new System.Windows.Forms.TableLayoutPanel();
            this.tarjetaGastos = new ReservasHotel.UI.Controles.TarjetaIndicador();
            this.tarjetaHechas = new ReservasHotel.UI.Controles.TarjetaIndicador();
            this.tarjetaActivas = new ReservasHotel.UI.Controles.TarjetaIndicador();
            this.tarjetaCanceladas = new ReservasHotel.UI.Controles.TarjetaIndicador();
            this.panelCuerpo.SuspendLayout();
            this.tablaColumnas.SuspendLayout();
            this.tarjetaCalendario.SuspendLayout();
            this.tarjetaReservas.SuspendLayout();
            this.panelTituloReservas.SuspendLayout();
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
            this.panelCuerpo.Controls.Add(this.tablaColumnas);
            this.panelCuerpo.Controls.Add(this.espaciador);
            this.panelCuerpo.Controls.Add(this.tablaTarjetas);
            this.panelCuerpo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCuerpo.Name = "panelCuerpo";
            this.panelCuerpo.Padding = new System.Windows.Forms.Padding(24);
            this.panelCuerpo.TabIndex = 1;
            //
            // tablaColumnas
            //
            this.tablaColumnas.ColumnCount = 2;
            this.tablaColumnas.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58F));
            this.tablaColumnas.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this.tablaColumnas.Controls.Add(this.tarjetaCalendario, 0, 0);
            this.tablaColumnas.Controls.Add(this.tarjetaReservas, 1, 0);
            this.tablaColumnas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tablaColumnas.Name = "tablaColumnas";
            this.tablaColumnas.RowCount = 1;
            this.tablaColumnas.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tablaColumnas.TabIndex = 2;
            //
            // tarjetaCalendario
            //
            this.tarjetaCalendario.Controls.Add(this.calendario);
            this.tarjetaCalendario.Controls.Add(this.lblCalendario);
            this.tarjetaCalendario.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tarjetaCalendario.Margin = new System.Windows.Forms.Padding(0, 0, 24, 0);
            this.tarjetaCalendario.Name = "tarjetaCalendario";
            this.tarjetaCalendario.Padding = new System.Windows.Forms.Padding(24);
            this.tarjetaCalendario.TabIndex = 0;
            //
            // calendario
            //
            this.calendario.Dock = System.Windows.Forms.DockStyle.Fill;
            this.calendario.Name = "calendario";
            this.calendario.TabIndex = 1;
            //
            // lblCalendario
            //
            this.lblCalendario.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCalendario.Font = ReservasHotel.UI.Controles.Tipografia.EtiquetaPequena;
            this.lblCalendario.ForeColor = ReservasHotel.UI.Controles.Paleta.TextoSecundario;
            this.lblCalendario.Name = "lblCalendario";
            this.lblCalendario.Size = new System.Drawing.Size(100, 28);
            this.lblCalendario.TabIndex = 0;
            this.lblCalendario.Text = "Calendario de reservas";
            this.lblCalendario.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // tarjetaReservas
            //
            this.tarjetaReservas.Controls.Add(this.panelLista);
            this.tarjetaReservas.Controls.Add(this.botonVerMas);
            this.tarjetaReservas.Controls.Add(this.panelTituloReservas);
            this.tarjetaReservas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tarjetaReservas.Margin = new System.Windows.Forms.Padding(0);
            this.tarjetaReservas.Name = "tarjetaReservas";
            this.tarjetaReservas.Padding = new System.Windows.Forms.Padding(24);
            this.tarjetaReservas.TabIndex = 1;
            //
            // panelLista
            //
            this.panelLista.AutoScroll = true;
            this.panelLista.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelLista.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.panelLista.Name = "panelLista";
            this.panelLista.TabIndex = 2;
            this.panelLista.WrapContents = false;
            //
            // botonVerMas
            //
            this.botonVerMas.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.botonVerMas.Estilo = ReservasHotel.UI.Controles.EstiloBoton.Secundario;
            this.botonVerMas.Name = "botonVerMas";
            this.botonVerMas.Size = new System.Drawing.Size(100, 40);
            this.botonVerMas.TabIndex = 1;
            this.botonVerMas.Text = "Ver más en reservas";
            //
            // panelTituloReservas
            //
            this.panelTituloReservas.Controls.Add(this.lblContador);
            this.panelTituloReservas.Controls.Add(this.lblSubReservas);
            this.panelTituloReservas.Controls.Add(this.lblReservas);
            this.panelTituloReservas.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTituloReservas.Name = "panelTituloReservas";
            this.panelTituloReservas.Size = new System.Drawing.Size(100, 60);
            this.panelTituloReservas.TabIndex = 0;
            //
            // lblContador
            //
            this.lblContador.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblContador.Font = ReservasHotel.UI.Controles.Tipografia.Mono;
            this.lblContador.ForeColor = ReservasHotel.UI.Controles.Paleta.TextoSecundario;
            this.lblContador.Name = "lblContador";
            this.lblContador.Size = new System.Drawing.Size(70, 60);
            this.lblContador.TabIndex = 2;
            this.lblContador.Text = "0 / 0";
            this.lblContador.TextAlign = System.Drawing.ContentAlignment.TopRight;
            //
            // lblSubReservas
            //
            this.lblSubReservas.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSubReservas.Font = ReservasHotel.UI.Controles.Tipografia.TextoPequeno;
            this.lblSubReservas.ForeColor = ReservasHotel.UI.Controles.Paleta.TextoSecundario;
            this.lblSubReservas.Name = "lblSubReservas";
            this.lblSubReservas.Size = new System.Drawing.Size(100, 22);
            this.lblSubReservas.TabIndex = 1;
            this.lblSubReservas.Text = "Próximas reservas activas";
            this.lblSubReservas.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblReservas
            //
            this.lblReservas.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblReservas.Font = ReservasHotel.UI.Controles.Tipografia.Subtitulo;
            this.lblReservas.ForeColor = ReservasHotel.UI.Controles.Paleta.Texto;
            this.lblReservas.Name = "lblReservas";
            this.lblReservas.Size = new System.Drawing.Size(100, 30);
            this.lblReservas.TabIndex = 0;
            this.lblReservas.Text = "Tus reservas";
            this.lblReservas.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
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
            this.tablaTarjetas.Controls.Add(this.tarjetaGastos, 0, 0);
            this.tablaTarjetas.Controls.Add(this.tarjetaHechas, 1, 0);
            this.tablaTarjetas.Controls.Add(this.tarjetaActivas, 2, 0);
            this.tablaTarjetas.Controls.Add(this.tarjetaCanceladas, 3, 0);
            this.tablaTarjetas.Dock = System.Windows.Forms.DockStyle.Top;
            this.tablaTarjetas.Name = "tablaTarjetas";
            this.tablaTarjetas.RowCount = 1;
            this.tablaTarjetas.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tablaTarjetas.Size = new System.Drawing.Size(100, 120);
            this.tablaTarjetas.TabIndex = 0;
            //
            // tarjetaGastos
            //
            this.tarjetaGastos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tarjetaGastos.Icono = ReservasHotel.UI.Controles.Icono.Pagos;
            this.tarjetaGastos.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.tarjetaGastos.Name = "tarjetaGastos";
            this.tarjetaGastos.TabIndex = 0;
            this.tarjetaGastos.Titulo = "Gastos totales";
            this.tarjetaGastos.Tono = ReservasHotel.UI.Controles.TonoPastel.Ambar;
            //
            // tarjetaHechas
            //
            this.tarjetaHechas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tarjetaHechas.Icono = ReservasHotel.UI.Controles.Icono.EventoOk;
            this.tarjetaHechas.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.tarjetaHechas.Name = "tarjetaHechas";
            this.tarjetaHechas.TabIndex = 1;
            this.tarjetaHechas.Titulo = "Reservas hechas";
            this.tarjetaHechas.Tono = ReservasHotel.UI.Controles.TonoPastel.Cielo;
            //
            // tarjetaActivas
            //
            this.tarjetaActivas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tarjetaActivas.Icono = ReservasHotel.UI.Controles.Icono.EventoOk;
            this.tarjetaActivas.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.tarjetaActivas.Name = "tarjetaActivas";
            this.tarjetaActivas.TabIndex = 2;
            this.tarjetaActivas.Titulo = "Reservas activas";
            this.tarjetaActivas.Tono = ReservasHotel.UI.Controles.TonoPastel.Menta;
            //
            // tarjetaCanceladas
            //
            this.tarjetaCanceladas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tarjetaCanceladas.Icono = ReservasHotel.UI.Controles.Icono.EventoCancelado;
            this.tarjetaCanceladas.Margin = new System.Windows.Forms.Padding(0);
            this.tarjetaCanceladas.Name = "tarjetaCanceladas";
            this.tarjetaCanceladas.TabIndex = 3;
            this.tarjetaCanceladas.Titulo = "Canceladas";
            this.tarjetaCanceladas.Tono = ReservasHotel.UI.Controles.TonoPastel.Rosa;
            //
            // FrmInicioCliente
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1047, 760);
            this.Controls.Add(this.panelCuerpo);
            this.Controls.Add(this.encabezado);
            this.Name = "FrmInicioCliente";
            this.Text = "Inicio";
            this.panelCuerpo.ResumeLayout(false);
            this.tablaColumnas.ResumeLayout(false);
            this.tarjetaCalendario.ResumeLayout(false);
            this.tarjetaReservas.ResumeLayout(false);
            this.panelTituloReservas.ResumeLayout(false);
            this.tablaTarjetas.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private ReservasHotel.UI.Controles.EncabezadoModulo encabezado;
        private ReservasHotel.UI.Controles.Boton botonNueva;
        private System.Windows.Forms.Panel panelCuerpo;
        private System.Windows.Forms.TableLayoutPanel tablaColumnas;
        private ReservasHotel.UI.Controles.PanelRedondeado tarjetaCalendario;
        private ReservasHotel.UI.Controles.CalendarioReservas calendario;
        private System.Windows.Forms.Label lblCalendario;
        private ReservasHotel.UI.Controles.PanelRedondeado tarjetaReservas;
        private System.Windows.Forms.FlowLayoutPanel panelLista;
        private ReservasHotel.UI.Controles.Boton botonVerMas;
        private System.Windows.Forms.Panel panelTituloReservas;
        private System.Windows.Forms.Label lblContador;
        private System.Windows.Forms.Label lblSubReservas;
        private System.Windows.Forms.Label lblReservas;
        private System.Windows.Forms.Panel espaciador;
        private System.Windows.Forms.TableLayoutPanel tablaTarjetas;
        private ReservasHotel.UI.Controles.TarjetaIndicador tarjetaGastos;
        private ReservasHotel.UI.Controles.TarjetaIndicador tarjetaHechas;
        private ReservasHotel.UI.Controles.TarjetaIndicador tarjetaActivas;
        private ReservasHotel.UI.Controles.TarjetaIndicador tarjetaCanceladas;
    }
}
