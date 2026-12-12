namespace ReservasHotel.UI
{
    partial class FrmUsuarios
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
            this.gridUsuarios = new System.Windows.Forms.DataGridView();
            this.lblContador = new System.Windows.Forms.Label();
            this.tablaFiltros = new System.Windows.Forms.TableLayoutPanel();
            this.campoBuscar = new ReservasHotel.UI.Controles.CampoTexto();
            this.marcoFiltroRol = new ReservasHotel.UI.Controles.MarcoEntrada();
            this.comboFiltroRol = new System.Windows.Forms.ComboBox();
            this.marcoFiltroEstado = new ReservasHotel.UI.Controles.MarcoEntrada();
            this.comboFiltroEstado = new System.Windows.Forms.ComboBox();
            this.panelEdicion = new ReservasHotel.UI.Controles.PanelRedondeado();
            this.lblNota = new System.Windows.Forms.Label();
            this.botonClave = new ReservasHotel.UI.Controles.Boton();
            this.botonEstado = new ReservasHotel.UI.Controles.Boton();
            this.botonGuardar = new ReservasHotel.UI.Controles.Boton();
            this.campoClave = new ReservasHotel.UI.Controles.CampoContrasena();
            this.lblClave = new ReservasHotel.UI.Controles.EtiquetaCampo();
            this.chkActivo = new ReservasHotel.UI.Controles.CasillaVerificacion();
            this.marcoRol = new ReservasHotel.UI.Controles.MarcoEntrada();
            this.comboRol = new System.Windows.Forms.ComboBox();
            this.lblRol = new ReservasHotel.UI.Controles.EtiquetaCampo();
            this.campoCorreo = new ReservasHotel.UI.Controles.CampoTexto();
            this.lblCorreo = new ReservasHotel.UI.Controles.EtiquetaCampo();
            this.campoNombre = new ReservasHotel.UI.Controles.CampoTexto();
            this.lblNombre = new ReservasHotel.UI.Controles.EtiquetaCampo();
            this.lblTituloEdicion = new System.Windows.Forms.Label();
            this.encabezado = new ReservasHotel.UI.Controles.EncabezadoModulo();
            this.botonNuevo = new ReservasHotel.UI.Controles.Boton();
            this.errores = new System.Windows.Forms.ErrorProvider(this.components);
            this.temporizadorBusqueda = new System.Windows.Forms.Timer(this.components);
            this.panelCuerpo.SuspendLayout();
            this.tabla.SuspendLayout();
            this.panelGrid.SuspendLayout();
            this.marcoGrid.SuspendLayout();
            this.tablaFiltros.SuspendLayout();
            this.marcoFiltroRol.SuspendLayout();
            this.marcoFiltroEstado.SuspendLayout();
            this.panelEdicion.SuspendLayout();
            this.marcoRol.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridUsuarios)).BeginInit();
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
            this.marcoGrid.Controls.Add(this.gridUsuarios);
            //
            // gridUsuarios
            //
            this.gridUsuarios.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridUsuarios.Name = "gridUsuarios";
            this.gridUsuarios.TabIndex = 0;
            //
            // lblContador
            //
            this.lblContador.Font = ReservasHotel.UI.Controles.Tipografia.TextoPequeno;
            this.lblContador.ForeColor = ReservasHotel.UI.Controles.Paleta.TextoSecundario;
            this.lblContador.Name = "lblContador";
            this.lblContador.TabIndex = 1;
            this.lblContador.Text = "0 usuarios";
            this.lblContador.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.lblContador.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblContador.Size = new System.Drawing.Size(100, 28);
            //
            // tablaFiltros
            //
            this.tablaFiltros.ColumnCount = 3;
            this.tablaFiltros.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tablaFiltros.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 156F));
            this.tablaFiltros.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 136F));
            this.tablaFiltros.Dock = System.Windows.Forms.DockStyle.Top;
            this.tablaFiltros.Name = "tablaFiltros";
            this.tablaFiltros.RowCount = 1;
            this.tablaFiltros.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tablaFiltros.Size = new System.Drawing.Size(560, 56);
            this.tablaFiltros.TabIndex = 0;
            this.tablaFiltros.Controls.Add(this.campoBuscar, 0, 0);
            this.tablaFiltros.Controls.Add(this.marcoFiltroRol, 1, 0);
            this.tablaFiltros.Controls.Add(this.marcoFiltroEstado, 2, 0);
            //
            // campoBuscar
            //
            this.campoBuscar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.campoBuscar.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.campoBuscar.MaxLength = 60;
            this.campoBuscar.Name = "campoBuscar";
            this.campoBuscar.Placeholder = "Buscar usuario...";
            this.campoBuscar.Size = new System.Drawing.Size(200, 40);
            this.campoBuscar.TabIndex = 0;
            //
            // marcoFiltroRol
            //
            this.marcoFiltroRol.Name = "marcoFiltroRol";
            this.marcoFiltroRol.Size = new System.Drawing.Size(156, 40);
            this.marcoFiltroRol.TabIndex = 1;
            this.marcoFiltroRol.Dock = System.Windows.Forms.DockStyle.Fill;
            this.marcoFiltroRol.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.marcoFiltroRol.Controls.Add(this.comboFiltroRol);
            //
            // comboFiltroRol
            //
            this.comboFiltroRol.BackColor = ReservasHotel.UI.Controles.Paleta.SuperficieBaja;
            this.comboFiltroRol.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboFiltroRol.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.comboFiltroRol.Font = ReservasHotel.UI.Controles.Tipografia.Entrada;
            this.comboFiltroRol.ForeColor = ReservasHotel.UI.Controles.Paleta.Texto;
            this.comboFiltroRol.FormattingEnabled = true;
            this.comboFiltroRol.Location = new System.Drawing.Point(10, 6);
            this.comboFiltroRol.Name = "comboFiltroRol";
            this.comboFiltroRol.Size = new System.Drawing.Size(136, 27);
            this.comboFiltroRol.TabIndex = 0;
            //
            // marcoFiltroEstado
            //
            this.marcoFiltroEstado.Name = "marcoFiltroEstado";
            this.marcoFiltroEstado.Size = new System.Drawing.Size(136, 40);
            this.marcoFiltroEstado.TabIndex = 2;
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
            this.comboFiltroEstado.Size = new System.Drawing.Size(116, 27);
            this.comboFiltroEstado.TabIndex = 0;
            //
            // panelEdicion
            //
            this.panelEdicion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelEdicion.Margin = new System.Windows.Forms.Padding(0);
            this.panelEdicion.Name = "panelEdicion";
            this.panelEdicion.TabIndex = 1;
            this.panelEdicion.AutoScroll = true;
            this.panelEdicion.AutoScrollMinSize = new System.Drawing.Size(0, 540);
            this.panelEdicion.Controls.Add(this.lblNota);
            this.panelEdicion.Controls.Add(this.botonClave);
            this.panelEdicion.Controls.Add(this.botonEstado);
            this.panelEdicion.Controls.Add(this.botonGuardar);
            this.panelEdicion.Controls.Add(this.campoClave);
            this.panelEdicion.Controls.Add(this.lblClave);
            this.panelEdicion.Controls.Add(this.chkActivo);
            this.panelEdicion.Controls.Add(this.marcoRol);
            this.panelEdicion.Controls.Add(this.lblRol);
            this.panelEdicion.Controls.Add(this.campoCorreo);
            this.panelEdicion.Controls.Add(this.lblCorreo);
            this.panelEdicion.Controls.Add(this.campoNombre);
            this.panelEdicion.Controls.Add(this.lblNombre);
            this.panelEdicion.Controls.Add(this.lblTituloEdicion);
            //
            // lblNota
            //
            this.lblNota.Font = ReservasHotel.UI.Controles.Tipografia.TextoPequeno;
            this.lblNota.ForeColor = ReservasHotel.UI.Controles.Paleta.TextoSecundario;
            this.lblNota.Location = new System.Drawing.Point(24, 462);
            this.lblNota.Name = "lblNota";
            this.lblNota.Size = new System.Drawing.Size(312, 48);
            this.lblNota.TabIndex = 13;
            this.lblNota.Text = "La contraseña se guarda cifrada (SHA-256). Un usuario desactivado no puede iniciar sesión.";
            //
            // botonClave
            //
            this.botonClave.Estilo = ReservasHotel.UI.Controles.EstiloBoton.Secundario;
            this.botonClave.Name = "botonClave";
            this.botonClave.Location = new System.Drawing.Point(186, 410);
            this.botonClave.Size = new System.Drawing.Size(150, 40);
            this.botonClave.TabIndex = 12;
            this.botonClave.Text = "Restablecer clave";
            //
            // botonEstado
            //
            this.botonEstado.Estilo = ReservasHotel.UI.Controles.EstiloBoton.Secundario;
            this.botonEstado.Name = "botonEstado";
            this.botonEstado.Location = new System.Drawing.Point(24, 410);
            this.botonEstado.Size = new System.Drawing.Size(150, 40);
            this.botonEstado.TabIndex = 11;
            this.botonEstado.Text = "Desactivar";
            //
            // botonGuardar
            //
            this.botonGuardar.Name = "botonGuardar";
            this.botonGuardar.Location = new System.Drawing.Point(24, 354);
            this.botonGuardar.Size = new System.Drawing.Size(312, 44);
            this.botonGuardar.TabIndex = 10;
            this.botonGuardar.Text = "Guardar";
            //
            // campoClave
            //
            this.campoClave.Location = new System.Drawing.Point(24, 298);
            this.campoClave.MaxLength = 128;
            this.campoClave.Name = "campoClave";
            this.campoClave.Size = new System.Drawing.Size(312, 40);
            this.campoClave.TabIndex = 9;
            //
            // lblClave
            //
            this.lblClave.Location = new System.Drawing.Point(24, 276);
            this.lblClave.Name = "lblClave";
            this.lblClave.Nota = "(mínimo 6 caracteres)";
            this.lblClave.Obligatorio = true;
            this.lblClave.Size = new System.Drawing.Size(312, 20);
            this.lblClave.TabIndex = 8;
            this.lblClave.Text = "Contraseña inicial";
            //
            // chkActivo
            //
            this.chkActivo.Checked = true;
            this.chkActivo.Location = new System.Drawing.Point(188, 232);
            this.chkActivo.Name = "chkActivo";
            this.chkActivo.Size = new System.Drawing.Size(148, 24);
            this.chkActivo.TabIndex = 7;
            this.chkActivo.Text = "Usuario activo";
            //
            // marcoRol
            //
            this.marcoRol.Location = new System.Drawing.Point(24, 224);
            this.marcoRol.Name = "marcoRol";
            this.marcoRol.Size = new System.Drawing.Size(148, 40);
            this.marcoRol.TabIndex = 6;
            this.marcoRol.Controls.Add(this.comboRol);
            //
            // comboRol
            //
            this.comboRol.BackColor = ReservasHotel.UI.Controles.Paleta.SuperficieBaja;
            this.comboRol.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboRol.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.comboRol.Font = ReservasHotel.UI.Controles.Tipografia.Entrada;
            this.comboRol.ForeColor = ReservasHotel.UI.Controles.Paleta.Texto;
            this.comboRol.FormattingEnabled = true;
            this.comboRol.Location = new System.Drawing.Point(10, 6);
            this.comboRol.Name = "comboRol";
            this.comboRol.Size = new System.Drawing.Size(128, 27);
            this.comboRol.TabIndex = 0;
            //
            // lblRol
            //
            this.lblRol.Location = new System.Drawing.Point(24, 202);
            this.lblRol.Name = "lblRol";
            this.lblRol.Obligatorio = true;
            this.lblRol.Size = new System.Drawing.Size(148, 20);
            this.lblRol.TabIndex = 5;
            this.lblRol.Text = "Rol";
            //
            // campoCorreo
            //
            this.campoCorreo.Location = new System.Drawing.Point(24, 152);
            this.campoCorreo.MaxLength = 120;
            this.campoCorreo.Name = "campoCorreo";
            this.campoCorreo.Size = new System.Drawing.Size(312, 40);
            this.campoCorreo.TabIndex = 4;
            //
            // lblCorreo
            //
            this.lblCorreo.Location = new System.Drawing.Point(24, 130);
            this.lblCorreo.Name = "lblCorreo";
            this.lblCorreo.Obligatorio = true;
            this.lblCorreo.Size = new System.Drawing.Size(312, 20);
            this.lblCorreo.TabIndex = 3;
            this.lblCorreo.Text = "Correo electrónico";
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
            this.lblNombre.Text = "Nombre completo";
            //
            // lblTituloEdicion
            //
            this.lblTituloEdicion.Font = ReservasHotel.UI.Controles.Tipografia.Subtitulo;
            this.lblTituloEdicion.ForeColor = ReservasHotel.UI.Controles.Paleta.Texto;
            this.lblTituloEdicion.Location = new System.Drawing.Point(24, 18);
            this.lblTituloEdicion.Name = "lblTituloEdicion";
            this.lblTituloEdicion.Size = new System.Drawing.Size(312, 30);
            this.lblTituloEdicion.TabIndex = 0;
            this.lblTituloEdicion.Text = "Nuevo usuario";
            this.lblTituloEdicion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // encabezado
            //
            this.encabezado.Name = "encabezado";
            this.encabezado.Subtitulo = "Cuentas, roles y estado de acceso";
            this.encabezado.TabIndex = 0;
            this.encabezado.Titulo = "Usuarios";
            //
            // botonNuevo
            //
            this.botonNuevo.Icono = ReservasHotel.UI.Controles.Icono.AgregarPersona;
            this.botonNuevo.Name = "botonNuevo";
            this.botonNuevo.Size = new System.Drawing.Size(172, 40);
            this.botonNuevo.TabIndex = 0;
            this.botonNuevo.Text = "Nuevo usuario";
            //
            // errores
            //
            this.errores.ContainerControl = this;
            //
            // temporizadorBusqueda
            //
            this.temporizadorBusqueda.Interval = 300;
            //
            // FrmUsuarios
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1047, 760);
            this.Name = "FrmUsuarios";
            this.Text = "Usuarios";
            this.Controls.Add(this.panelCuerpo);
            this.Controls.Add(this.encabezado);
            this.panelCuerpo.ResumeLayout(false);
            this.tabla.ResumeLayout(false);
            this.panelGrid.ResumeLayout(false);
            this.marcoGrid.ResumeLayout(false);
            this.tablaFiltros.ResumeLayout(false);
            this.marcoFiltroRol.ResumeLayout(false);
            this.marcoFiltroEstado.ResumeLayout(false);
            this.panelEdicion.ResumeLayout(false);
            this.marcoRol.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridUsuarios)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errores)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelCuerpo;
        private System.Windows.Forms.TableLayoutPanel tabla;
        private ReservasHotel.UI.Controles.PanelRedondeado panelGrid;
        private ReservasHotel.UI.Controles.PanelRedondeado marcoGrid;
        private System.Windows.Forms.DataGridView gridUsuarios;
        private System.Windows.Forms.Label lblContador;
        private System.Windows.Forms.TableLayoutPanel tablaFiltros;
        private ReservasHotel.UI.Controles.CampoTexto campoBuscar;
        private ReservasHotel.UI.Controles.MarcoEntrada marcoFiltroRol;
        private System.Windows.Forms.ComboBox comboFiltroRol;
        private ReservasHotel.UI.Controles.MarcoEntrada marcoFiltroEstado;
        private System.Windows.Forms.ComboBox comboFiltroEstado;
        private ReservasHotel.UI.Controles.PanelRedondeado panelEdicion;
        private System.Windows.Forms.Label lblNota;
        private ReservasHotel.UI.Controles.Boton botonClave;
        private ReservasHotel.UI.Controles.Boton botonEstado;
        private ReservasHotel.UI.Controles.Boton botonGuardar;
        private ReservasHotel.UI.Controles.CampoContrasena campoClave;
        private ReservasHotel.UI.Controles.EtiquetaCampo lblClave;
        private ReservasHotel.UI.Controles.CasillaVerificacion chkActivo;
        private ReservasHotel.UI.Controles.MarcoEntrada marcoRol;
        private System.Windows.Forms.ComboBox comboRol;
        private ReservasHotel.UI.Controles.EtiquetaCampo lblRol;
        private ReservasHotel.UI.Controles.CampoTexto campoCorreo;
        private ReservasHotel.UI.Controles.EtiquetaCampo lblCorreo;
        private ReservasHotel.UI.Controles.CampoTexto campoNombre;
        private ReservasHotel.UI.Controles.EtiquetaCampo lblNombre;
        private System.Windows.Forms.Label lblTituloEdicion;
        private ReservasHotel.UI.Controles.EncabezadoModulo encabezado;
        private ReservasHotel.UI.Controles.Boton botonNuevo;
        private System.Windows.Forms.ErrorProvider errores;
        private System.Windows.Forms.Timer temporizadorBusqueda;
    }
}
