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
            this.encabezado = new ReservasHotel.UI.Controles.EncabezadoModulo();
            this.botonNuevo = new ReservasHotel.UI.Controles.Boton();
            this.panelCuerpo = new System.Windows.Forms.Panel();
            this.tabla = new System.Windows.Forms.TableLayoutPanel();
            this.panelGrid = new ReservasHotel.UI.Controles.PanelRedondeado();
            this.gridServicios = new System.Windows.Forms.DataGridView();
            this.lblContador = new System.Windows.Forms.Label();
            this.flujoFiltros = new System.Windows.Forms.FlowLayoutPanel();
            this.campoBuscar = new ReservasHotel.UI.Controles.CampoTexto();
            this.comboFiltroEstado = new System.Windows.Forms.ComboBox();
            this.panelEdicion = new ReservasHotel.UI.Controles.PanelRedondeado();
            this.lblNotaDuracion = new System.Windows.Forms.Label();
            this.botonEliminar = new ReservasHotel.UI.Controles.Boton();
            this.botonEstado = new ReservasHotel.UI.Controles.Boton();
            this.botonGuardar = new ReservasHotel.UI.Controles.Boton();
            this.chkActiva = new ReservasHotel.UI.Controles.CasillaVerificacion();
            this.comboUnidad = new System.Windows.Forms.ComboBox();
            this.numDuracion = new System.Windows.Forms.NumericUpDown();
            this.lblDuracion = new ReservasHotel.UI.Controles.EtiquetaCampo();
            this.numPrecio = new System.Windows.Forms.NumericUpDown();
            this.lblPrecio = new ReservasHotel.UI.Controles.EtiquetaCampo();
            this.txtDescripcion = new System.Windows.Forms.TextBox();
            this.lblDescripcion = new ReservasHotel.UI.Controles.EtiquetaCampo();
            this.campoNombre = new ReservasHotel.UI.Controles.CampoTexto();
            this.lblNombre = new ReservasHotel.UI.Controles.EtiquetaCampo();
            this.lblTituloEdicion = new System.Windows.Forms.Label();
            this.errores = new System.Windows.Forms.ErrorProvider(this.components);
            this.panelCuerpo.SuspendLayout();
            this.tabla.SuspendLayout();
            this.panelGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridServicios)).BeginInit();
            this.flujoFiltros.SuspendLayout();
            this.panelEdicion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDuracion)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPrecio)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errores)).BeginInit();
            this.SuspendLayout();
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
            this.botonNuevo.BackColor = ReservasHotel.UI.Controles.Paleta.FondoContenido;
            this.botonNuevo.Font = ReservasHotel.UI.Controles.Tipografia.BotonMediano;
            this.botonNuevo.Name = "botonNuevo";
            this.botonNuevo.Size = new System.Drawing.Size(180, 38);
            this.botonNuevo.TabIndex = 0;
            this.botonNuevo.Text = "Nueva habitación";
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
            this.tabla.Controls.Add(this.panelEdicion, 1, 0);
            this.tabla.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabla.Name = "tabla";
            this.tabla.RowCount = 1;
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tabla.TabIndex = 0;
            //
            // panelGrid
            //
            this.panelGrid.ColorBorde = ReservasHotel.UI.Controles.Paleta.BordeSuave;
            this.panelGrid.Controls.Add(this.gridServicios);
            this.panelGrid.Controls.Add(this.lblContador);
            this.panelGrid.Controls.Add(this.flujoFiltros);
            this.panelGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelGrid.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.panelGrid.Name = "panelGrid";
            this.panelGrid.Padding = new System.Windows.Forms.Padding(14, 12, 14, 12);
            this.panelGrid.Radio = 10;
            this.panelGrid.TabIndex = 0;
            //
            // gridServicios
            //
            this.gridServicios.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridServicios.Name = "gridServicios";
            this.gridServicios.TabIndex = 2;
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
            this.lblContador.Text = "0 habitaciones";
            this.lblContador.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            //
            // flujoFiltros
            //
            this.flujoFiltros.BackColor = System.Drawing.Color.White;
            this.flujoFiltros.Controls.Add(this.campoBuscar);
            this.flujoFiltros.Controls.Add(this.comboFiltroEstado);
            this.flujoFiltros.Dock = System.Windows.Forms.DockStyle.Top;
            this.flujoFiltros.Height = 52;
            this.flujoFiltros.Name = "flujoFiltros";
            this.flujoFiltros.TabIndex = 0;
            //
            // campoBuscar
            //
            this.campoBuscar.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.campoBuscar.MaxLength = 60;
            this.campoBuscar.Name = "campoBuscar";
            this.campoBuscar.Size = new System.Drawing.Size(260, 38);
            this.campoBuscar.TabIndex = 0;
            //
            // comboFiltroEstado
            //
            this.comboFiltroEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboFiltroEstado.Font = ReservasHotel.UI.Controles.Tipografia.Texto;
            this.comboFiltroEstado.Margin = new System.Windows.Forms.Padding(0, 7, 0, 0);
            this.comboFiltroEstado.Name = "comboFiltroEstado";
            this.comboFiltroEstado.Size = new System.Drawing.Size(140, 25);
            this.comboFiltroEstado.TabIndex = 1;
            //
            // panelEdicion
            //
            this.panelEdicion.ColorBorde = ReservasHotel.UI.Controles.Paleta.BordeSuave;
            this.panelEdicion.Controls.Add(this.lblNotaDuracion);
            this.panelEdicion.Controls.Add(this.botonEliminar);
            this.panelEdicion.Controls.Add(this.botonEstado);
            this.panelEdicion.Controls.Add(this.botonGuardar);
            this.panelEdicion.Controls.Add(this.chkActiva);
            this.panelEdicion.Controls.Add(this.comboUnidad);
            this.panelEdicion.Controls.Add(this.numDuracion);
            this.panelEdicion.Controls.Add(this.lblDuracion);
            this.panelEdicion.Controls.Add(this.numPrecio);
            this.panelEdicion.Controls.Add(this.lblPrecio);
            this.panelEdicion.Controls.Add(this.txtDescripcion);
            this.panelEdicion.Controls.Add(this.lblDescripcion);
            this.panelEdicion.Controls.Add(this.campoNombre);
            this.panelEdicion.Controls.Add(this.lblNombre);
            this.panelEdicion.Controls.Add(this.lblTituloEdicion);
            this.panelEdicion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelEdicion.Margin = new System.Windows.Forms.Padding(0);
            this.panelEdicion.Name = "panelEdicion";
            this.panelEdicion.Radio = 10;
            this.panelEdicion.TabIndex = 1;
            //
            // lblNotaDuracion
            //
            this.lblNotaDuracion.Font = ReservasHotel.UI.Controles.Tipografia.TextoPequeno;
            this.lblNotaDuracion.ForeColor = ReservasHotel.UI.Controles.Paleta.TextoSecundario;
            this.lblNotaDuracion.Location = new System.Drawing.Point(16, 424);
            this.lblNotaDuracion.Name = "lblNotaDuracion";
            this.lblNotaDuracion.Size = new System.Drawing.Size(344, 60);
            this.lblNotaDuracion.TabIndex = 14;
            this.lblNotaDuracion.Text = "Una noche equivale a 1440 minutos. La duración y el precio no se pueden alterar si la habitación ya tiene reservas; en ese caso, desactívela.";
            //
            // botonEliminar
            //
            this.botonEliminar.BackColor = System.Drawing.Color.White;
            this.botonEliminar.Font = ReservasHotel.UI.Controles.Tipografia.BotonMediano;
            this.botonEliminar.Location = new System.Drawing.Point(194, 370);
            this.botonEliminar.Name = "botonEliminar";
            this.botonEliminar.Primario = false;
            this.botonEliminar.Size = new System.Drawing.Size(166, 40);
            this.botonEliminar.TabIndex = 13;
            this.botonEliminar.Text = "Eliminar";
            //
            // botonEstado
            //
            this.botonEstado.BackColor = System.Drawing.Color.White;
            this.botonEstado.Font = ReservasHotel.UI.Controles.Tipografia.BotonMediano;
            this.botonEstado.Location = new System.Drawing.Point(16, 370);
            this.botonEstado.Name = "botonEstado";
            this.botonEstado.Primario = false;
            this.botonEstado.Size = new System.Drawing.Size(166, 40);
            this.botonEstado.TabIndex = 12;
            this.botonEstado.Text = "Desactivar";
            //
            // botonGuardar
            //
            this.botonGuardar.BackColor = System.Drawing.Color.White;
            this.botonGuardar.Font = ReservasHotel.UI.Controles.Tipografia.BotonMediano;
            this.botonGuardar.Location = new System.Drawing.Point(16, 316);
            this.botonGuardar.Name = "botonGuardar";
            this.botonGuardar.Size = new System.Drawing.Size(344, 44);
            this.botonGuardar.TabIndex = 11;
            this.botonGuardar.Text = "Guardar";
            //
            // chkActiva
            //
            this.chkActiva.BackColor = System.Drawing.Color.White;
            this.chkActiva.Checked = true;
            this.chkActiva.Location = new System.Drawing.Point(16, 280);
            this.chkActiva.Name = "chkActiva";
            this.chkActiva.Size = new System.Drawing.Size(344, 22);
            this.chkActiva.TabIndex = 10;
            this.chkActiva.Text = "Activa (admite nuevas reservas)";
            //
            // comboUnidad
            //
            this.comboUnidad.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboUnidad.Font = ReservasHotel.UI.Controles.Tipografia.Texto;
            this.comboUnidad.Location = new System.Drawing.Point(272, 240);
            this.comboUnidad.Name = "comboUnidad";
            this.comboUnidad.Size = new System.Drawing.Size(88, 25);
            this.comboUnidad.TabIndex = 9;
            //
            // numDuracion
            //
            this.numDuracion.Font = ReservasHotel.UI.Controles.Tipografia.Texto;
            this.numDuracion.Location = new System.Drawing.Point(196, 240);
            this.numDuracion.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.numDuracion.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numDuracion.Name = "numDuracion";
            this.numDuracion.Size = new System.Drawing.Size(66, 25);
            this.numDuracion.TabIndex = 8;
            this.numDuracion.Value = new decimal(new int[] { 1, 0, 0, 0 });
            //
            // lblDuracion
            //
            this.lblDuracion.BackColor = System.Drawing.Color.White;
            this.lblDuracion.Location = new System.Drawing.Point(196, 218);
            this.lblDuracion.Name = "lblDuracion";
            this.lblDuracion.Obligatorio = true;
            this.lblDuracion.Size = new System.Drawing.Size(164, 18);
            this.lblDuracion.TabIndex = 7;
            this.lblDuracion.Text = "Duración";
            //
            // numPrecio
            //
            this.numPrecio.DecimalPlaces = 2;
            this.numPrecio.Font = ReservasHotel.UI.Controles.Tipografia.Texto;
            this.numPrecio.Location = new System.Drawing.Point(16, 240);
            this.numPrecio.Maximum = new decimal(new int[] { 9999999, 0, 0, 0 });
            this.numPrecio.Name = "numPrecio";
            this.numPrecio.Size = new System.Drawing.Size(164, 25);
            this.numPrecio.TabIndex = 6;
            this.numPrecio.ThousandsSeparator = true;
            //
            // lblPrecio
            //
            this.lblPrecio.BackColor = System.Drawing.Color.White;
            this.lblPrecio.Location = new System.Drawing.Point(16, 218);
            this.lblPrecio.Name = "lblPrecio";
            this.lblPrecio.Obligatorio = true;
            this.lblPrecio.Size = new System.Drawing.Size(164, 18);
            this.lblPrecio.TabIndex = 5;
            this.lblPrecio.Text = "Precio";
            //
            // txtDescripcion
            //
            this.txtDescripcion.Font = ReservasHotel.UI.Controles.Tipografia.Texto;
            this.txtDescripcion.Location = new System.Drawing.Point(16, 142);
            this.txtDescripcion.MaxLength = 250;
            this.txtDescripcion.Multiline = true;
            this.txtDescripcion.Name = "txtDescripcion";
            this.txtDescripcion.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDescripcion.Size = new System.Drawing.Size(344, 62);
            this.txtDescripcion.TabIndex = 4;
            //
            // lblDescripcion
            //
            this.lblDescripcion.BackColor = System.Drawing.Color.White;
            this.lblDescripcion.Location = new System.Drawing.Point(16, 120);
            this.lblDescripcion.Name = "lblDescripcion";
            this.lblDescripcion.Nota = "(opcional)";
            this.lblDescripcion.Size = new System.Drawing.Size(344, 18);
            this.lblDescripcion.TabIndex = 3;
            this.lblDescripcion.Text = "Descripción";
            //
            // campoNombre
            //
            this.campoNombre.Location = new System.Drawing.Point(16, 72);
            this.campoNombre.MaxLength = 100;
            this.campoNombre.Name = "campoNombre";
            this.campoNombre.Size = new System.Drawing.Size(344, 38);
            this.campoNombre.TabIndex = 2;
            //
            // lblNombre
            //
            this.lblNombre.BackColor = System.Drawing.Color.White;
            this.lblNombre.Location = new System.Drawing.Point(16, 50);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Obligatorio = true;
            this.lblNombre.Size = new System.Drawing.Size(344, 18);
            this.lblNombre.TabIndex = 1;
            this.lblNombre.Text = "Nombre";
            //
            // lblTituloEdicion
            //
            this.lblTituloEdicion.BackColor = System.Drawing.Color.White;
            this.lblTituloEdicion.Font = ReservasHotel.UI.Controles.Tipografia.BotonMediano;
            this.lblTituloEdicion.ForeColor = ReservasHotel.UI.Controles.Paleta.TextoTitulo;
            this.lblTituloEdicion.Location = new System.Drawing.Point(16, 14);
            this.lblTituloEdicion.Name = "lblTituloEdicion";
            this.lblTituloEdicion.Size = new System.Drawing.Size(344, 26);
            this.lblTituloEdicion.TabIndex = 0;
            this.lblTituloEdicion.Text = "Nueva habitación";
            //
            // errores
            //
            this.errores.ContainerControl = this;
            //
            // FrmServicios
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1040, 760);
            this.Controls.Add(this.panelCuerpo);
            this.Controls.Add(this.encabezado);
            this.Name = "FrmServicios";
            this.Text = "Habitaciones";
            this.panelCuerpo.ResumeLayout(false);
            this.tabla.ResumeLayout(false);
            this.panelGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridServicios)).EndInit();
            this.flujoFiltros.ResumeLayout(false);
            this.panelEdicion.ResumeLayout(false);
            this.panelEdicion.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDuracion)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPrecio)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errores)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private ReservasHotel.UI.Controles.EncabezadoModulo encabezado;
        private ReservasHotel.UI.Controles.Boton botonNuevo;
        private System.Windows.Forms.Panel panelCuerpo;
        private System.Windows.Forms.TableLayoutPanel tabla;
        private ReservasHotel.UI.Controles.PanelRedondeado panelGrid;
        private System.Windows.Forms.DataGridView gridServicios;
        private System.Windows.Forms.Label lblContador;
        private System.Windows.Forms.FlowLayoutPanel flujoFiltros;
        private ReservasHotel.UI.Controles.CampoTexto campoBuscar;
        private System.Windows.Forms.ComboBox comboFiltroEstado;
        private ReservasHotel.UI.Controles.PanelRedondeado panelEdicion;
        private System.Windows.Forms.Label lblNotaDuracion;
        private ReservasHotel.UI.Controles.Boton botonEliminar;
        private ReservasHotel.UI.Controles.Boton botonEstado;
        private ReservasHotel.UI.Controles.Boton botonGuardar;
        private ReservasHotel.UI.Controles.CasillaVerificacion chkActiva;
        private System.Windows.Forms.ComboBox comboUnidad;
        private System.Windows.Forms.NumericUpDown numDuracion;
        private ReservasHotel.UI.Controles.EtiquetaCampo lblDuracion;
        private System.Windows.Forms.NumericUpDown numPrecio;
        private ReservasHotel.UI.Controles.EtiquetaCampo lblPrecio;
        private System.Windows.Forms.TextBox txtDescripcion;
        private ReservasHotel.UI.Controles.EtiquetaCampo lblDescripcion;
        private ReservasHotel.UI.Controles.CampoTexto campoNombre;
        private ReservasHotel.UI.Controles.EtiquetaCampo lblNombre;
        private System.Windows.Forms.Label lblTituloEdicion;
        private System.Windows.Forms.ErrorProvider errores;
    }
}
