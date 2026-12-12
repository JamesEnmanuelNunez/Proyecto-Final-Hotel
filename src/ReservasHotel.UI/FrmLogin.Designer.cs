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
            this.franjaOro = new System.Windows.Forms.Panel();
            this.lblPieMarca = new System.Windows.Forms.Label();
            this.lblDescripcionMarca = new System.Windows.Forms.Label();
            this.lblSubtituloMarca = new System.Windows.Forms.Label();
            this.tituloHotel = new ReservasHotel.UI.Controles.TextoEspaciado();
            this.escudo = new ReservasHotel.UI.Controles.EscudoHotel();
            this.panelAcceso = new System.Windows.Forms.Panel();
            this.linkCrearCuenta = new System.Windows.Forms.LinkLabel();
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
            ((System.ComponentModel.ISupportInitialize)(this.errores)).BeginInit();
            this.SuspendLayout();
            // 
            // panelMarca
            // 
            this.panelMarca.BackColor = ReservasHotel.UI.Controles.Paleta.AzulNoche;
            this.panelMarca.Controls.Add(this.franjaOro);
            this.panelMarca.Controls.Add(this.lblPieMarca);
            this.panelMarca.Controls.Add(this.lblDescripcionMarca);
            this.panelMarca.Controls.Add(this.lblSubtituloMarca);
            this.panelMarca.Controls.Add(this.tituloHotel);
            this.panelMarca.Controls.Add(this.escudo);
            this.panelMarca.Location = new System.Drawing.Point(0, 0);
            this.panelMarca.Name = "panelMarca";
            this.panelMarca.Size = new System.Drawing.Size(435, 660);
            this.panelMarca.TabIndex = 0;
            // 
            // franjaOro
            // 
            this.franjaOro.BackColor = ReservasHotel.UI.Controles.Paleta.Dorado;
            this.franjaOro.Location = new System.Drawing.Point(430, 0);
            this.franjaOro.Name = "franjaOro";
            this.franjaOro.Size = new System.Drawing.Size(5, 660);
            this.franjaOro.TabIndex = 0;
            // 
            // lblPieMarca
            // 
            this.lblPieMarca.BackColor = ReservasHotel.UI.Controles.Paleta.AzulNoche;
            this.lblPieMarca.Font = ReservasHotel.UI.Controles.Tipografia.Micro;
            this.lblPieMarca.ForeColor = ReservasHotel.UI.Controles.Paleta.TextoSobreOscuroSuave;
            this.lblPieMarca.Location = new System.Drawing.Point(0, 612);
            this.lblPieMarca.Name = "lblPieMarca";
            this.lblPieMarca.Size = new System.Drawing.Size(430, 20);
            this.lblPieMarca.TabIndex = 5;
            this.lblPieMarca.Text = "Proyecto Final · v1.0";
            this.lblPieMarca.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblDescripcionMarca
            // 
            this.lblDescripcionMarca.BackColor = ReservasHotel.UI.Controles.Paleta.AzulNoche;
            this.lblDescripcionMarca.Font = ReservasHotel.UI.Controles.Tipografia.Texto;
            this.lblDescripcionMarca.ForeColor = ReservasHotel.UI.Controles.Paleta.TextoSobreOscuroSuave;
            this.lblDescripcionMarca.Location = new System.Drawing.Point(65, 333);
            this.lblDescripcionMarca.Name = "lblDescripcionMarca";
            this.lblDescripcionMarca.Size = new System.Drawing.Size(300, 64);
            this.lblDescripcionMarca.TabIndex = 4;
            this.lblDescripcionMarca.Text = "Gestión de habitaciones, control de disponibilidad y reportes en tiempo real.";
            this.lblDescripcionMarca.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSubtituloMarca
            // 
            this.lblSubtituloMarca.BackColor = ReservasHotel.UI.Controles.Paleta.AzulNoche;
            this.lblSubtituloMarca.Font = ReservasHotel.UI.Controles.Tipografia.MarcaSubtitulo;
            this.lblSubtituloMarca.ForeColor = ReservasHotel.UI.Controles.Paleta.Dorado;
            this.lblSubtituloMarca.Location = new System.Drawing.Point(0, 294);
            this.lblSubtituloMarca.Name = "lblSubtituloMarca";
            this.lblSubtituloMarca.Size = new System.Drawing.Size(430, 28);
            this.lblSubtituloMarca.TabIndex = 3;
            this.lblSubtituloMarca.Text = "Sistema de Reservas";
            this.lblSubtituloMarca.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tituloHotel
            // 
            this.tituloHotel.BackColor = ReservasHotel.UI.Controles.Paleta.AzulNoche;
            this.tituloHotel.Espaciado = 3.2F;
            this.tituloHotel.Font = ReservasHotel.UI.Controles.Tipografia.Marca;
            this.tituloHotel.ForeColor = System.Drawing.Color.White;
            this.tituloHotel.Location = new System.Drawing.Point(0, 248);
            this.tituloHotel.Name = "tituloHotel";
            this.tituloHotel.Size = new System.Drawing.Size(430, 40);
            this.tituloHotel.TabIndex = 2;
            this.tituloHotel.Text = "HOTEL GESTIÓN";
            // 
            // escudo
            // 
            this.escudo.BackColor = ReservasHotel.UI.Controles.Paleta.AzulNoche;
            this.escudo.Location = new System.Drawing.Point(159, 112);
            this.escudo.Name = "escudo";
            this.escudo.Size = new System.Drawing.Size(112, 120);
            this.escudo.TabIndex = 1;
            // 
            // panelAcceso
            // 
            this.panelAcceso.BackColor = System.Drawing.Color.White;
            this.panelAcceso.Controls.Add(this.linkCrearCuenta);
            this.panelAcceso.Controls.Add(this.botonIngresar);
            this.panelAcceso.Controls.Add(this.linkOlvido);
            this.panelAcceso.Controls.Add(this.chkRecordar);
            this.panelAcceso.Controls.Add(this.campoContrasena);
            this.panelAcceso.Controls.Add(this.lblContrasena);
            this.panelAcceso.Controls.Add(this.campoCorreo);
            this.panelAcceso.Controls.Add(this.lblCorreo);
            this.panelAcceso.Controls.Add(this.lblSubtituloAcceso);
            this.panelAcceso.Controls.Add(this.lblTituloAcceso);
            this.panelAcceso.Location = new System.Drawing.Point(435, 0);
            this.panelAcceso.Name = "panelAcceso";
            this.panelAcceso.Size = new System.Drawing.Size(625, 660);
            this.panelAcceso.TabIndex = 1;
            // 
            // linkCrearCuenta
            // 
            this.linkCrearCuenta.ActiveLinkColor = ReservasHotel.UI.Controles.Paleta.AzulEnlaceActivo;
            this.linkCrearCuenta.BackColor = System.Drawing.Color.White;
            this.linkCrearCuenta.Font = ReservasHotel.UI.Controles.Tipografia.Texto;
            this.linkCrearCuenta.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.linkCrearCuenta.LinkColor = ReservasHotel.UI.Controles.Paleta.AzulEnlace;
            this.linkCrearCuenta.Location = new System.Drawing.Point(120, 596);
            this.linkCrearCuenta.Name = "linkCrearCuenta";
            this.linkCrearCuenta.Size = new System.Drawing.Size(388, 24);
            this.linkCrearCuenta.TabIndex = 5;
            this.linkCrearCuenta.TabStop = true;
            this.linkCrearCuenta.Text = "¿No tienes cuenta? Crear cuenta de cliente";
            this.linkCrearCuenta.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.linkCrearCuenta.VisitedLinkColor = ReservasHotel.UI.Controles.Paleta.AzulEnlace;
            // 
            // botonIngresar
            // 
            this.botonIngresar.BackColor = System.Drawing.Color.White;
            this.botonIngresar.Font = ReservasHotel.UI.Controles.Tipografia.Boton;
            this.botonIngresar.Location = new System.Drawing.Point(120, 402);
            this.botonIngresar.Name = "botonIngresar";
            this.botonIngresar.Primario = true;
            this.botonIngresar.Radio = 8;
            this.botonIngresar.Size = new System.Drawing.Size(388, 48);
            this.botonIngresar.TabIndex = 4;
            this.botonIngresar.Text = "INGRESAR";
            // 
            // linkOlvido
            // 
            this.linkOlvido.ActiveLinkColor = ReservasHotel.UI.Controles.Paleta.AzulEnlaceActivo;
            this.linkOlvido.BackColor = System.Drawing.Color.White;
            this.linkOlvido.Font = ReservasHotel.UI.Controles.Tipografia.TextoPequeno;
            this.linkOlvido.LinkBehavior = System.Windows.Forms.LinkBehavior.AlwaysUnderline;
            this.linkOlvido.LinkColor = ReservasHotel.UI.Controles.Paleta.AzulEnlace;
            this.linkOlvido.Location = new System.Drawing.Point(318, 359);
            this.linkOlvido.Name = "linkOlvido";
            this.linkOlvido.Size = new System.Drawing.Size(190, 22);
            this.linkOlvido.TabIndex = 3;
            this.linkOlvido.TabStop = true;
            this.linkOlvido.Text = "Olvidé mi contraseña";
            this.linkOlvido.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.linkOlvido.VisitedLinkColor = ReservasHotel.UI.Controles.Paleta.AzulEnlace;
            // 
            // chkRecordar
            // 
            this.chkRecordar.BackColor = System.Drawing.Color.White;
            this.chkRecordar.Font = ReservasHotel.UI.Controles.Tipografia.TextoPequeno;
            this.chkRecordar.Location = new System.Drawing.Point(120, 359);
            this.chkRecordar.Name = "chkRecordar";
            this.chkRecordar.Size = new System.Drawing.Size(180, 22);
            this.chkRecordar.TabIndex = 2;
            this.chkRecordar.Text = "Recordar mi correo";
            // 
            // campoContrasena
            // 
            this.campoContrasena.BackColor = System.Drawing.Color.White;
            this.campoContrasena.Font = ReservasHotel.UI.Controles.Tipografia.Entrada;
            this.campoContrasena.Location = new System.Drawing.Point(120, 300);
            this.campoContrasena.MaxLength = 128;
            this.campoContrasena.Name = "campoContrasena";
            this.campoContrasena.Size = new System.Drawing.Size(388, 42);
            this.campoContrasena.TabIndex = 1;
            // 
            // lblContrasena
            // 
            this.lblContrasena.BackColor = System.Drawing.Color.White;
            this.lblContrasena.Font = ReservasHotel.UI.Controles.Tipografia.Etiqueta;
            this.lblContrasena.ForeColor = ReservasHotel.UI.Controles.Paleta.TextoEtiqueta;
            this.lblContrasena.Location = new System.Drawing.Point(120, 279);
            this.lblContrasena.Name = "lblContrasena";
            this.lblContrasena.Obligatorio = true;
            this.lblContrasena.Size = new System.Drawing.Size(388, 18);
            this.lblContrasena.TabIndex = 6;
            this.lblContrasena.Text = "Contraseña";
            // 
            // campoCorreo
            // 
            this.campoCorreo.BackColor = System.Drawing.Color.White;
            this.campoCorreo.Font = ReservasHotel.UI.Controles.Tipografia.Entrada;
            this.campoCorreo.Location = new System.Drawing.Point(120, 213);
            this.campoCorreo.MaxLength = 120;
            this.campoCorreo.Name = "campoCorreo";
            this.campoCorreo.Size = new System.Drawing.Size(388, 42);
            this.campoCorreo.TabIndex = 0;
            this.campoCorreo.Texto = "admin@gestion.test";
            // 
            // lblCorreo
            // 
            this.lblCorreo.BackColor = System.Drawing.Color.White;
            this.lblCorreo.Font = ReservasHotel.UI.Controles.Tipografia.Etiqueta;
            this.lblCorreo.ForeColor = ReservasHotel.UI.Controles.Paleta.TextoEtiqueta;
            this.lblCorreo.Location = new System.Drawing.Point(120, 192);
            this.lblCorreo.Name = "lblCorreo";
            this.lblCorreo.Obligatorio = true;
            this.lblCorreo.Size = new System.Drawing.Size(388, 18);
            this.lblCorreo.TabIndex = 7;
            this.lblCorreo.Text = "Correo electrónico";
            // 
            // lblSubtituloAcceso
            // 
            this.lblSubtituloAcceso.BackColor = System.Drawing.Color.White;
            this.lblSubtituloAcceso.Font = ReservasHotel.UI.Controles.Tipografia.Subtitulo;
            this.lblSubtituloAcceso.ForeColor = ReservasHotel.UI.Controles.Paleta.TextoSecundario;
            this.lblSubtituloAcceso.Location = new System.Drawing.Point(120, 136);
            this.lblSubtituloAcceso.Name = "lblSubtituloAcceso";
            this.lblSubtituloAcceso.Size = new System.Drawing.Size(388, 22);
            this.lblSubtituloAcceso.TabIndex = 8;
            this.lblSubtituloAcceso.Text = "Ingrese sus credenciales para acceder al sistema.";
            this.lblSubtituloAcceso.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTituloAcceso
            // 
            this.lblTituloAcceso.BackColor = System.Drawing.Color.White;
            this.lblTituloAcceso.Font = ReservasHotel.UI.Controles.Tipografia.TituloGrande;
            this.lblTituloAcceso.ForeColor = ReservasHotel.UI.Controles.Paleta.TextoTitulo;
            this.lblTituloAcceso.Location = new System.Drawing.Point(120, 86);
            this.lblTituloAcceso.Name = "lblTituloAcceso";
            this.lblTituloAcceso.Size = new System.Drawing.Size(388, 44);
            this.lblTituloAcceso.TabIndex = 9;
            this.lblTituloAcceso.Text = "Iniciar Sesión";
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
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1060, 660);
            this.Controls.Add(this.panelAcceso);
            this.Controls.Add(this.panelMarca);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular,
                System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = true;
            this.Name = "FrmLogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FrmLogin - Sistema de Reservas de Hotel";
            this.panelMarca.ResumeLayout(false);
            this.panelAcceso.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.errores)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelMarca;
        private System.Windows.Forms.Panel franjaOro;
        private System.Windows.Forms.Label lblPieMarca;
        private System.Windows.Forms.Label lblDescripcionMarca;
        private System.Windows.Forms.Label lblSubtituloMarca;
        private ReservasHotel.UI.Controles.TextoEspaciado tituloHotel;
        private ReservasHotel.UI.Controles.EscudoHotel escudo;
        private System.Windows.Forms.Panel panelAcceso;
        private System.Windows.Forms.LinkLabel linkCrearCuenta;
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
