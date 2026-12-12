namespace ReservasHotel.UI
{
    partial class FrmReservas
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
            this.tabla = new System.Windows.Forms.TableLayoutPanel();
            this.panelGrid = new ReservasHotel.UI.Controles.PanelRedondeado();
            this.marcoGrid = new ReservasHotel.UI.Controles.PanelRedondeado();
            this.gridReservas = new System.Windows.Forms.DataGridView();
            this.lblContador = new System.Windows.Forms.Label();
            this.tablaFiltros = new System.Windows.Forms.TableLayoutPanel();
            this.campoBuscar = new ReservasHotel.UI.Controles.CampoTexto();
            this.marcoFiltroHabitacion = new ReservasHotel.UI.Controles.MarcoEntrada();
            this.comboFiltroHabitacion = new System.Windows.Forms.ComboBox();
            this.marcoFiltroEstado = new ReservasHotel.UI.Controles.MarcoEntrada();
            this.comboFiltroEstado = new System.Windows.Forms.ComboBox();
            this.chkSoloFuturas = new ReservasHotel.UI.Controles.CasillaVerificacion();
            this.panelNueva = new ReservasHotel.UI.Controles.PanelRedondeado();
            this.marcoOcupacion = new ReservasHotel.UI.Controles.PanelRedondeado();
            this.listaOcupacion = new System.Windows.Forms.ListBox();
            this.lblOcupacion = new System.Windows.Forms.Label();
            this.separadorNueva = new System.Windows.Forms.Panel();
            this.botonConfirmar = new ReservasHotel.UI.Controles.Boton();
            this.panelResumen = new ReservasHotel.UI.Controles.PanelRedondeado();
            this.lblResTotal = new System.Windows.Forms.Label();
            this.lblResTotalT = new System.Windows.Forms.Label();
            this.lblResSalida = new System.Windows.Forms.Label();
            this.lblResSalidaT = new System.Windows.Forms.Label();
            this.lblResEntrada = new System.Windows.Forms.Label();
            this.lblResEntradaT = new System.Windows.Forms.Label();
            this.separadorResumen = new System.Windows.Forms.Panel();
            this.marcoHora = new ReservasHotel.UI.Controles.MarcoEntrada();
            this.dtpHora = new System.Windows.Forms.DateTimePicker();
            this.lblHora = new ReservasHotel.UI.Controles.EtiquetaCampo();
            this.marcoNoches = new ReservasHotel.UI.Controles.MarcoEntrada();
            this.numNoches = new System.Windows.Forms.NumericUpDown();
            this.lblNoches = new ReservasHotel.UI.Controles.EtiquetaCampo();
            this.marcoEntrada = new ReservasHotel.UI.Controles.MarcoEntrada();
            this.dtpEntrada = new System.Windows.Forms.DateTimePicker();
            this.lblEntrada = new ReservasHotel.UI.Controles.EtiquetaCampo();
            this.lblDetalle = new System.Windows.Forms.Label();
            this.marcoHabitacion = new ReservasHotel.UI.Controles.MarcoEntrada();
            this.comboHabitacion = new System.Windows.Forms.ComboBox();
            this.lblHabitacion = new ReservasHotel.UI.Controles.EtiquetaCampo();
            this.lblClienteFijo = new System.Windows.Forms.Label();
            this.marcoCliente = new ReservasHotel.UI.Controles.MarcoEntrada();
            this.comboCliente = new System.Windows.Forms.ComboBox();
            this.lblCliente = new ReservasHotel.UI.Controles.EtiquetaCampo();
            this.lblTituloNueva = new System.Windows.Forms.Label();
            this.encabezado = new ReservasHotel.UI.Controles.EncabezadoModulo();
            this.botonReprogramar = new ReservasHotel.UI.Controles.Boton();
            this.botonCancelarReserva = new ReservasHotel.UI.Controles.Boton();
            this.botonCompletar = new ReservasHotel.UI.Controles.Boton();
            this.panelCuerpo.SuspendLayout();
            this.tabla.SuspendLayout();
            this.panelGrid.SuspendLayout();
            this.marcoGrid.SuspendLayout();
            this.tablaFiltros.SuspendLayout();
            this.marcoFiltroHabitacion.SuspendLayout();
            this.marcoFiltroEstado.SuspendLayout();
            this.panelNueva.SuspendLayout();
            this.marcoOcupacion.SuspendLayout();
            this.panelResumen.SuspendLayout();
            this.marcoHora.SuspendLayout();
            this.marcoNoches.SuspendLayout();
            this.marcoEntrada.SuspendLayout();
            this.marcoHabitacion.SuspendLayout();
            this.marcoCliente.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridReservas)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numNoches)).BeginInit();
            this.SuspendLayout();
            //
            // panelCuerpo
            //
            this.panelCuerpo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCuerpo.Name = "panelCuerpo";
            this.panelCuerpo.Padding = new System.Windows.Forms.Padding(24);
            this.panelCuerpo.TabIndex = 1;
            this.panelCuerpo.Controls.Add(this.tabla);
            //
            // tabla
            //
            this.tabla.ColumnCount = 2;
            this.tabla.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tabla.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 384F));
            this.tabla.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabla.Name = "tabla";
            this.tabla.RowCount = 1;
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tabla.TabIndex = 0;
            this.tabla.Controls.Add(this.panelGrid, 0, 0);
            this.tabla.Controls.Add(this.panelNueva, 1, 0);
            //
            // panelGrid
            //
            this.panelGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelGrid.Margin = new System.Windows.Forms.Padding(0, 0, 24, 0);
            this.panelGrid.Name = "panelGrid";
            this.panelGrid.Padding = new System.Windows.Forms.Padding(24);
            this.panelGrid.TabIndex = 0;
            this.panelGrid.Controls.Add(this.marcoGrid);
            this.panelGrid.Controls.Add(this.lblContador);
            this.panelGrid.Controls.Add(this.tablaFiltros);
            //
            // marcoGrid
            //
            this.marcoGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.marcoGrid.Name = "marcoGrid";
            this.marcoGrid.Padding = new System.Windows.Forms.Padding(1);
            this.marcoGrid.Radio = 12;
            this.marcoGrid.TabIndex = 2;
            this.marcoGrid.Controls.Add(this.gridReservas);
            //
            // gridReservas
            //
            this.gridReservas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridReservas.Name = "gridReservas";
            this.gridReservas.TabIndex = 0;
            //
            // lblContador
            //
            this.lblContador.Font = ReservasHotel.UI.Controles.Tipografia.TextoPequeno;
            this.lblContador.ForeColor = ReservasHotel.UI.Controles.Paleta.TextoSecundario;
            this.lblContador.Name = "lblContador";
            this.lblContador.TabIndex = 1;
            this.lblContador.Text = "0 reservas";
            this.lblContador.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.lblContador.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblContador.Size = new System.Drawing.Size(100, 28);
            //
            // tablaFiltros
            //
            this.tablaFiltros.ColumnCount = 4;
            this.tablaFiltros.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tablaFiltros.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 172F));
            this.tablaFiltros.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 148F));
            this.tablaFiltros.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 108F));
            this.tablaFiltros.Dock = System.Windows.Forms.DockStyle.Top;
            this.tablaFiltros.Name = "tablaFiltros";
            this.tablaFiltros.RowCount = 1;
            this.tablaFiltros.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tablaFiltros.Size = new System.Drawing.Size(560, 56);
            this.tablaFiltros.TabIndex = 0;
            this.tablaFiltros.Controls.Add(this.campoBuscar, 0, 0);
            this.tablaFiltros.Controls.Add(this.marcoFiltroHabitacion, 1, 0);
            this.tablaFiltros.Controls.Add(this.marcoFiltroEstado, 2, 0);
            this.tablaFiltros.Controls.Add(this.chkSoloFuturas, 3, 0);
            //
            // campoBuscar
            //
            this.campoBuscar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.campoBuscar.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.campoBuscar.MaxLength = 60;
            this.campoBuscar.Name = "campoBuscar";
            this.campoBuscar.Placeholder = "Buscar cliente o habitación...";
            this.campoBuscar.Size = new System.Drawing.Size(200, 40);
            this.campoBuscar.TabIndex = 0;
            //
            // marcoFiltroHabitacion
            //
            this.marcoFiltroHabitacion.Name = "marcoFiltroHabitacion";
            this.marcoFiltroHabitacion.Size = new System.Drawing.Size(170, 40);
            this.marcoFiltroHabitacion.TabIndex = 1;
            this.marcoFiltroHabitacion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.marcoFiltroHabitacion.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.marcoFiltroHabitacion.Controls.Add(this.comboFiltroHabitacion);
            //
            // comboFiltroHabitacion
            //
            this.comboFiltroHabitacion.BackColor = ReservasHotel.UI.Controles.Paleta.SuperficieBaja;
            this.comboFiltroHabitacion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboFiltroHabitacion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.comboFiltroHabitacion.Font = ReservasHotel.UI.Controles.Tipografia.Entrada;
            this.comboFiltroHabitacion.ForeColor = ReservasHotel.UI.Controles.Paleta.Texto;
            this.comboFiltroHabitacion.FormattingEnabled = true;
            this.comboFiltroHabitacion.Location = new System.Drawing.Point(10, 6);
            this.comboFiltroHabitacion.Name = "comboFiltroHabitacion";
            this.comboFiltroHabitacion.Size = new System.Drawing.Size(150, 27);
            this.comboFiltroHabitacion.TabIndex = 0;
            //
            // marcoFiltroEstado
            //
            this.marcoFiltroEstado.Name = "marcoFiltroEstado";
            this.marcoFiltroEstado.Size = new System.Drawing.Size(140, 40);
            this.marcoFiltroEstado.TabIndex = 2;
            this.marcoFiltroEstado.Dock = System.Windows.Forms.DockStyle.Fill;
            this.marcoFiltroEstado.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.marcoFiltroEstado.Controls.Add(this.comboFiltroEstado);
            //
            // comboFiltroEstado
            //
            this.comboFiltroEstado.BackColor = ReservasHotel.UI.Controles.Paleta.SuperficieBaja;
            this.comboFiltroEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboFiltroEstado.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.comboFiltroEstado.Font = ReservasHotel.UI.Controles.Tipografia.Entrada;
            this.comboFiltroEstado.ForeColor = ReservasHotel.UI.Controles.Paleta.Texto;
            this.comboFiltroEstado.FormattingEnabled = true;
            this.comboFiltroEstado.Location = new System.Drawing.Point(10, 6);
            this.comboFiltroEstado.Name = "comboFiltroEstado";
            this.comboFiltroEstado.Size = new System.Drawing.Size(120, 27);
            this.comboFiltroEstado.TabIndex = 0;
            //
            // chkSoloFuturas
            //
            this.chkSoloFuturas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkSoloFuturas.Margin = new System.Windows.Forms.Padding(4, 0, 0, 0);
            this.chkSoloFuturas.Name = "chkSoloFuturas";
            this.chkSoloFuturas.Size = new System.Drawing.Size(104, 40);
            this.chkSoloFuturas.TabIndex = 3;
            this.chkSoloFuturas.Text = "Solo futuras";
            //
            // panelNueva
            //
            this.panelNueva.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelNueva.Margin = new System.Windows.Forms.Padding(0);
            this.panelNueva.Name = "panelNueva";
            this.panelNueva.TabIndex = 1;
            this.panelNueva.AutoScroll = true;
            this.panelNueva.AutoScrollMinSize = new System.Drawing.Size(0, 600);
            this.panelNueva.Controls.Add(this.marcoOcupacion);
            this.panelNueva.Controls.Add(this.lblOcupacion);
            this.panelNueva.Controls.Add(this.separadorNueva);
            this.panelNueva.Controls.Add(this.botonConfirmar);
            this.panelNueva.Controls.Add(this.panelResumen);
            this.panelNueva.Controls.Add(this.marcoHora);
            this.panelNueva.Controls.Add(this.lblHora);
            this.panelNueva.Controls.Add(this.marcoNoches);
            this.panelNueva.Controls.Add(this.lblNoches);
            this.panelNueva.Controls.Add(this.marcoEntrada);
            this.panelNueva.Controls.Add(this.lblEntrada);
            this.panelNueva.Controls.Add(this.lblDetalle);
            this.panelNueva.Controls.Add(this.marcoHabitacion);
            this.panelNueva.Controls.Add(this.lblHabitacion);
            this.panelNueva.Controls.Add(this.lblClienteFijo);
            this.panelNueva.Controls.Add(this.marcoCliente);
            this.panelNueva.Controls.Add(this.lblCliente);
            this.panelNueva.Controls.Add(this.lblTituloNueva);
            //
            // marcoOcupacion
            //
            this.marcoOcupacion.ColorRelleno = ReservasHotel.UI.Controles.Paleta.SuperficieBaja;
            this.marcoOcupacion.Location = new System.Drawing.Point(24, 530);
            this.marcoOcupacion.Name = "marcoOcupacion";
            this.marcoOcupacion.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
            this.marcoOcupacion.Radio = 12;
            this.marcoOcupacion.Size = new System.Drawing.Size(312, 86);
            this.marcoOcupacion.TabIndex = 17;
            this.marcoOcupacion.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.marcoOcupacion.Controls.Add(this.listaOcupacion);
            //
            // listaOcupacion
            //
            this.listaOcupacion.BackColor = ReservasHotel.UI.Controles.Paleta.SuperficieBaja;
            this.listaOcupacion.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.listaOcupacion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listaOcupacion.Font = ReservasHotel.UI.Controles.Tipografia.Mono;
            this.listaOcupacion.ForeColor = ReservasHotel.UI.Controles.Paleta.Texto;
            this.listaOcupacion.FormattingEnabled = true;
            this.listaOcupacion.IntegralHeight = false;
            this.listaOcupacion.Name = "listaOcupacion";
            this.listaOcupacion.SelectionMode = System.Windows.Forms.SelectionMode.None;
            this.listaOcupacion.TabIndex = 0;
            //
            // lblOcupacion
            //
            this.lblOcupacion.Font = ReservasHotel.UI.Controles.Tipografia.Etiqueta;
            this.lblOcupacion.ForeColor = ReservasHotel.UI.Controles.Paleta.Texto;
            this.lblOcupacion.Location = new System.Drawing.Point(24, 504);
            this.lblOcupacion.Name = "lblOcupacion";
            this.lblOcupacion.Size = new System.Drawing.Size(312, 22);
            this.lblOcupacion.TabIndex = 16;
            this.lblOcupacion.Text = "Ocupación próxima (60 días)";
            this.lblOcupacion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // separadorNueva
            //
            this.separadorNueva.BackColor = ReservasHotel.UI.Controles.Paleta.Borde;
            this.separadorNueva.Location = new System.Drawing.Point(24, 492);
            this.separadorNueva.Name = "separadorNueva";
            this.separadorNueva.Size = new System.Drawing.Size(312, 1);
            this.separadorNueva.TabIndex = 15;
            //
            // botonConfirmar
            //
            this.botonConfirmar.Name = "botonConfirmar";
            this.botonConfirmar.Location = new System.Drawing.Point(24, 432);
            this.botonConfirmar.Size = new System.Drawing.Size(312, 44);
            this.botonConfirmar.TabIndex = 14;
            this.botonConfirmar.Text = "Confirmar reserva";
            //
            // panelResumen
            //
            this.panelResumen.ColorRelleno = ReservasHotel.UI.Controles.Paleta.SuperficieVariante;
            this.panelResumen.Location = new System.Drawing.Point(24, 306);
            this.panelResumen.Name = "panelResumen";
            this.panelResumen.Radio = 12;
            this.panelResumen.Size = new System.Drawing.Size(312, 112);
            this.panelResumen.TabIndex = 13;
            this.panelResumen.Controls.Add(this.lblResTotal);
            this.panelResumen.Controls.Add(this.lblResTotalT);
            this.panelResumen.Controls.Add(this.lblResSalida);
            this.panelResumen.Controls.Add(this.lblResSalidaT);
            this.panelResumen.Controls.Add(this.lblResEntrada);
            this.panelResumen.Controls.Add(this.lblResEntradaT);
            this.panelResumen.Controls.Add(this.separadorResumen);
            //
            // lblResTotal
            //
            this.lblResTotal.Font = ReservasHotel.UI.Controles.Tipografia.Subtitulo;
            this.lblResTotal.ForeColor = ReservasHotel.UI.Controles.Paleta.Primario;
            this.lblResTotal.Location = new System.Drawing.Point(96, 72);
            this.lblResTotal.Name = "lblResTotal";
            this.lblResTotal.Size = new System.Drawing.Size(200, 30);
            this.lblResTotal.TabIndex = 6;
            this.lblResTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblResTotalT
            //
            this.lblResTotalT.Font = ReservasHotel.UI.Controles.Tipografia.Etiqueta;
            this.lblResTotalT.ForeColor = ReservasHotel.UI.Controles.Paleta.Texto;
            this.lblResTotalT.Location = new System.Drawing.Point(16, 74);
            this.lblResTotalT.Name = "lblResTotalT";
            this.lblResTotalT.Size = new System.Drawing.Size(80, 28);
            this.lblResTotalT.TabIndex = 5;
            this.lblResTotalT.Text = "Total";
            this.lblResTotalT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblResSalida
            //
            this.lblResSalida.Font = ReservasHotel.UI.Controles.Tipografia.Mono;
            this.lblResSalida.ForeColor = ReservasHotel.UI.Controles.Paleta.Texto;
            this.lblResSalida.Location = new System.Drawing.Point(96, 36);
            this.lblResSalida.Name = "lblResSalida";
            this.lblResSalida.Size = new System.Drawing.Size(184, 22);
            this.lblResSalida.TabIndex = 3;
            this.lblResSalida.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblResSalidaT
            //
            this.lblResSalidaT.Font = ReservasHotel.UI.Controles.Tipografia.TextoPequeno;
            this.lblResSalidaT.ForeColor = ReservasHotel.UI.Controles.Paleta.TextoSecundario;
            this.lblResSalidaT.Location = new System.Drawing.Point(16, 36);
            this.lblResSalidaT.Name = "lblResSalidaT";
            this.lblResSalidaT.Size = new System.Drawing.Size(80, 22);
            this.lblResSalidaT.TabIndex = 2;
            this.lblResSalidaT.Text = "Salida";
            this.lblResSalidaT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblResEntrada
            //
            this.lblResEntrada.Font = ReservasHotel.UI.Controles.Tipografia.Mono;
            this.lblResEntrada.ForeColor = ReservasHotel.UI.Controles.Paleta.Texto;
            this.lblResEntrada.Location = new System.Drawing.Point(96, 12);
            this.lblResEntrada.Name = "lblResEntrada";
            this.lblResEntrada.Size = new System.Drawing.Size(184, 22);
            this.lblResEntrada.TabIndex = 1;
            this.lblResEntrada.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblResEntradaT
            //
            this.lblResEntradaT.Font = ReservasHotel.UI.Controles.Tipografia.TextoPequeno;
            this.lblResEntradaT.ForeColor = ReservasHotel.UI.Controles.Paleta.TextoSecundario;
            this.lblResEntradaT.Location = new System.Drawing.Point(16, 12);
            this.lblResEntradaT.Name = "lblResEntradaT";
            this.lblResEntradaT.Size = new System.Drawing.Size(80, 22);
            this.lblResEntradaT.TabIndex = 0;
            this.lblResEntradaT.Text = "Entrada";
            this.lblResEntradaT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // separadorResumen
            //
            this.separadorResumen.BackColor = ReservasHotel.UI.Controles.Paleta.Borde;
            this.separadorResumen.Location = new System.Drawing.Point(16, 66);
            this.separadorResumen.Name = "separadorResumen";
            this.separadorResumen.Size = new System.Drawing.Size(280, 1);
            this.separadorResumen.TabIndex = 4;
            //
            // marcoHora
            //
            this.marcoHora.Location = new System.Drawing.Point(188, 260);
            this.marcoHora.Name = "marcoHora";
            this.marcoHora.Size = new System.Drawing.Size(148, 40);
            this.marcoHora.TabIndex = 12;
            this.marcoHora.Visible = false;
            this.marcoHora.Controls.Add(this.dtpHora);
            //
            // dtpHora
            //
            this.dtpHora.Font = ReservasHotel.UI.Controles.Tipografia.Entrada;
            this.dtpHora.Location = new System.Drawing.Point(10, 8);
            this.dtpHora.Name = "dtpHora";
            this.dtpHora.Size = new System.Drawing.Size(128, 25);
            this.dtpHora.TabIndex = 0;
            this.dtpHora.CustomFormat = "HH:mm";
            this.dtpHora.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpHora.ShowUpDown = true;
            //
            // lblHora
            //
            this.lblHora.Location = new System.Drawing.Point(188, 238);
            this.lblHora.Name = "lblHora";
            this.lblHora.Size = new System.Drawing.Size(148, 20);
            this.lblHora.TabIndex = 11;
            this.lblHora.Text = "Hora de inicio";
            this.lblHora.Visible = false;
            //
            // marcoNoches
            //
            this.marcoNoches.Location = new System.Drawing.Point(188, 260);
            this.marcoNoches.Name = "marcoNoches";
            this.marcoNoches.Size = new System.Drawing.Size(148, 40);
            this.marcoNoches.TabIndex = 10;
            this.marcoNoches.Controls.Add(this.numNoches);
            //
            // numNoches
            //
            this.numNoches.BackColor = ReservasHotel.UI.Controles.Paleta.SuperficieBaja;
            this.numNoches.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.numNoches.Font = ReservasHotel.UI.Controles.Tipografia.Entrada;
            this.numNoches.ForeColor = ReservasHotel.UI.Controles.Paleta.Texto;
            this.numNoches.Location = new System.Drawing.Point(10, 8);
            this.numNoches.Name = "numNoches";
            this.numNoches.Size = new System.Drawing.Size(128, 24);
            this.numNoches.TabIndex = 0;
            this.numNoches.Maximum = new decimal(new int[] { 30, 0, 0, 0 });
            this.numNoches.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numNoches.Value = new decimal(new int[] { 1, 0, 0, 0 });
            //
            // lblNoches
            //
            this.lblNoches.Location = new System.Drawing.Point(188, 238);
            this.lblNoches.Name = "lblNoches";
            this.lblNoches.Size = new System.Drawing.Size(148, 20);
            this.lblNoches.TabIndex = 9;
            this.lblNoches.Text = "Noches";
            //
            // marcoEntrada
            //
            this.marcoEntrada.Location = new System.Drawing.Point(24, 260);
            this.marcoEntrada.Name = "marcoEntrada";
            this.marcoEntrada.Size = new System.Drawing.Size(148, 40);
            this.marcoEntrada.TabIndex = 8;
            this.marcoEntrada.Controls.Add(this.dtpEntrada);
            //
            // dtpEntrada
            //
            this.dtpEntrada.Font = ReservasHotel.UI.Controles.Tipografia.Entrada;
            this.dtpEntrada.Location = new System.Drawing.Point(10, 8);
            this.dtpEntrada.Name = "dtpEntrada";
            this.dtpEntrada.Size = new System.Drawing.Size(128, 25);
            this.dtpEntrada.TabIndex = 0;
            this.dtpEntrada.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            //
            // lblEntrada
            //
            this.lblEntrada.Location = new System.Drawing.Point(24, 238);
            this.lblEntrada.Name = "lblEntrada";
            this.lblEntrada.Size = new System.Drawing.Size(148, 20);
            this.lblEntrada.TabIndex = 7;
            this.lblEntrada.Text = "Fecha de entrada";
            //
            // lblDetalle
            //
            this.lblDetalle.Font = ReservasHotel.UI.Controles.Tipografia.TextoPequeno;
            this.lblDetalle.ForeColor = ReservasHotel.UI.Controles.Paleta.TextoSecundario;
            this.lblDetalle.Location = new System.Drawing.Point(24, 196);
            this.lblDetalle.Name = "lblDetalle";
            this.lblDetalle.Size = new System.Drawing.Size(312, 36);
            this.lblDetalle.TabIndex = 6;
            //
            // marcoHabitacion
            //
            this.marcoHabitacion.Location = new System.Drawing.Point(24, 152);
            this.marcoHabitacion.Name = "marcoHabitacion";
            this.marcoHabitacion.Size = new System.Drawing.Size(312, 40);
            this.marcoHabitacion.TabIndex = 5;
            this.marcoHabitacion.Controls.Add(this.comboHabitacion);
            //
            // comboHabitacion
            //
            this.comboHabitacion.BackColor = ReservasHotel.UI.Controles.Paleta.SuperficieBaja;
            this.comboHabitacion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboHabitacion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.comboHabitacion.Font = ReservasHotel.UI.Controles.Tipografia.Entrada;
            this.comboHabitacion.ForeColor = ReservasHotel.UI.Controles.Paleta.Texto;
            this.comboHabitacion.FormattingEnabled = true;
            this.comboHabitacion.Location = new System.Drawing.Point(10, 6);
            this.comboHabitacion.Name = "comboHabitacion";
            this.comboHabitacion.Size = new System.Drawing.Size(292, 27);
            this.comboHabitacion.TabIndex = 0;
            //
            // lblHabitacion
            //
            this.lblHabitacion.Location = new System.Drawing.Point(24, 130);
            this.lblHabitacion.Name = "lblHabitacion";
            this.lblHabitacion.Size = new System.Drawing.Size(312, 20);
            this.lblHabitacion.TabIndex = 4;
            this.lblHabitacion.Text = "Habitación";
            //
            // lblClienteFijo
            //
            this.lblClienteFijo.Font = ReservasHotel.UI.Controles.Tipografia.Texto;
            this.lblClienteFijo.ForeColor = ReservasHotel.UI.Controles.Paleta.Texto;
            this.lblClienteFijo.Location = new System.Drawing.Point(24, 80);
            this.lblClienteFijo.Name = "lblClienteFijo";
            this.lblClienteFijo.Size = new System.Drawing.Size(312, 40);
            this.lblClienteFijo.TabIndex = 3;
            this.lblClienteFijo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblClienteFijo.Visible = false;
            //
            // marcoCliente
            //
            this.marcoCliente.Location = new System.Drawing.Point(24, 80);
            this.marcoCliente.Name = "marcoCliente";
            this.marcoCliente.Size = new System.Drawing.Size(312, 40);
            this.marcoCliente.TabIndex = 2;
            this.marcoCliente.Controls.Add(this.comboCliente);
            //
            // comboCliente
            //
            this.comboCliente.BackColor = ReservasHotel.UI.Controles.Paleta.SuperficieBaja;
            this.comboCliente.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboCliente.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.comboCliente.Font = ReservasHotel.UI.Controles.Tipografia.Entrada;
            this.comboCliente.ForeColor = ReservasHotel.UI.Controles.Paleta.Texto;
            this.comboCliente.FormattingEnabled = true;
            this.comboCliente.Location = new System.Drawing.Point(10, 6);
            this.comboCliente.Name = "comboCliente";
            this.comboCliente.Size = new System.Drawing.Size(292, 27);
            this.comboCliente.TabIndex = 0;
            //
            // lblCliente
            //
            this.lblCliente.Location = new System.Drawing.Point(24, 58);
            this.lblCliente.Name = "lblCliente";
            this.lblCliente.Size = new System.Drawing.Size(312, 20);
            this.lblCliente.TabIndex = 1;
            this.lblCliente.Text = "Cliente";
            //
            // lblTituloNueva
            //
            this.lblTituloNueva.Font = ReservasHotel.UI.Controles.Tipografia.Subtitulo;
            this.lblTituloNueva.ForeColor = ReservasHotel.UI.Controles.Paleta.Texto;
            this.lblTituloNueva.Location = new System.Drawing.Point(24, 18);
            this.lblTituloNueva.Name = "lblTituloNueva";
            this.lblTituloNueva.Size = new System.Drawing.Size(312, 30);
            this.lblTituloNueva.TabIndex = 0;
            this.lblTituloNueva.Text = "Nueva reserva";
            this.lblTituloNueva.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // encabezado
            //
            this.encabezado.Name = "encabezado";
            this.encabezado.Subtitulo = "Cree, reprograme o cancele reservas";
            this.encabezado.TabIndex = 0;
            this.encabezado.Titulo = "Reservas";
            //
            // botonReprogramar
            //
            this.botonReprogramar.Estilo = ReservasHotel.UI.Controles.EstiloBoton.Secundario;
            this.botonReprogramar.Icono = ReservasHotel.UI.Controles.Icono.EditarCalendario;
            this.botonReprogramar.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.botonReprogramar.Name = "botonReprogramar";
            this.botonReprogramar.Size = new System.Drawing.Size(148, 40);
            this.botonReprogramar.TabIndex = 0;
            this.botonReprogramar.Text = "Reprogramar";
            //
            // botonCancelarReserva
            //
            this.botonCancelarReserva.Estilo = ReservasHotel.UI.Controles.EstiloBoton.Peligro;
            this.botonCancelarReserva.Icono = ReservasHotel.UI.Controles.Icono.Cancelar;
            this.botonCancelarReserva.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.botonCancelarReserva.Name = "botonCancelarReserva";
            this.botonCancelarReserva.Size = new System.Drawing.Size(168, 40);
            this.botonCancelarReserva.TabIndex = 1;
            this.botonCancelarReserva.Text = "Cancelar reserva";
            //
            // botonCompletar
            //
            this.botonCompletar.Estilo = ReservasHotel.UI.Controles.EstiloBoton.Secundario;
            this.botonCompletar.Icono = ReservasHotel.UI.Controles.Icono.Completar;
            this.botonCompletar.Margin = new System.Windows.Forms.Padding(0);
            this.botonCompletar.Name = "botonCompletar";
            this.botonCompletar.Size = new System.Drawing.Size(188, 40);
            this.botonCompletar.TabIndex = 2;
            this.botonCompletar.Text = "Marcar completada";
            //
            // FrmReservas
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1047, 760);
            this.Name = "FrmReservas";
            this.Text = "Reservas";
            this.Controls.Add(this.panelCuerpo);
            this.Controls.Add(this.encabezado);
            this.panelCuerpo.ResumeLayout(false);
            this.tabla.ResumeLayout(false);
            this.panelGrid.ResumeLayout(false);
            this.marcoGrid.ResumeLayout(false);
            this.tablaFiltros.ResumeLayout(false);
            this.marcoFiltroHabitacion.ResumeLayout(false);
            this.marcoFiltroEstado.ResumeLayout(false);
            this.panelNueva.ResumeLayout(false);
            this.marcoOcupacion.ResumeLayout(false);
            this.panelResumen.ResumeLayout(false);
            this.marcoHora.ResumeLayout(false);
            this.marcoNoches.ResumeLayout(false);
            this.marcoEntrada.ResumeLayout(false);
            this.marcoHabitacion.ResumeLayout(false);
            this.marcoCliente.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridReservas)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numNoches)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelCuerpo;
        private System.Windows.Forms.TableLayoutPanel tabla;
        private ReservasHotel.UI.Controles.PanelRedondeado panelGrid;
        private ReservasHotel.UI.Controles.PanelRedondeado marcoGrid;
        private System.Windows.Forms.DataGridView gridReservas;
        private System.Windows.Forms.Label lblContador;
        private System.Windows.Forms.TableLayoutPanel tablaFiltros;
        private ReservasHotel.UI.Controles.CampoTexto campoBuscar;
        private ReservasHotel.UI.Controles.MarcoEntrada marcoFiltroHabitacion;
        private System.Windows.Forms.ComboBox comboFiltroHabitacion;
        private ReservasHotel.UI.Controles.MarcoEntrada marcoFiltroEstado;
        private System.Windows.Forms.ComboBox comboFiltroEstado;
        private ReservasHotel.UI.Controles.CasillaVerificacion chkSoloFuturas;
        private ReservasHotel.UI.Controles.PanelRedondeado panelNueva;
        private ReservasHotel.UI.Controles.PanelRedondeado marcoOcupacion;
        private System.Windows.Forms.ListBox listaOcupacion;
        private System.Windows.Forms.Label lblOcupacion;
        private System.Windows.Forms.Panel separadorNueva;
        private ReservasHotel.UI.Controles.Boton botonConfirmar;
        private ReservasHotel.UI.Controles.PanelRedondeado panelResumen;
        private System.Windows.Forms.Label lblResTotal;
        private System.Windows.Forms.Label lblResTotalT;
        private System.Windows.Forms.Label lblResSalida;
        private System.Windows.Forms.Label lblResSalidaT;
        private System.Windows.Forms.Label lblResEntrada;
        private System.Windows.Forms.Label lblResEntradaT;
        private System.Windows.Forms.Panel separadorResumen;
        private ReservasHotel.UI.Controles.MarcoEntrada marcoHora;
        private System.Windows.Forms.DateTimePicker dtpHora;
        private ReservasHotel.UI.Controles.EtiquetaCampo lblHora;
        private ReservasHotel.UI.Controles.MarcoEntrada marcoNoches;
        private System.Windows.Forms.NumericUpDown numNoches;
        private ReservasHotel.UI.Controles.EtiquetaCampo lblNoches;
        private ReservasHotel.UI.Controles.MarcoEntrada marcoEntrada;
        private System.Windows.Forms.DateTimePicker dtpEntrada;
        private ReservasHotel.UI.Controles.EtiquetaCampo lblEntrada;
        private System.Windows.Forms.Label lblDetalle;
        private ReservasHotel.UI.Controles.MarcoEntrada marcoHabitacion;
        private System.Windows.Forms.ComboBox comboHabitacion;
        private ReservasHotel.UI.Controles.EtiquetaCampo lblHabitacion;
        private System.Windows.Forms.Label lblClienteFijo;
        private ReservasHotel.UI.Controles.MarcoEntrada marcoCliente;
        private System.Windows.Forms.ComboBox comboCliente;
        private ReservasHotel.UI.Controles.EtiquetaCampo lblCliente;
        private System.Windows.Forms.Label lblTituloNueva;
        private ReservasHotel.UI.Controles.EncabezadoModulo encabezado;
        private ReservasHotel.UI.Controles.Boton botonReprogramar;
        private ReservasHotel.UI.Controles.Boton botonCancelarReserva;
        private ReservasHotel.UI.Controles.Boton botonCompletar;
    }
}
