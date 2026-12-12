namespace ReservasHotel.UI
{
    partial class FrmServicios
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
            this.components = new System.ComponentModel.Container();
            this.panelCuerpo = new System.Windows.Forms.Panel();
            this.tabla = new System.Windows.Forms.TableLayoutPanel();
            this.panelGrid = new ReservasHotel.UI.Controles.PanelRedondeado();
            this.marcoGrid = new ReservasHotel.UI.Controles.PanelRedondeado();
            this.gridServicios = new System.Windows.Forms.DataGridView();
            this.lblContador = new System.Windows.Forms.Label();
            this.tablaFiltros = new System.Windows.Forms.TableLayoutPanel();
            this.campoBuscar = new ReservasHotel.UI.Controles.CampoTexto();
            this.marcoFiltroEstado = new ReservasHotel.UI.Controles.MarcoEntrada();
            this.comboFiltroEstado = new System.Windows.Forms.ComboBox();
            this.panelEdicion = new ReservasHotel.UI.Controles.PanelRedondeado();
            this.lblNotaDuracion = new System.Windows.Forms.Label();
            this.botonEliminar = new ReservasHotel.UI.Controles.Boton();
            this.botonEstado = new ReservasHotel.UI.Controles.Boton();
            this.botonGuardar = new ReservasHotel.UI.Controles.Boton();
            this.chkActiva = new ReservasHotel.UI.Controles.CasillaVerificacion();
            this.marcoUnidad = new ReservasHotel.UI.Controles.MarcoEntrada();
            this.comboUnidad = new System.Windows.Forms.ComboBox();
            this.marcoDuracion = new ReservasHotel.UI.Controles.MarcoEntrada();
            this.numDuracion = new System.Windows.Forms.NumericUpDown();
            this.lblDuracion = new ReservasHotel.UI.Controles.EtiquetaCampo();
            this.marcoPrecio = new ReservasHotel.UI.Controles.MarcoEntrada();
            this.numPrecio = new System.Windows.Forms.NumericUpDown();
            this.lblPrecio = new ReservasHotel.UI.Controles.EtiquetaCampo();
            this.marcoDescripcion = new ReservasHotel.UI.Controles.MarcoEntrada();
            this.txtDescripcion = new System.Windows.Forms.TextBox();
            this.lblDescripcion = new ReservasHotel.UI.Controles.EtiquetaCampo();
            this.campoNombre = new ReservasHotel.UI.Controles.CampoTexto();
            this.lblNombre = new ReservasHotel.UI.Controles.EtiquetaCampo();
            this.lblTituloEdicion = new System.Windows.Forms.Label();
            this.encabezado = new ReservasHotel.UI.Controles.EncabezadoModulo();
            this.botonNuevo = new ReservasHotel.UI.Controles.Boton();
            this.errores = new System.Windows.Forms.ErrorProvider(this.components);
            this.panelCuerpo.SuspendLayout();
            this.tabla.SuspendLayout();
            this.panelGrid.SuspendLayout();
            this.marcoGrid.SuspendLayout();
            this.tablaFiltros.SuspendLayout();
            this.marcoFiltroEstado.SuspendLayout();
            this.panelEdicion.SuspendLayout();
            this.marcoUnidad.SuspendLayout();
            this.marcoDuracion.SuspendLayout();
            this.marcoPrecio.SuspendLayout();
            this.marcoDescripcion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridServicios)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDuracion)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPrecio)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errores)).BeginInit();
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
            this.tabla.Controls.Add(this.panelEdicion, 1, 0);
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
            this.marcoGrid.Controls.Add(this.gridServicios);
            //
            // gridServicios
            //
            this.gridServicios.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridServicios.Name = "gridServicios";
            this.gridServicios.TabIndex = 0;
            //
            // lblContador
            //
            this.lblContador.Font = ReservasHotel.UI.Controles.Tipografia.TextoPequeno;
            this.lblContador.ForeColor = ReservasHotel.UI.Controles.Paleta.TextoSecundario;
            this.lblContador.Name = "lblContador";
            this.lblContador.TabIndex = 1;
            this.lblContador.Text = "0 habitaciones";
            this.lblContador.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.lblContador.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblContador.Size = new System.Drawing.Size(100, 28);
            //
            // tablaFiltros
            //
            this.tablaFiltros.ColumnCount = 2;
            this.tablaFiltros.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tablaFiltros.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            this.tablaFiltros.Dock = System.Windows.Forms.DockStyle.Top;
            this.tablaFiltros.Name = "tablaFiltros";
            this.tablaFiltros.RowCount = 1;
            this.tablaFiltros.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tablaFiltros.Size = new System.Drawing.Size(560, 56);
            this.tablaFiltros.TabIndex = 0;
            this.tablaFiltros.Controls.Add(this.campoBuscar, 0, 0);
            this.tablaFiltros.Controls.Add(this.marcoFiltroEstado, 1, 0);
            //
            // campoBuscar
            //
            this.campoBuscar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.campoBuscar.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.campoBuscar.MaxLength = 60;
            this.campoBuscar.Name = "campoBuscar";
            this.campoBuscar.Placeholder = "Buscar habitación...";
            this.campoBuscar.Size = new System.Drawing.Size(200, 40);
            this.campoBuscar.TabIndex = 0;
            //
            // marcoFiltroEstado
            //
            this.marcoFiltroEstado.Name = "marcoFiltroEstado";
            this.marcoFiltroEstado.Size = new System.Drawing.Size(160, 40);
            this.marcoFiltroEstado.TabIndex = 1;
            this.marcoFiltroEstado.Dock = System.Windows.Forms.DockStyle.Fill;
            this.marcoFiltroEstado.Margin = new System.Windows.Forms.Padding(0);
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
            this.comboFiltroEstado.Size = new System.Drawing.Size(140, 27);
            this.comboFiltroEstado.TabIndex = 0;
            //
            // panelEdicion
            //
            this.panelEdicion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelEdicion.Margin = new System.Windows.Forms.Padding(0);
            this.panelEdicion.Name = "panelEdicion";
            this.panelEdicion.TabIndex = 1;
            this.panelEdicion.AutoScroll = true;
            this.panelEdicion.AutoScrollMinSize = new System.Drawing.Size(0, 548);
            this.panelEdicion.Controls.Add(this.lblNotaDuracion);
            this.panelEdicion.Controls.Add(this.botonEliminar);
            this.panelEdicion.Controls.Add(this.botonEstado);
            this.panelEdicion.Controls.Add(this.botonGuardar);
            this.panelEdicion.Controls.Add(this.chkActiva);
            this.panelEdicion.Controls.Add(this.marcoUnidad);
            this.panelEdicion.Controls.Add(this.marcoDuracion);
            this.panelEdicion.Controls.Add(this.lblDuracion);
            this.panelEdicion.Controls.Add(this.marcoPrecio);
            this.panelEdicion.Controls.Add(this.lblPrecio);
            this.panelEdicion.Controls.Add(this.marcoDescripcion);
            this.panelEdicion.Controls.Add(this.lblDescripcion);
            this.panelEdicion.Controls.Add(this.campoNombre);
            this.panelEdicion.Controls.Add(this.lblNombre);
            this.panelEdicion.Controls.Add(this.lblTituloEdicion);
            //
            // lblNotaDuracion
            //
            this.lblNotaDuracion.Font = ReservasHotel.UI.Controles.Tipografia.TextoPequeno;
            this.lblNotaDuracion.ForeColor = ReservasHotel.UI.Controles.Paleta.TextoSecundario;
            this.lblNotaDuracion.Location = new System.Drawing.Point(24, 456);
            this.lblNotaDuracion.Name = "lblNotaDuracion";
            this.lblNotaDuracion.Size = new System.Drawing.Size(312, 64);
            this.lblNotaDuracion.TabIndex = 14;
            this.lblNotaDuracion.Text = "Una noche equivale a 1440 minutos. La duración y el precio no se pueden alterar si la habitación ya tiene reservas; en ese caso, desactívela.";
            //
            // botonEliminar
            //
            this.botonEliminar.Estilo = ReservasHotel.UI.Controles.EstiloBoton.Peligro;
            this.botonEliminar.Name = "botonEliminar";
            this.botonEliminar.Location = new System.Drawing.Point(186, 404);
            this.botonEliminar.Size = new System.Drawing.Size(150, 40);
            this.botonEliminar.TabIndex = 13;
            this.botonEliminar.Text = "Eliminar";
            //
            // botonEstado
            //
            this.botonEstado.Estilo = ReservasHotel.UI.Controles.EstiloBoton.Secundario;
            this.botonEstado.Name = "botonEstado";
            this.botonEstado.Location = new System.Drawing.Point(24, 404);
            this.botonEstado.Size = new System.Drawing.Size(150, 40);
            this.botonEstado.TabIndex = 12;
            this.botonEstado.Text = "Desactivar";
            //
            // botonGuardar
            //
            this.botonGuardar.Name = "botonGuardar";
            this.botonGuardar.Location = new System.Drawing.Point(24, 348);
            this.botonGuardar.Size = new System.Drawing.Size(312, 44);
            this.botonGuardar.TabIndex = 11;
            this.botonGuardar.Text = "Guardar";
            //
            // chkActiva
            //
            this.chkActiva.Checked = true;
            this.chkActiva.Location = new System.Drawing.Point(24, 312);
            this.chkActiva.Name = "chkActiva";
            this.chkActiva.Size = new System.Drawing.Size(312, 24);
            this.chkActiva.TabIndex = 10;
            this.chkActiva.Text = "Activa (admite nuevas reservas)";
            //
            // marcoUnidad
            //
            this.marcoUnidad.Location = new System.Drawing.Point(238, 258);
            this.marcoUnidad.Name = "marcoUnidad";
            this.marcoUnidad.Size = new System.Drawing.Size(98, 40);
            this.marcoUnidad.TabIndex = 9;
            this.marcoUnidad.Controls.Add(this.comboUnidad);
            //
            // comboUnidad
            //
            this.comboUnidad.BackColor = ReservasHotel.UI.Controles.Paleta.SuperficieBaja;
            this.comboUnidad.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboUnidad.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.comboUnidad.Font = ReservasHotel.UI.Controles.Tipografia.Entrada;
            this.comboUnidad.ForeColor = ReservasHotel.UI.Controles.Paleta.Texto;
            this.comboUnidad.FormattingEnabled = true;
            this.comboUnidad.Location = new System.Drawing.Point(10, 6);
            this.comboUnidad.Name = "comboUnidad";
            this.comboUnidad.Size = new System.Drawing.Size(78, 27);
            this.comboUnidad.TabIndex = 0;
            //
            // marcoDuracion
            //
            this.marcoDuracion.Location = new System.Drawing.Point(156, 258);
            this.marcoDuracion.Name = "marcoDuracion";
            this.marcoDuracion.Size = new System.Drawing.Size(76, 40);
            this.marcoDuracion.TabIndex = 8;
            this.marcoDuracion.Controls.Add(this.numDuracion);
            //
            // numDuracion
            //
            this.numDuracion.BackColor = ReservasHotel.UI.Controles.Paleta.SuperficieBaja;
            this.numDuracion.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.numDuracion.Font = ReservasHotel.UI.Controles.Tipografia.Entrada;
            this.numDuracion.ForeColor = ReservasHotel.UI.Controles.Paleta.Texto;
            this.numDuracion.Location = new System.Drawing.Point(10, 8);
            this.numDuracion.Name = "numDuracion";
            this.numDuracion.Size = new System.Drawing.Size(56, 24);
            this.numDuracion.TabIndex = 0;
            this.numDuracion.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.numDuracion.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numDuracion.Value = new decimal(new int[] { 1, 0, 0, 0 });
            //
            // lblDuracion
            //
            this.lblDuracion.Location = new System.Drawing.Point(156, 236);
            this.lblDuracion.Name = "lblDuracion";
            this.lblDuracion.Obligatorio = true;
            this.lblDuracion.Size = new System.Drawing.Size(180, 20);
            this.lblDuracion.TabIndex = 7;
            this.lblDuracion.Text = "Duración";
            //
            // marcoPrecio
            //
            this.marcoPrecio.Location = new System.Drawing.Point(24, 258);
            this.marcoPrecio.Name = "marcoPrecio";
            this.marcoPrecio.Size = new System.Drawing.Size(120, 40);
            this.marcoPrecio.TabIndex = 6;
            this.marcoPrecio.Controls.Add(this.numPrecio);
            //
            // numPrecio
            //
            this.numPrecio.BackColor = ReservasHotel.UI.Controles.Paleta.SuperficieBaja;
            this.numPrecio.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.numPrecio.Font = ReservasHotel.UI.Controles.Tipografia.Entrada;
            this.numPrecio.ForeColor = ReservasHotel.UI.Controles.Paleta.Texto;
            this.numPrecio.Location = new System.Drawing.Point(10, 8);
            this.numPrecio.Name = "numPrecio";
            this.numPrecio.Size = new System.Drawing.Size(100, 24);
            this.numPrecio.TabIndex = 0;
            this.numPrecio.DecimalPlaces = 2;
            this.numPrecio.Maximum = new decimal(new int[] { 9999999, 0, 0, 0 });
            this.numPrecio.ThousandsSeparator = true;
            //
            // lblPrecio
            //
            this.lblPrecio.Location = new System.Drawing.Point(24, 236);
            this.lblPrecio.Name = "lblPrecio";
            this.lblPrecio.Obligatorio = true;
            this.lblPrecio.Size = new System.Drawing.Size(120, 20);
            this.lblPrecio.TabIndex = 5;
            this.lblPrecio.Text = "Precio";
            //
            // marcoDescripcion
            //
            this.marcoDescripcion.Location = new System.Drawing.Point(24, 152);
            this.marcoDescripcion.Name = "marcoDescripcion";
            this.marcoDescripcion.Size = new System.Drawing.Size(312, 72);
            this.marcoDescripcion.TabIndex = 4;
            this.marcoDescripcion.Controls.Add(this.txtDescripcion);
            //
            // txtDescripcion
            //
            this.txtDescripcion.BackColor = ReservasHotel.UI.Controles.Paleta.SuperficieBaja;
            this.txtDescripcion.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtDescripcion.Font = ReservasHotel.UI.Controles.Tipografia.Entrada;
            this.txtDescripcion.ForeColor = ReservasHotel.UI.Controles.Paleta.Texto;
            this.txtDescripcion.Location = new System.Drawing.Point(10, 8);
            this.txtDescripcion.MaxLength = 250;
            this.txtDescripcion.Multiline = true;
            this.txtDescripcion.Name = "txtDescripcion";
            this.txtDescripcion.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDescripcion.Size = new System.Drawing.Size(292, 56);
            this.txtDescripcion.TabIndex = 0;
            //
            // lblDescripcion
            //
            this.lblDescripcion.Location = new System.Drawing.Point(24, 130);
            this.lblDescripcion.Name = "lblDescripcion";
            this.lblDescripcion.Nota = "(opcional)";
            this.lblDescripcion.Size = new System.Drawing.Size(312, 20);
            this.lblDescripcion.TabIndex = 3;
            this.lblDescripcion.Text = "Descripción";
            //
            // campoNombre
            //
            this.campoNombre.Location = new System.Drawing.Point(24, 80);
            this.campoNombre.MaxLength = 100;
            this.campoNombre.Name = "campoNombre";
            this.campoNombre.Size = new System.Drawing.Size(312, 40);
            this.campoNombre.TabIndex = 2;
            //
            // lblNombre
            //
            this.lblNombre.Location = new System.Drawing.Point(24, 58);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Obligatorio = true;
            this.lblNombre.Size = new System.Drawing.Size(312, 20);
            this.lblNombre.TabIndex = 1;
            this.lblNombre.Text = "Nombre";
            //
            // lblTituloEdicion
            //
            this.lblTituloEdicion.Font = ReservasHotel.UI.Controles.Tipografia.Subtitulo;
            this.lblTituloEdicion.ForeColor = ReservasHotel.UI.Controles.Paleta.Texto;
            this.lblTituloEdicion.Location = new System.Drawing.Point(24, 18);
            this.lblTituloEdicion.Name = "lblTituloEdicion";
            this.lblTituloEdicion.Size = new System.Drawing.Size(312, 30);
            this.lblTituloEdicion.TabIndex = 0;
            this.lblTituloEdicion.Text = "Nueva habitación";
            this.lblTituloEdicion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // encabezado
            //
            this.encabezado.Name = "encabezado";
            this.encabezado.Subtitulo = "Catálogo de habitaciones y salones reservables";
            this.encabezado.TabIndex = 0;
            this.encabezado.Titulo = "Habitaciones";
            //
            // botonNuevo
            //
            this.botonNuevo.Icono = ReservasHotel.UI.Controles.Icono.Agregar;
            this.botonNuevo.Name = "botonNuevo";
            this.botonNuevo.Size = new System.Drawing.Size(188, 40);
            this.botonNuevo.TabIndex = 0;
            this.botonNuevo.Text = "Nueva habitación";
            //
            // errores
            //
            this.errores.ContainerControl = this;
            //
            // FrmServicios
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1047, 760);
            this.Name = "FrmServicios";
            this.Text = "Habitaciones";
            this.Controls.Add(this.panelCuerpo);
            this.Controls.Add(this.encabezado);
            this.panelCuerpo.ResumeLayout(false);
            this.tabla.ResumeLayout(false);
            this.panelGrid.ResumeLayout(false);
            this.marcoGrid.ResumeLayout(false);
            this.tablaFiltros.ResumeLayout(false);
            this.marcoFiltroEstado.ResumeLayout(false);
            this.panelEdicion.ResumeLayout(false);
            this.marcoUnidad.ResumeLayout(false);
            this.marcoDuracion.ResumeLayout(false);
            this.marcoPrecio.ResumeLayout(false);
            this.marcoDescripcion.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridServicios)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDuracion)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPrecio)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errores)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelCuerpo;
        private System.Windows.Forms.TableLayoutPanel tabla;
        private ReservasHotel.UI.Controles.PanelRedondeado panelGrid;
        private ReservasHotel.UI.Controles.PanelRedondeado marcoGrid;
        private System.Windows.Forms.DataGridView gridServicios;
        private System.Windows.Forms.Label lblContador;
        private System.Windows.Forms.TableLayoutPanel tablaFiltros;
        private ReservasHotel.UI.Controles.CampoTexto campoBuscar;
        private ReservasHotel.UI.Controles.MarcoEntrada marcoFiltroEstado;
        private System.Windows.Forms.ComboBox comboFiltroEstado;
        private ReservasHotel.UI.Controles.PanelRedondeado panelEdicion;
        private System.Windows.Forms.Label lblNotaDuracion;
        private ReservasHotel.UI.Controles.Boton botonEliminar;
        private ReservasHotel.UI.Controles.Boton botonEstado;
        private ReservasHotel.UI.Controles.Boton botonGuardar;
        private ReservasHotel.UI.Controles.CasillaVerificacion chkActiva;
        private ReservasHotel.UI.Controles.MarcoEntrada marcoUnidad;
        private System.Windows.Forms.ComboBox comboUnidad;
        private ReservasHotel.UI.Controles.MarcoEntrada marcoDuracion;
        private System.Windows.Forms.NumericUpDown numDuracion;
        private ReservasHotel.UI.Controles.EtiquetaCampo lblDuracion;
        private ReservasHotel.UI.Controles.MarcoEntrada marcoPrecio;
        private System.Windows.Forms.NumericUpDown numPrecio;
        private ReservasHotel.UI.Controles.EtiquetaCampo lblPrecio;
        private ReservasHotel.UI.Controles.MarcoEntrada marcoDescripcion;
        private System.Windows.Forms.TextBox txtDescripcion;
        private ReservasHotel.UI.Controles.EtiquetaCampo lblDescripcion;
        private ReservasHotel.UI.Controles.CampoTexto campoNombre;
        private ReservasHotel.UI.Controles.EtiquetaCampo lblNombre;
        private System.Windows.Forms.Label lblTituloEdicion;
        private ReservasHotel.UI.Controles.EncabezadoModulo encabezado;
        private ReservasHotel.UI.Controles.Boton botonNuevo;
        private System.Windows.Forms.ErrorProvider errores;
    }
}
