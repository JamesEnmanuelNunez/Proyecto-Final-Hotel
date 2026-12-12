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
            this.encabezado = new ReservasHotel.UI.Controles.EncabezadoModulo();
            this.botonReprogramar = new ReservasHotel.UI.Controles.Boton();
            this.botonCancelarReserva = new ReservasHotel.UI.Controles.Boton();
            this.botonCompletar = new ReservasHotel.UI.Controles.Boton();
            this.panelCuerpo = new System.Windows.Forms.Panel();
            this.tabla = new System.Windows.Forms.TableLayoutPanel();
            this.panelGrid = new ReservasHotel.UI.Controles.PanelRedondeado();
            this.gridReservas = new System.Windows.Forms.DataGridView();
            this.lblContador = new System.Windows.Forms.Label();
            this.flujoFiltros = new System.Windows.Forms.FlowLayoutPanel();
            this.comboFiltroHabitacion = new System.Windows.Forms.ComboBox();
            this.comboFiltroEstado = new System.Windows.Forms.ComboBox();
            this.chkSoloFuturas = new ReservasHotel.UI.Controles.CasillaVerificacion();
            this.campoBuscar = new ReservasHotel.UI.Controles.CampoTexto();
            this.panelNueva = new ReservasHotel.UI.Controles.PanelRedondeado();
            this.listaOcupacion = new System.Windows.Forms.ListBox();
            this.lblOcupacion = new System.Windows.Forms.Label();
            this.botonConfirmar = new ReservasHotel.UI.Controles.Boton();
            this.panelResumen = new ReservasHotel.UI.Controles.PanelRedondeado();
            this.lblResTotal = new System.Windows.Forms.Label();
            this.lblResTotalT = new System.Windows.Forms.Label();
            this.lblResSalida = new System.Windows.Forms.Label();
            this.lblResSalidaT = new System.Windows.Forms.Label();
            this.lblResEntrada = new System.Windows.Forms.Label();
            this.lblResEntradaT = new System.Windows.Forms.Label();
            this.numNoches = new System.Windows.Forms.NumericUpDown();
            this.lblNoches = new ReservasHotel.UI.Controles.EtiquetaCampo();
            this.dtpHora = new System.Windows.Forms.DateTimePicker();
            this.lblHora = new ReservasHotel.UI.Controles.EtiquetaCampo();
            this.dtpEntrada = new System.Windows.Forms.DateTimePicker();
            this.lblEntrada = new ReservasHotel.UI.Controles.EtiquetaCampo();
            this.lblDetalle = new System.Windows.Forms.Label();
            this.comboHabitacion = new System.Windows.Forms.ComboBox();
            this.lblHabitacion = new ReservasHotel.UI.Controles.EtiquetaCampo();
            this.lblClienteFijo = new System.Windows.Forms.Label();
            this.comboCliente = new System.Windows.Forms.ComboBox();
            this.lblCliente = new ReservasHotel.UI.Controles.EtiquetaCampo();
            this.lblTituloNueva = new System.Windows.Forms.Label();
            this.panelCuerpo.SuspendLayout();
            this.tabla.SuspendLayout();
            this.panelGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridReservas)).BeginInit();
            this.flujoFiltros.SuspendLayout();
            this.panelNueva.SuspendLayout();
            this.panelResumen.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numNoches)).BeginInit();
            this.SuspendLayout();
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
            this.botonReprogramar.BackColor = ReservasHotel.UI.Controles.Paleta.FondoContenido;
            this.botonReprogramar.Font = ReservasHotel.UI.Controles.Tipografia.BotonMediano;
            this.botonReprogramar.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.botonReprogramar.Name = "botonReprogramar";
            this.botonReprogramar.Primario = false;
            this.botonReprogramar.Size = new System.Drawing.Size(140, 38);
            this.botonReprogramar.TabIndex = 0;
            this.botonReprogramar.Text = "Reprogramar";
            //
            // botonCancelarReserva
            //
            this.botonCancelarReserva.BackColor = ReservasHotel.UI.Controles.Paleta.FondoContenido;
            this.botonCancelarReserva.Font = ReservasHotel.UI.Controles.Tipografia.BotonMediano;
            this.botonCancelarReserva.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.botonCancelarReserva.Name = "botonCancelarReserva";
            this.botonCancelarReserva.Primario = false;
            this.botonCancelarReserva.Size = new System.Drawing.Size(150, 38);
            this.botonCancelarReserva.TabIndex = 1;
            this.botonCancelarReserva.Text = "Cancelar reserva";
            //
            // botonCompletar
            //
            this.botonCompletar.BackColor = ReservasHotel.UI.Controles.Paleta.FondoContenido;
            this.botonCompletar.Font = ReservasHotel.UI.Controles.Tipografia.BotonMediano;
            this.botonCompletar.Margin = new System.Windows.Forms.Padding(0);
            this.botonCompletar.Name = "botonCompletar";
            this.botonCompletar.Primario = false;
            this.botonCompletar.Size = new System.Drawing.Size(150, 38);
            this.botonCompletar.TabIndex = 2;
            this.botonCompletar.Text = "Marcar completada";
            //
            // panelCuerpo
            //
            this.panelCuerpo.Controls.Add(this.tabla);
            this.panelCuerpo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCuerpo.Name = "panelCuerpo";
            this.panelCuerpo.Padding = new System.Windows.Forms.Padding(24, 20, 24, 24);
            this.panelCuerpo.TabIndex = 1;
            //
            // tabla
            //
            this.tabla.ColumnCount = 2;
            this.tabla.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tabla.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 376F));
            this.tabla.Controls.Add(this.panelGrid, 0, 0);
            this.tabla.Controls.Add(this.panelNueva, 1, 0);
            this.tabla.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabla.Name = "tabla";
            this.tabla.RowCount = 1;
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tabla.TabIndex = 0;
            //
            // panelGrid
            //
            this.panelGrid.ColorBorde = ReservasHotel.UI.Controles.Paleta.BordeSuave;
            this.panelGrid.Controls.Add(this.gridReservas);
            this.panelGrid.Controls.Add(this.lblContador);
            this.panelGrid.Controls.Add(this.flujoFiltros);
            this.panelGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelGrid.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.panelGrid.Name = "panelGrid";
            this.panelGrid.Padding = new System.Windows.Forms.Padding(14, 12, 14, 12);
            this.panelGrid.Radio = 10;
            this.panelGrid.TabIndex = 0;
            //
            // gridReservas
            //
            this.gridReservas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridReservas.Name = "gridReservas";
            this.gridReservas.TabIndex = 2;
            //
            // lblContador
            //
            this.lblContador.BackColor = System.Drawing.Color.White;
            this.lblContador.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblContador.Font = ReservasHotel.UI.Controles.Tipografia.TextoPequeno;
            this.lblContador.ForeColor = ReservasHotel.UI.Controles.Paleta.TextoSecundario;
            this.lblContador.Height = 26;
            this.lblContador.Name = "lblContador";
            this.lblContador.TabIndex = 1;
            this.lblContador.Text = "0 reservas";
            this.lblContador.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            //
            // flujoFiltros
            //
            this.flujoFiltros.BackColor = System.Drawing.Color.White;
            this.flujoFiltros.Controls.Add(this.comboFiltroHabitacion);
            this.flujoFiltros.Controls.Add(this.comboFiltroEstado);
            this.flujoFiltros.Controls.Add(this.chkSoloFuturas);
            this.flujoFiltros.Controls.Add(this.campoBuscar);
            this.flujoFiltros.Dock = System.Windows.Forms.DockStyle.Top;
            this.flujoFiltros.Height = 88;
            this.flujoFiltros.Name = "flujoFiltros";
            this.flujoFiltros.TabIndex = 0;
            //
            // comboFiltroHabitacion
            //
            this.comboFiltroHabitacion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboFiltroHabitacion.Font = ReservasHotel.UI.Controles.Tipografia.Texto;
            this.comboFiltroHabitacion.Margin = new System.Windows.Forms.Padding(0, 0, 10, 10);
            this.comboFiltroHabitacion.Name = "comboFiltroHabitacion";
            this.comboFiltroHabitacion.Size = new System.Drawing.Size(170, 25);
            this.comboFiltroHabitacion.TabIndex = 0;
            //
            // comboFiltroEstado
            //
            this.comboFiltroEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboFiltroEstado.Font = ReservasHotel.UI.Controles.Tipografia.Texto;
            this.comboFiltroEstado.Margin = new System.Windows.Forms.Padding(0, 0, 10, 10);
            this.comboFiltroEstado.Name = "comboFiltroEstado";
            this.comboFiltroEstado.Size = new System.Drawing.Size(130, 25);
            this.comboFiltroEstado.TabIndex = 1;
            //
            // chkSoloFuturas
            //
            this.chkSoloFuturas.BackColor = System.Drawing.Color.White;
            this.chkSoloFuturas.Font = ReservasHotel.UI.Controles.Tipografia.TextoPequeno;
            this.chkSoloFuturas.Margin = new System.Windows.Forms.Padding(4, 3, 0, 10);
            this.chkSoloFuturas.Name = "chkSoloFuturas";
            this.chkSoloFuturas.Size = new System.Drawing.Size(120, 22);
            this.chkSoloFuturas.TabIndex = 2;
            this.chkSoloFuturas.Text = "Solo futuras";
            //
            // campoBuscar
            //
            this.campoBuscar.Margin = new System.Windows.Forms.Padding(0);
            this.campoBuscar.MaxLength = 60;
            this.campoBuscar.Name = "campoBuscar";
            this.campoBuscar.Size = new System.Drawing.Size(300, 38);
            this.campoBuscar.TabIndex = 3;
            //
            // panelNueva
            //
            this.panelNueva.ColorBorde = ReservasHotel.UI.Controles.Paleta.BordeSuave;
            this.panelNueva.Controls.Add(this.listaOcupacion);
            this.panelNueva.Controls.Add(this.lblOcupacion);
            this.panelNueva.Controls.Add(this.botonConfirmar);
            this.panelNueva.Controls.Add(this.panelResumen);
            this.panelNueva.Controls.Add(this.numNoches);
            this.panelNueva.Controls.Add(this.lblNoches);
            this.panelNueva.Controls.Add(this.dtpHora);
            this.panelNueva.Controls.Add(this.lblHora);
            this.panelNueva.Controls.Add(this.dtpEntrada);
            this.panelNueva.Controls.Add(this.lblEntrada);
            this.panelNueva.Controls.Add(this.lblDetalle);
            this.panelNueva.Controls.Add(this.comboHabitacion);
            this.panelNueva.Controls.Add(this.lblHabitacion);
            this.panelNueva.Controls.Add(this.lblClienteFijo);
            this.panelNueva.Controls.Add(this.comboCliente);
            this.panelNueva.Controls.Add(this.lblCliente);
            this.panelNueva.Controls.Add(this.lblTituloNueva);
            this.panelNueva.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelNueva.Margin = new System.Windows.Forms.Padding(0);
            this.panelNueva.Name = "panelNueva";
            this.panelNueva.Radio = 10;
            this.panelNueva.Size = new System.Drawing.Size(376, 548);
            this.panelNueva.TabIndex = 1;
            //
            // listaOcupacion
            //
            this.listaOcupacion.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.listaOcupacion.BackColor = ReservasHotel.UI.Controles.Paleta.FilaAlterna;
            this.listaOcupacion.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.listaOcupacion.Font = ReservasHotel.UI.Controles.Tipografia.TextoPequeno;
            this.listaOcupacion.ForeColor = ReservasHotel.UI.Controles.Paleta.TextoEtiqueta;
            this.listaOcupacion.FormattingEnabled = true;
            this.listaOcupacion.IntegralHeight = false;
            this.listaOcupacion.Location = new System.Drawing.Point(16, 450);
            this.listaOcupacion.Name = "listaOcupacion";
            this.listaOcupacion.SelectionMode = System.Windows.Forms.SelectionMode.None;
            this.listaOcupacion.Size = new System.Drawing.Size(344, 76);
            this.listaOcupacion.TabIndex = 16;
            //
            // lblOcupacion
            //
            this.lblOcupacion.Font = ReservasHotel.UI.Controles.Tipografia.Etiqueta;
            this.lblOcupacion.ForeColor = ReservasHotel.UI.Controles.Paleta.TextoEtiqueta;
            this.lblOcupacion.Location = new System.Drawing.Point(16, 426);
            this.lblOcupacion.Name = "lblOcupacion";
            this.lblOcupacion.Size = new System.Drawing.Size(344, 20);
            this.lblOcupacion.TabIndex = 15;
            this.lblOcupacion.Text = "Ocupación próxima (60 días)";
            //
            // botonConfirmar
            //
            this.botonConfirmar.BackColor = System.Drawing.Color.White;
            this.botonConfirmar.Font = ReservasHotel.UI.Controles.Tipografia.BotonMediano;
            this.botonConfirmar.Location = new System.Drawing.Point(16, 368);
            this.botonConfirmar.Name = "botonConfirmar";
            this.botonConfirmar.Size = new System.Drawing.Size(344, 44);
            this.botonConfirmar.TabIndex = 14;
            this.botonConfirmar.Text = "Confirmar reserva";
            //
            // panelResumen
            //
            this.panelResumen.ColorBorde = ReservasHotel.UI.Controles.Paleta.AzulAvisoBorde;
            this.panelResumen.ColorRelleno = ReservasHotel.UI.Controles.Paleta.AzulAvisoFondo;
            this.panelResumen.Controls.Add(this.lblResTotal);
            this.panelResumen.Controls.Add(this.lblResTotalT);
            this.panelResumen.Controls.Add(this.lblResSalida);
            this.panelResumen.Controls.Add(this.lblResSalidaT);
            this.panelResumen.Controls.Add(this.lblResEntrada);
            this.panelResumen.Controls.Add(this.lblResEntradaT);
            this.panelResumen.Location = new System.Drawing.Point(16, 262);
            this.panelResumen.Name = "panelResumen";
            this.panelResumen.Radio = 10;
            this.panelResumen.Size = new System.Drawing.Size(344, 92);
            this.panelResumen.TabIndex = 13;
            //
            // lblResTotal
            //
            this.lblResTotal.BackColor = System.Drawing.Color.Transparent;
            this.lblResTotal.Font = ReservasHotel.UI.Controles.Tipografia.BotonMediano;
            this.lblResTotal.ForeColor = ReservasHotel.UI.Controles.Paleta.AzulAvisoTexto;
            this.lblResTotal.Location = new System.Drawing.Point(104, 62);
            this.lblResTotal.Name = "lblResTotal";
            this.lblResTotal.Size = new System.Drawing.Size(230, 22);
            this.lblResTotal.TabIndex = 5;
            //
            // lblResTotalT
            //
            this.lblResTotalT.BackColor = System.Drawing.Color.Transparent;
            this.lblResTotalT.Font = ReservasHotel.UI.Controles.Tipografia.Etiqueta;
            this.lblResTotalT.ForeColor = ReservasHotel.UI.Controles.Paleta.AzulAvisoTexto;
            this.lblResTotalT.Location = new System.Drawing.Point(14, 62);
            this.lblResTotalT.Name = "lblResTotalT";
            this.lblResTotalT.Size = new System.Drawing.Size(86, 22);
            this.lblResTotalT.TabIndex = 4;
            this.lblResTotalT.Text = "Total";
            //
            // lblResSalida
            //
            this.lblResSalida.BackColor = System.Drawing.Color.Transparent;
            this.lblResSalida.Font = ReservasHotel.UI.Controles.Tipografia.Texto;
            this.lblResSalida.ForeColor = ReservasHotel.UI.Controles.Paleta.TextoTitulo;
            this.lblResSalida.Location = new System.Drawing.Point(104, 36);
            this.lblResSalida.Name = "lblResSalida";
            this.lblResSalida.Size = new System.Drawing.Size(230, 22);
            this.lblResSalida.TabIndex = 3;
            //
            // lblResSalidaT
            //
            this.lblResSalidaT.BackColor = System.Drawing.Color.Transparent;
            this.lblResSalidaT.Font = ReservasHotel.UI.Controles.Tipografia.Etiqueta;
            this.lblResSalidaT.ForeColor = ReservasHotel.UI.Controles.Paleta.AzulAvisoTexto;
            this.lblResSalidaT.Location = new System.Drawing.Point(14, 36);
            this.lblResSalidaT.Name = "lblResSalidaT";
            this.lblResSalidaT.Size = new System.Drawing.Size(86, 22);
            this.lblResSalidaT.TabIndex = 2;
            this.lblResSalidaT.Text = "Salida";
            //
            // lblResEntrada
            //
            this.lblResEntrada.BackColor = System.Drawing.Color.Transparent;
            this.lblResEntrada.Font = ReservasHotel.UI.Controles.Tipografia.Texto;
            this.lblResEntrada.ForeColor = ReservasHotel.UI.Controles.Paleta.TextoTitulo;
            this.lblResEntrada.Location = new System.Drawing.Point(104, 10);
            this.lblResEntrada.Name = "lblResEntrada";
            this.lblResEntrada.Size = new System.Drawing.Size(230, 22);
            this.lblResEntrada.TabIndex = 1;
            //
            // lblResEntradaT
            //
            this.lblResEntradaT.BackColor = System.Drawing.Color.Transparent;
            this.lblResEntradaT.Font = ReservasHotel.UI.Controles.Tipografia.Etiqueta;
            this.lblResEntradaT.ForeColor = ReservasHotel.UI.Controles.Paleta.AzulAvisoTexto;
            this.lblResEntradaT.Location = new System.Drawing.Point(14, 10);
            this.lblResEntradaT.Name = "lblResEntradaT";
            this.lblResEntradaT.Size = new System.Drawing.Size(86, 22);
            this.lblResEntradaT.TabIndex = 0;
            this.lblResEntradaT.Text = "Entrada";
            //
            // numNoches
            //
            this.numNoches.Font = ReservasHotel.UI.Controles.Tipografia.Texto;
            this.numNoches.Location = new System.Drawing.Point(202, 224);
            this.numNoches.Maximum = new decimal(new int[] { 30, 0, 0, 0 });
            this.numNoches.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numNoches.Name = "numNoches";
            this.numNoches.Size = new System.Drawing.Size(90, 25);
            this.numNoches.TabIndex = 12;
            this.numNoches.Value = new decimal(new int[] { 1, 0, 0, 0 });
            //
            // lblNoches
            //
            this.lblNoches.BackColor = System.Drawing.Color.White;
            this.lblNoches.Location = new System.Drawing.Point(202, 202);
            this.lblNoches.Name = "lblNoches";
            this.lblNoches.Size = new System.Drawing.Size(150, 18);
            this.lblNoches.TabIndex = 11;
            this.lblNoches.Text = "Noches";
            //
            // dtpHora
            //
            this.dtpHora.CustomFormat = "HH:mm";
            this.dtpHora.Font = ReservasHotel.UI.Controles.Tipografia.Texto;
            this.dtpHora.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpHora.Location = new System.Drawing.Point(202, 224);
            this.dtpHora.Name = "dtpHora";
            this.dtpHora.ShowUpDown = true;
            this.dtpHora.Size = new System.Drawing.Size(90, 25);
            this.dtpHora.TabIndex = 10;
            this.dtpHora.Visible = false;
            //
            // lblHora
            //
            this.lblHora.BackColor = System.Drawing.Color.White;
            this.lblHora.Location = new System.Drawing.Point(202, 202);
            this.lblHora.Name = "lblHora";
            this.lblHora.Size = new System.Drawing.Size(150, 18);
            this.lblHora.TabIndex = 9;
            this.lblHora.Text = "Hora de inicio";
            this.lblHora.Visible = false;
            //
            // dtpEntrada
            //
            this.dtpEntrada.Font = ReservasHotel.UI.Controles.Tipografia.Texto;
            this.dtpEntrada.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpEntrada.Location = new System.Drawing.Point(16, 224);
            this.dtpEntrada.Name = "dtpEntrada";
            this.dtpEntrada.Size = new System.Drawing.Size(170, 25);
            this.dtpEntrada.TabIndex = 8;
            //
            // lblEntrada
            //
            this.lblEntrada.BackColor = System.Drawing.Color.White;
            this.lblEntrada.Location = new System.Drawing.Point(16, 202);
            this.lblEntrada.Name = "lblEntrada";
            this.lblEntrada.Size = new System.Drawing.Size(170, 18);
            this.lblEntrada.TabIndex = 7;
            this.lblEntrada.Text = "Fecha de entrada";
            //
            // lblDetalle
            //
            this.lblDetalle.Font = ReservasHotel.UI.Controles.Tipografia.TextoPequeno;
            this.lblDetalle.ForeColor = ReservasHotel.UI.Controles.Paleta.TextoSecundario;
            this.lblDetalle.Location = new System.Drawing.Point(16, 160);
            this.lblDetalle.Name = "lblDetalle";
            this.lblDetalle.Size = new System.Drawing.Size(344, 36);
            this.lblDetalle.TabIndex = 6;
            //
            // comboHabitacion
            //
            this.comboHabitacion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboHabitacion.Font = ReservasHotel.UI.Controles.Tipografia.Texto;
            this.comboHabitacion.Location = new System.Drawing.Point(16, 130);
            this.comboHabitacion.Name = "comboHabitacion";
            this.comboHabitacion.Size = new System.Drawing.Size(344, 25);
            this.comboHabitacion.TabIndex = 5;
            //
            // lblHabitacion
            //
            this.lblHabitacion.BackColor = System.Drawing.Color.White;
            this.lblHabitacion.Location = new System.Drawing.Point(16, 108);
            this.lblHabitacion.Name = "lblHabitacion";
            this.lblHabitacion.Size = new System.Drawing.Size(344, 18);
            this.lblHabitacion.TabIndex = 4;
            this.lblHabitacion.Text = "Habitación";
            //
            // lblClienteFijo
            //
            this.lblClienteFijo.Font = ReservasHotel.UI.Controles.Tipografia.Texto;
            this.lblClienteFijo.ForeColor = ReservasHotel.UI.Controles.Paleta.TextoTitulo;
            this.lblClienteFijo.Location = new System.Drawing.Point(16, 74);
            this.lblClienteFijo.Name = "lblClienteFijo";
            this.lblClienteFijo.Size = new System.Drawing.Size(344, 24);
            this.lblClienteFijo.TabIndex = 3;
            this.lblClienteFijo.Visible = false;
            //
            // comboCliente
            //
            this.comboCliente.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboCliente.Font = ReservasHotel.UI.Controles.Tipografia.Texto;
            this.comboCliente.Location = new System.Drawing.Point(16, 72);
            this.comboCliente.Name = "comboCliente";
            this.comboCliente.Size = new System.Drawing.Size(344, 25);
            this.comboCliente.TabIndex = 2;
            //
            // lblCliente
            //
            this.lblCliente.BackColor = System.Drawing.Color.White;
            this.lblCliente.Location = new System.Drawing.Point(16, 50);
            this.lblCliente.Name = "lblCliente";
            this.lblCliente.Size = new System.Drawing.Size(344, 18);
            this.lblCliente.TabIndex = 1;
            this.lblCliente.Text = "Cliente";
            //
            // lblTituloNueva
            //
            this.lblTituloNueva.BackColor = System.Drawing.Color.White;
            this.lblTituloNueva.Font = ReservasHotel.UI.Controles.Tipografia.BotonMediano;
            this.lblTituloNueva.ForeColor = ReservasHotel.UI.Controles.Paleta.TextoTitulo;
            this.lblTituloNueva.Location = new System.Drawing.Point(16, 14);
            this.lblTituloNueva.Name = "lblTituloNueva";
            this.lblTituloNueva.Size = new System.Drawing.Size(344, 26);
            this.lblTituloNueva.TabIndex = 0;
            this.lblTituloNueva.Text = "Nueva reserva";
            //
            // FrmReservas
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1040, 760);
            this.Controls.Add(this.panelCuerpo);
            this.Controls.Add(this.encabezado);
            this.Name = "FrmReservas";
            this.Text = "Reservas";
            this.panelCuerpo.ResumeLayout(false);
            this.tabla.ResumeLayout(false);
            this.panelGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridReservas)).EndInit();
            this.flujoFiltros.ResumeLayout(false);
            this.panelNueva.ResumeLayout(false);
            this.panelResumen.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numNoches)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private ReservasHotel.UI.Controles.EncabezadoModulo encabezado;
        private ReservasHotel.UI.Controles.Boton botonReprogramar;
        private ReservasHotel.UI.Controles.Boton botonCancelarReserva;
        private ReservasHotel.UI.Controles.Boton botonCompletar;
        private System.Windows.Forms.Panel panelCuerpo;
        private System.Windows.Forms.TableLayoutPanel tabla;
        private ReservasHotel.UI.Controles.PanelRedondeado panelGrid;
        private System.Windows.Forms.DataGridView gridReservas;
        private System.Windows.Forms.Label lblContador;
        private System.Windows.Forms.FlowLayoutPanel flujoFiltros;
        private System.Windows.Forms.ComboBox comboFiltroHabitacion;
        private System.Windows.Forms.ComboBox comboFiltroEstado;
        private ReservasHotel.UI.Controles.CasillaVerificacion chkSoloFuturas;
        private ReservasHotel.UI.Controles.CampoTexto campoBuscar;
        private ReservasHotel.UI.Controles.PanelRedondeado panelNueva;
        private System.Windows.Forms.ListBox listaOcupacion;
        private System.Windows.Forms.Label lblOcupacion;
        private ReservasHotel.UI.Controles.Boton botonConfirmar;
        private ReservasHotel.UI.Controles.PanelRedondeado panelResumen;
        private System.Windows.Forms.Label lblResTotal;
        private System.Windows.Forms.Label lblResTotalT;
        private System.Windows.Forms.Label lblResSalida;
        private System.Windows.Forms.Label lblResSalidaT;
        private System.Windows.Forms.Label lblResEntrada;
        private System.Windows.Forms.Label lblResEntradaT;
        private System.Windows.Forms.NumericUpDown numNoches;
        private ReservasHotel.UI.Controles.EtiquetaCampo lblNoches;
        private System.Windows.Forms.DateTimePicker dtpHora;
        private ReservasHotel.UI.Controles.EtiquetaCampo lblHora;
        private System.Windows.Forms.DateTimePicker dtpEntrada;
        private ReservasHotel.UI.Controles.EtiquetaCampo lblEntrada;
        private System.Windows.Forms.Label lblDetalle;
        private System.Windows.Forms.ComboBox comboHabitacion;
        private ReservasHotel.UI.Controles.EtiquetaCampo lblHabitacion;
        private System.Windows.Forms.Label lblClienteFijo;
        private System.Windows.Forms.ComboBox comboCliente;
        private ReservasHotel.UI.Controles.EtiquetaCampo lblCliente;
        private System.Windows.Forms.Label lblTituloNueva;
    }
}
