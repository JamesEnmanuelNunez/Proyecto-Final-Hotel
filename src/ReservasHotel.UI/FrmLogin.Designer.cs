namespace ReservasHotel.UI
{
    partial class FrmLogin
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Código generado por el diseñador

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido del método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panelMarca = new System.Windows.Forms.Panel();
            this.lblPieMarca = new System.Windows.Forms.Label();
            this.separadorMarca = new System.Windows.Forms.Panel();
            this.lblDescripcionMarca = new System.Windows.Forms.Label();
            this.lblSubtituloMarca = new System.Windows.Forms.Label();
            this.lblNombreMarca = new System.Windows.Forms.Label();
            this.logoMarca = new ReservasHotel.UI.Controles.LogoClaria();
            this.lineaMarca = new System.Windows.Forms.Panel();
            this.panelAcceso = new System.Windows.Forms.Panel();
            this.tarjetaAcceso = new ReservasHotel.UI.Controles.PanelRedondeado();
            this.linkCrearCuenta = new System.Windows.Forms.LinkLabel();
            this.separadorAcceso = new System.Windows.Forms.Panel();
            this.botonIngresar = new ReservasHotel.UI.Controles.Boton();
            this.linkOlvido = new System.Windows.Forms.LinkLabel();
            this.chkRecordar = new ReservasHotel.UI.Controles.CasillaVerificacion();
            this.campoContrasena = new ReservasHotel.UI.Controles.CampoContrasena();
            this.lblContrasena = new ReservasHotel.UI.Controles.EtiquetaCampo();
            this.campoCorreo = new ReservasHotel.UI.Controles.CampoTexto();
            this.lblCorreo = new ReservasHotel.UI.Controles.EtiquetaCampo();
            this.lblSubtituloAcceso = new System.Windows.Forms.Label();
            this.lblTituloAcceso = new System.Windows.Forms.Label();
            this.errores = new System.Windows.Forms.ErrorProvider(this.components);
            this.panelMarca.SuspendLayout();
            this.panelAcceso.SuspendLayout();
            this.tarjetaAcceso.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errores)).BeginInit();
            this.SuspendLayout();
            // 
            // panelMarca
            // 
            this.panelMarca.BackColor = ReservasHotel.UI.Controles.Paleta.SuperficieVariante;
            this.panelMarca.Controls.Add(this.lblPieMarca);
            this.panelMarca.Controls.Add(this.separadorMarca);
            this.panelMarca.Controls.Add(this.lblDescripcionMarca);
            this.panelMarca.Controls.Add(this.lblSubtituloMarca);
            this.panelMarca.Controls.Add(this.lblNombreMarca);
            this.panelMarca.Controls.Add(this.logoMarca);
            this.panelMarca.Controls.Add(this.lineaMarca);
            this.panelMarca.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelMarca.Location = new System.Drawing.Point(0, 0);
            this.panelMarca.Name = "panelMarca";
            this.panelMarca.Size = new System.Drawing.Size(440, 700);
            this.panelMarca.TabIndex = 0;
            // 
            // lblPieMarca
            // 
            this.lblPieMarca.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblPieMarca.Font = ReservasHotel.UI.Controles.Tipografia.TextoPequeno;
            this.lblPieMarca.ForeColor = ReservasHotel.UI.Controles.Paleta.TextoSecundario;
            this.lblPieMarca.Location = new System.Drawing.Point(32, 648);
            this.lblPieMarca.Name = "lblPieMarca";
            this.lblPieMarca.Size = new System.Drawing.Size(376, 20);
            this.lblPieMarca.TabIndex = 5;
            this.lblPieMarca.Text = "Claria · Proyecto Final v1.0";
            this.lblPieMarca.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // separadorMarca
            // 
            this.separadorMarca.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.separadorMarca.BackColor = ReservasHotel.UI.Controles.Paleta.Borde;
            this.separadorMarca.Location = new System.Drawing.Point(32, 636);
            this.separadorMarca.Name = "separadorMarca";
            this.separadorMarca.Size = new System.Drawing.Size(376, 1);
            this.separadorMarca.TabIndex = 4;
            // 
            // lblDescripcionMarca
            // 
            this.lblDescripcionMarca.Font = ReservasHotel.UI.Controles.Tipografia.Texto;
            this.lblDescripcionMarca.ForeColor = ReservasHotel.UI.Controles.Paleta.TextoSecundario;
            this.lblDescripcionMarca.Location = new System.Drawing.Point(32, 244);
            this.lblDescripcionMarca.Name = "lblDescripcionMarca";
            this.lblDescripcionMarca.Size = new System.Drawing.Size(380, 52);
            this.lblDescripcionMarca.TabIndex = 3;
            this.lblDescripcionMarca.Text = "Gestión de habitaciones, control de disponibilidad y reportes en tiempo real en un entorno sereno y claro.";
            // 
            // lblSubtituloMarca
            // 
            this.lblSubtituloMarca.Font = ReservasHotel.UI.Controles.Tipografia.Subtitulo;
            this.lblSubtituloMarca.ForeColor = ReservasHotel.UI.Controles.Paleta.TextoSecundario;
            this.lblSubtituloMarca.Location = new System.Drawing.Point(32, 208);
            this.lblSubtituloMarca.Name = "lblSubtituloMarca";
            this.lblSubtituloMarca.Size = new System.Drawing.Size(376, 28);
            this.lblSubtituloMarca.TabIndex = 2;
            this.lblSubtituloMarca.Text = "Sistema de Reservas de Hotel";
            this.lblSubtituloMarca.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblNombreMarca
            // 
            this.lblNombreMarca.Font = ReservasHotel.UI.Controles.Tipografia.Display;
            this.lblNombreMarca.ForeColor = ReservasHotel.UI.Controles.Paleta.Texto;
            this.lblNombreMarca.Location = new System.Drawing.Point(32, 146);
            this.lblNombreMarca.Name = "lblNombreMarca";
            this.lblNombreMarca.Size = new System.Drawing.Size(376, 52);
            this.lblNombreMarca.TabIndex = 1;
            this.lblNombreMarca.Text = "Claria";
            this.lblNombreMarca.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // logoMarca
            // 
            this.logoMarca.ConMarco = true;
            this.logoMarca.Location = new System.Drawing.Point(32, 32);
            this.logoMarca.Name = "logoMarca";
            this.logoMarca.Size = new System.Drawing.Size(80, 80);
            this.logoMarca.TabIndex = 0;
            // 
            // lineaMarca
            // 
            this.lineaMarca.BackColor = ReservasHotel.UI.Controles.Paleta.Borde;
            this.lineaMarca.Dock = System.Windows.Forms.DockStyle.Right;
            this.lineaMarca.Location = new System.Drawing.Point(439, 0);
            this.lineaMarca.Name = "lineaMarca";
            this.lineaMarca.Size = new System.Drawing.Size(1, 700);
            this.lineaMarca.TabIndex = 6;
            // 
            // panelAcceso
            // 
            this.panelAcceso.BackColor = ReservasHotel.UI.Controles.Paleta.Fondo;
            this.panelAcceso.Controls.Add(this.tarjetaAcceso);
            this.panelAcceso.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelAcceso.Location = new System.Drawing.Point(440, 0);
            this.panelAcceso.Name = "panelAcceso";
            this.panelAcceso.Size = new System.Drawing.Size(660, 700);
            this.panelAcceso.TabIndex = 1;
            // 
            // tarjetaAcceso
            // 
            this.tarjetaAcceso.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.tarjetaAcceso.Controls.Add(this.linkCrearCuenta);
            this.tarjetaAcceso.Controls.Add(this.separadorAcceso);
            this.tarjetaAcceso.Controls.Add(this.botonIngresar);
            this.tarjetaAcceso.Controls.Add(this.linkOlvido);
            this.tarjetaAcceso.Controls.Add(this.chkRecordar);
            this.tarjetaAcceso.Controls.Add(this.campoContrasena);
            this.tarjetaAcceso.Controls.Add(this.lblContrasena);
            this.tarjetaAcceso.Controls.Add(this.campoCorreo);
            this.tarjetaAcceso.Controls.Add(this.lblCorreo);
            this.tarjetaAcceso.Controls.Add(this.lblSubtituloAcceso);
            this.tarjetaAcceso.Controls.Add(this.lblTituloAcceso);
            this.tarjetaAcceso.Location = new System.Drawing.Point(110, 132);
            this.tarjetaAcceso.Name = "tarjetaAcceso";
            this.tarjetaAcceso.Size = new System.Drawing.Size(440, 436);
            this.tarjetaAcceso.TabIndex = 0;
            // 
            // linkCrearCuenta
            // 
            this.linkCrearCuenta.ActiveLinkColor = ReservasHotel.UI.Controles.Paleta.TextoPrimarioContenedor;
            this.linkCrearCuenta.Font = ReservasHotel.UI.Controles.Tipografia.TextoPequeno;
            this.linkCrearCuenta.ForeColor = ReservasHotel.UI.Controles.Paleta.TextoSecundario;
            this.linkCrearCuenta.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.linkCrearCuenta.LinkColor = ReservasHotel.UI.Controles.Paleta.Primario;
            this.linkCrearCuenta.Location = new System.Drawing.Point(32, 380);
            this.linkCrearCuenta.Name = "linkCrearCuenta";
            this.linkCrearCuenta.Size = new System.Drawing.Size(376, 24);
            this.linkCrearCuenta.TabIndex = 5;
            this.linkCrearCuenta.TabStop = true;
            this.linkCrearCuenta.Text = "¿No tienes cuenta? Crear cuenta de cliente";
            this.linkCrearCuenta.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.linkCrearCuenta.VisitedLinkColor = ReservasHotel.UI.Controles.Paleta.Primario;
            // 
            // separadorAcceso
            // 
            this.separadorAcceso.BackColor = ReservasHotel.UI.Controles.Paleta.Borde;
            this.separadorAcceso.Location = new System.Drawing.Point(32, 366);
            this.separadorAcceso.Name = "separadorAcceso";
            this.separadorAcceso.Size = new System.Drawing.Size(376, 1);
            this.separadorAcceso.TabIndex = 11;
            // 
            // botonIngresar
            // 
            this.botonIngresar.Location = new System.Drawing.Point(32, 306);
            this.botonIngresar.Name = "botonIngresar";
            this.botonIngresar.Size = new System.Drawing.Size(376, 44);
            this.botonIngresar.TabIndex = 4;
            this.botonIngresar.Text = "Ingresar";
            // 
            // linkOlvido
            // 
            this.linkOlvido.ActiveLinkColor = ReservasHotel.UI.Controles.Paleta.TextoPrimarioContenedor;
            this.linkOlvido.Font = ReservasHotel.UI.Controles.Tipografia.Etiqueta;
            this.linkOlvido.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.linkOlvido.LinkColor = ReservasHotel.UI.Controles.Paleta.Primario;
            this.linkOlvido.Location = new System.Drawing.Point(238, 266);
            this.linkOlvido.Name = "linkOlvido";
            this.linkOlvido.Size = new System.Drawing.Size(170, 24);
            this.linkOlvido.TabIndex = 3;
            this.linkOlvido.TabStop = true;
            this.linkOlvido.Text = "Olvidé mi contraseña";
            this.linkOlvido.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.linkOlvido.VisitedLinkColor = ReservasHotel.UI.Controles.Paleta.Primario;
            // 
            // chkRecordar
            // 
            this.chkRecordar.Location = new System.Drawing.Point(32, 266);
            this.chkRecordar.Name = "chkRecordar";
            this.chkRecordar.Size = new System.Drawing.Size(190, 24);
            this.chkRecordar.TabIndex = 2;
            this.chkRecordar.Text = "Recordar mi correo";
            // 
            // campoContrasena
            // 
            this.campoContrasena.Location = new System.Drawing.Point(32, 206);
            this.campoContrasena.MaxLength = 128;
            this.campoContrasena.Name = "campoContrasena";
            this.campoContrasena.Size = new System.Drawing.Size(376, 40);
            this.campoContrasena.TabIndex = 1;
            // 
            // lblContrasena
            // 
            this.lblContrasena.Location = new System.Drawing.Point(32, 184);
            this.lblContrasena.Name = "lblContrasena";
            this.lblContrasena.Obligatorio = true;
            this.lblContrasena.Size = new System.Drawing.Size(376, 20);
            this.lblContrasena.TabIndex = 6;
            this.lblContrasena.Text = "Contraseña";
            // 
            // campoCorreo
            // 
            this.campoCorreo.Location = new System.Drawing.Point(32, 130);
            this.campoCorreo.MaxLength = 120;
            this.campoCorreo.Name = "campoCorreo";
            this.campoCorreo.Size = new System.Drawing.Size(376, 40);
            this.campoCorreo.TabIndex = 0;
            this.campoCorreo.Texto = "admin@gestion.test";
            // 
            // lblCorreo
            // 
            this.lblCorreo.Location = new System.Drawing.Point(32, 108);
            this.lblCorreo.Name = "lblCorreo";
            this.lblCorreo.Obligatorio = true;
            this.lblCorreo.Size = new System.Drawing.Size(376, 20);
            this.lblCorreo.TabIndex = 7;
            this.lblCorreo.Text = "Correo electrónico";
            // 
            // lblSubtituloAcceso
            // 
            this.lblSubtituloAcceso.Font = ReservasHotel.UI.Controles.Tipografia.Texto;
            this.lblSubtituloAcceso.ForeColor = ReservasHotel.UI.Controles.Paleta.TextoSecundario;
            this.lblSubtituloAcceso.Location = new System.Drawing.Point(32, 70);
            this.lblSubtituloAcceso.Name = "lblSubtituloAcceso";
            this.lblSubtituloAcceso.Size = new System.Drawing.Size(376, 24);
            this.lblSubtituloAcceso.TabIndex = 8;
            this.lblSubtituloAcceso.Text = "Ingrese sus credenciales para acceder al sistema.";
            this.lblSubtituloAcceso.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTituloAcceso
            // 
            this.lblTituloAcceso.Font = ReservasHotel.UI.Controles.Tipografia.Titulo;
            this.lblTituloAcceso.ForeColor = ReservasHotel.UI.Controles.Paleta.Texto;
            this.lblTituloAcceso.Location = new System.Drawing.Point(32, 30);
            this.lblTituloAcceso.Name = "lblTituloAcceso";
            this.lblTituloAcceso.Size = new System.Drawing.Size(376, 36);
            this.lblTituloAcceso.TabIndex = 9;
            this.lblTituloAcceso.Text = "Iniciar sesión";
            this.lblTituloAcceso.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // errores
            // 
            this.errores.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errores.ContainerControl = this;
            // 
            // FrmLogin
            // 
            this.AcceptButton = this.botonIngresar;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = ReservasHotel.UI.Controles.Paleta.Fondo;
            this.ClientSize = new System.Drawing.Size(1100, 700);
            this.Controls.Add(this.panelAcceso);
            this.Controls.Add(this.panelMarca);
            this.DoubleBuffered = true;
            this.Font = ReservasHotel.UI.Controles.Tipografia.Texto;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = true;
            this.Name = "FrmLogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Claria · Iniciar sesión";
            this.panelMarca.ResumeLayout(false);
            this.panelAcceso.ResumeLayout(false);
            this.tarjetaAcceso.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.errores)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelMarca;
        private System.Windows.Forms.Label lblPieMarca;
        private System.Windows.Forms.Panel separadorMarca;
        private System.Windows.Forms.Label lblDescripcionMarca;
        private System.Windows.Forms.Label lblSubtituloMarca;
        private System.Windows.Forms.Label lblNombreMarca;
        private ReservasHotel.UI.Controles.LogoClaria logoMarca;
        private System.Windows.Forms.Panel lineaMarca;
        private System.Windows.Forms.Panel panelAcceso;
        private ReservasHotel.UI.Controles.PanelRedondeado tarjetaAcceso;
        private System.Windows.Forms.LinkLabel linkCrearCuenta;
        private System.Windows.Forms.Panel separadorAcceso;
        private ReservasHotel.UI.Controles.Boton botonIngresar;
        private System.Windows.Forms.LinkLabel linkOlvido;
        private ReservasHotel.UI.Controles.CasillaVerificacion chkRecordar;
        private ReservasHotel.UI.Controles.CampoContrasena campoContrasena;
        private ReservasHotel.UI.Controles.EtiquetaCampo lblContrasena;
        private ReservasHotel.UI.Controles.CampoTexto campoCorreo;
        private ReservasHotel.UI.Controles.EtiquetaCampo lblCorreo;
        private System.Windows.Forms.Label lblSubtituloAcceso;
        private System.Windows.Forms.Label lblTituloAcceso;
        private System.Windows.Forms.ErrorProvider errores;
    }
}
