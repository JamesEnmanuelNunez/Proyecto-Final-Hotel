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
            this.encabezado = new ReservasHotel.UI.Controles.EncabezadoModulo();
            this.botonNuevo = new ReservasHotel.UI.Controles.Boton();
            this.panelCuerpo = new System.Windows.Forms.Panel();
            this.tabla = new System.Windows.Forms.TableLayoutPanel();
            this.panelGrid = new ReservasHotel.UI.Controles.PanelRedondeado();
            this.gridUsuarios = new System.Windows.Forms.DataGridView();
            this.lblContador = new System.Windows.Forms.Label();
            this.flujoFiltros = new System.Windows.Forms.FlowLayoutPanel();
            this.campoBuscar = new ReservasHotel.UI.Controles.CampoTexto();
            this.comboFiltroRol = new System.Windows.Forms.ComboBox();
            this.comboFiltroEstado = new System.Windows.Forms.ComboBox();
            this.panelEdicion = new ReservasHotel.UI.Controles.PanelRedondeado();
            this.lblNota = new System.Windows.Forms.Label();
            this.botonClave = new ReservasHotel.UI.Controles.Boton();
            this.botonEstado = new ReservasHotel.UI.Controles.Boton();
            this.botonGuardar = new ReservasHotel.UI.Controles.Boton();
            this.campoClave = new ReservasHotel.UI.Controles.CampoContrasena();
            this.lblClave = new ReservasHotel.UI.Controles.EtiquetaCampo();
            this.chkActivo = new ReservasHotel.UI.Controles.CasillaVerificacion();
            this.comboRol = new System.Windows.Forms.ComboBox();
            this.lblRol = new ReservasHotel.UI.Controles.EtiquetaCampo();
            this.campoCorreo = new ReservasHotel.UI.Controles.CampoTexto();
            this.lblCorreo = new ReservasHotel.UI.Controles.EtiquetaCampo();
            this.campoNombre = new ReservasHotel.UI.Controles.CampoTexto();
            this.lblNombre = new ReservasHotel.UI.Controles.EtiquetaCampo();
            this.lblTituloEdicion = new System.Windows.Forms.Label();
            this.errores = new System.Windows.Forms.ErrorProvider(this.components);
            this.temporizadorBusqueda = new System.Windows.Forms.Timer(this.components);
            this.panelCuerpo.SuspendLayout();
            this.tabla.SuspendLayout();
            this.panelGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridUsuarios)).BeginInit();
            this.flujoFiltros.SuspendLayout();
            this.panelEdicion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errores)).BeginInit();
            this.SuspendLayout();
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
            this.botonNuevo.BackColor = ReservasHotel.UI.Controles.Paleta.FondoContenido;
            this.botonNuevo.Font = ReservasHotel.UI.Controles.Tipografia.BotonMediano;
            this.botonNuevo.Name = "botonNuevo";
            this.botonNuevo.Size = new System.Drawing.Size(160, 38);
            this.botonNuevo.TabIndex = 0;
            this.botonNuevo.Text = "Nuevo usuario";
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
            this.panelGrid.Controls.Add(this.gridUsuarios);
            this.panelGrid.Controls.Add(this.lblContador);
            this.panelGrid.Controls.Add(this.flujoFiltros);
            this.panelGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelGrid.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.panelGrid.Name = "panelGrid";
            this.panelGrid.Padding = new System.Windows.Forms.Padding(14, 12, 14, 12);
            this.panelGrid.Radio = 10;
            this.panelGrid.TabIndex = 0;
            //
            // gridUsuarios
            //
            this.gridUsuarios.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridUsuarios.Name = "gridUsuarios";
            this.gridUsuarios.TabIndex = 2;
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
            this.lblContador.Text = "0 usuarios";
            this.lblContador.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            //
            // flujoFiltros
            //
            this.flujoFiltros.BackColor = System.Drawing.Color.White;
            this.flujoFiltros.Controls.Add(this.campoBuscar);
            this.flujoFiltros.Controls.Add(this.comboFiltroRol);
            this.flujoFiltros.Controls.Add(this.comboFiltroEstado);
            this.flujoFiltros.Dock = System.Windows.Forms.DockStyle.Top;
            this.flujoFiltros.Height = 92;
            this.flujoFiltros.Name = "flujoFiltros";
            this.flujoFiltros.TabIndex = 0;
            //
            // campoBuscar
            //
            this.campoBuscar.Margin = new System.Windows.Forms.Padding(0, 0, 12, 10);
            this.campoBuscar.MaxLength = 60;
            this.campoBuscar.Name = "campoBuscar";
            this.campoBuscar.Size = new System.Drawing.Size(300, 38);
            this.campoBuscar.TabIndex = 0;
            //
            // comboFiltroRol
            //
            this.comboFiltroRol.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboFiltroRol.Font = ReservasHotel.UI.Controles.Tipografia.Texto;
            this.comboFiltroRol.Margin = new System.Windows.Forms.Padding(0, 7, 12, 10);
            this.comboFiltroRol.Name = "comboFiltroRol";
            this.comboFiltroRol.Size = new System.Drawing.Size(150, 25);
            this.comboFiltroRol.TabIndex = 1;
            //
            // comboFiltroEstado
            //
            this.comboFiltroEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboFiltroEstado.Font = ReservasHotel.UI.Controles.Tipografia.Texto;
            this.comboFiltroEstado.Margin = new System.Windows.Forms.Padding(0, 7, 0, 10);
            this.comboFiltroEstado.Name = "comboFiltroEstado";
            this.comboFiltroEstado.Size = new System.Drawing.Size(130, 25);
            this.comboFiltroEstado.TabIndex = 2;
            //
            // panelEdicion
            //
            this.panelEdicion.ColorBorde = ReservasHotel.UI.Controles.Paleta.BordeSuave;
            this.panelEdicion.Controls.Add(this.lblNota);
            this.panelEdicion.Controls.Add(this.botonClave);
            this.panelEdicion.Controls.Add(this.botonEstado);
            this.panelEdicion.Controls.Add(this.botonGuardar);
            this.panelEdicion.Controls.Add(this.campoClave);
            this.panelEdicion.Controls.Add(this.lblClave);
            this.panelEdicion.Controls.Add(this.chkActivo);
            this.panelEdicion.Controls.Add(this.comboRol);
            this.panelEdicion.Controls.Add(this.lblRol);
            this.panelEdicion.Controls.Add(this.campoCorreo);
            this.panelEdicion.Controls.Add(this.lblCorreo);
            this.panelEdicion.Controls.Add(this.campoNombre);
            this.panelEdicion.Controls.Add(this.lblNombre);
            this.panelEdicion.Controls.Add(this.lblTituloEdicion);
            this.panelEdicion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelEdicion.Margin = new System.Windows.Forms.Padding(0);
            this.panelEdicion.Name = "panelEdicion";
            this.panelEdicion.Radio = 10;
            this.panelEdicion.TabIndex = 1;
            //
            // lblNota
            //
            this.lblNota.Font = ReservasHotel.UI.Controles.Tipografia.TextoPequeno;
            this.lblNota.ForeColor = ReservasHotel.UI.Controles.Paleta.TextoSecundario;
            this.lblNota.Location = new System.Drawing.Point(16, 440);
            this.lblNota.Name = "lblNota";
            this.lblNota.Size = new System.Drawing.Size(344, 60);
            this.lblNota.TabIndex = 13;
            this.lblNota.Text = "La contraseña se guarda cifrada (SHA-256). Un usuario desactivado no puede iniciar sesión.";
            //
            // botonClave
            //
            this.botonClave.BackColor = System.Drawing.Color.White;
            this.botonClave.Font = ReservasHotel.UI.Controles.Tipografia.BotonMediano;
            this.botonClave.Location = new System.Drawing.Point(194, 386);
            this.botonClave.Name = "botonClave";
            this.botonClave.Primario = false;
            this.botonClave.Size = new System.Drawing.Size(166, 40);
            this.botonClave.TabIndex = 12;
            this.botonClave.Text = "Restablecer clave";
            //
            // botonEstado
            //
            this.botonEstado.BackColor = System.Drawing.Color.White;
            this.botonEstado.Font = ReservasHotel.UI.Controles.Tipografia.BotonMediano;
            this.botonEstado.Location = new System.Drawing.Point(16, 386);
            this.botonEstado.Name = "botonEstado";
            this.botonEstado.Primario = false;
            this.botonEstado.Size = new System.Drawing.Size(166, 40);
            this.botonEstado.TabIndex = 11;
            this.botonEstado.Text = "Desactivar";
            //
            // botonGuardar
            //
            this.botonGuardar.BackColor = System.Drawing.Color.White;
            this.botonGuardar.Font = ReservasHotel.UI.Controles.Tipografia.BotonMediano;
            this.botonGuardar.Location = new System.Drawing.Point(16, 332);
            this.botonGuardar.Name = "botonGuardar";
            this.botonGuardar.Size = new System.Drawing.Size(344, 44);
            this.botonGuardar.TabIndex = 10;
            this.botonGuardar.Text = "Guardar";
            //
            // campoClave
            //
            this.campoClave.Location = new System.Drawing.Point(16, 280);
            this.campoClave.MaxLength = 128;
            this.campoClave.Name = "campoClave";
            this.campoClave.Size = new System.Drawing.Size(344, 38);
            this.campoClave.TabIndex = 9;
            //
            // lblClave
            //
            this.lblClave.BackColor = System.Drawing.Color.White;
            this.lblClave.Location = new System.Drawing.Point(16, 258);
            this.lblClave.Name = "lblClave";
            this.lblClave.Nota = "(mínimo 6 caracteres)";
            this.lblClave.Obligatorio = true;
            this.lblClave.Size = new System.Drawing.Size(344, 18);
            this.lblClave.TabIndex = 8;
            this.lblClave.Text = "Contraseña inicial";
            //
            // chkActivo
            //
            this.chkActivo.BackColor = System.Drawing.Color.White;
            this.chkActivo.Checked = true;
            this.chkActivo.Location = new System.Drawing.Point(204, 220);
            this.chkActivo.Name = "chkActivo";
            this.chkActivo.Size = new System.Drawing.Size(156, 22);
            this.chkActivo.TabIndex = 7;
            this.chkActivo.Text = "Usuario activo";
            //
            // comboRol
            //
            this.comboRol.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboRol.Font = ReservasHotel.UI.Controles.Tipografia.Texto;
            this.comboRol.Location = new System.Drawing.Point(16, 218);
            this.comboRol.Name = "comboRol";
            this.comboRol.Size = new System.Drawing.Size(170, 25);
            this.comboRol.TabIndex = 6;
            //
            // lblRol
            //
            this.lblRol.BackColor = System.Drawing.Color.White;
            this.lblRol.Location = new System.Drawing.Point(16, 196);
            this.lblRol.Name = "lblRol";
            this.lblRol.Obligatorio = true;
            this.lblRol.Size = new System.Drawing.Size(170, 18);
            this.lblRol.TabIndex = 5;
            this.lblRol.Text = "Rol";
            //
            // campoCorreo
            //
            this.campoCorreo.Location = new System.Drawing.Point(16, 144);
            this.campoCorreo.MaxLength = 120;
            this.campoCorreo.Name = "campoCorreo";
            this.campoCorreo.Size = new System.Drawing.Size(344, 38);
            this.campoCorreo.TabIndex = 4;
            //
            // lblCorreo
            //
            this.lblCorreo.BackColor = System.Drawing.Color.White;
            this.lblCorreo.Location = new System.Drawing.Point(16, 122);
            this.lblCorreo.Name = "lblCorreo";
            this.lblCorreo.Obligatorio = true;
            this.lblCorreo.Size = new System.Drawing.Size(344, 18);
            this.lblCorreo.TabIndex = 3;
            this.lblCorreo.Text = "Correo electrónico";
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
            this.lblNombre.Text = "Nombre completo";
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
            this.lblTituloEdicion.Text = "Nuevo usuario";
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
            this.ClientSize = new System.Drawing.Size(1040, 760);
            this.Controls.Add(this.panelCuerpo);
            this.Controls.Add(this.encabezado);
            this.Name = "FrmUsuarios";
            this.Text = "Usuarios";
            this.panelCuerpo.ResumeLayout(false);
            this.tabla.ResumeLayout(false);
            this.panelGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridUsuarios)).EndInit();
            this.flujoFiltros.ResumeLayout(false);
            this.panelEdicion.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.errores)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private ReservasHotel.UI.Controles.EncabezadoModulo encabezado;
        private ReservasHotel.UI.Controles.Boton botonNuevo;
        private System.Windows.Forms.Panel panelCuerpo;
        private System.Windows.Forms.TableLayoutPanel tabla;
        private ReservasHotel.UI.Controles.PanelRedondeado panelGrid;
        private System.Windows.Forms.DataGridView gridUsuarios;
        private System.Windows.Forms.Label lblContador;
        private System.Windows.Forms.FlowLayoutPanel flujoFiltros;
        private ReservasHotel.UI.Controles.CampoTexto campoBuscar;
        private System.Windows.Forms.ComboBox comboFiltroRol;
        private System.Windows.Forms.ComboBox comboFiltroEstado;
        private ReservasHotel.UI.Controles.PanelRedondeado panelEdicion;
        private System.Windows.Forms.Label lblNota;
        private ReservasHotel.UI.Controles.Boton botonClave;
        private ReservasHotel.UI.Controles.Boton botonEstado;
        private ReservasHotel.UI.Controles.Boton botonGuardar;
        private ReservasHotel.UI.Controles.CampoContrasena campoClave;
        private ReservasHotel.UI.Controles.EtiquetaCampo lblClave;
        private ReservasHotel.UI.Controles.CasillaVerificacion chkActivo;
        private System.Windows.Forms.ComboBox comboRol;
        private ReservasHotel.UI.Controles.EtiquetaCampo lblRol;
        private ReservasHotel.UI.Controles.CampoTexto campoCorreo;
        private ReservasHotel.UI.Controles.EtiquetaCampo lblCorreo;
        private ReservasHotel.UI.Controles.CampoTexto campoNombre;
        private ReservasHotel.UI.Controles.EtiquetaCampo lblNombre;
        private System.Windows.Forms.Label lblTituloEdicion;
        private System.Windows.Forms.ErrorProvider errores;
        private System.Windows.Forms.Timer temporizadorBusqueda;
    }
}
