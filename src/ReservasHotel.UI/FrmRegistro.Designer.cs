namespace ReservasHotel.UI
{
    partial class FrmRegistro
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
            this.tarjetaRegistro = new ReservasHotel.UI.Controles.PanelRedondeado();
            this.linkIniciarSesion = new System.Windows.Forms.LinkLabel();
            this.separadorRegistro = new System.Windows.Forms.Panel();
            this.botonCrear = new ReservasHotel.UI.Controles.Boton();
            this.botonCancelar = new ReservasHotel.UI.Controles.Boton();
            this.aviso = new ReservasHotel.UI.Controles.PanelRedondeado();
            this.lblAviso = new System.Windows.Forms.Label();
            this.campoConfirmar = new ReservasHotel.UI.Controles.CampoContrasena();
            this.lblConfirmar = new ReservasHotel.UI.Controles.EtiquetaCampo();
            this.campoClave = new ReservasHotel.UI.Controles.CampoContrasena();
            this.lblClave = new ReservasHotel.UI.Controles.EtiquetaCampo();
            this.campoCorreo = new ReservasHotel.UI.Controles.CampoTexto();
            this.lblCorreo = new ReservasHotel.UI.Controles.EtiquetaCampo();
            this.campoNombre = new ReservasHotel.UI.Controles.CampoTexto();
            this.lblNombre = new ReservasHotel.UI.Controles.EtiquetaCampo();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.errores = new System.Windows.Forms.ErrorProvider(this.components);
            this.panelMarca.SuspendLayout();
            this.panelAcceso.SuspendLayout();
            this.tarjetaRegistro.SuspendLayout();
            this.aviso.SuspendLayout();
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
            this.panelAcceso.Controls.Add(this.tarjetaRegistro);
            this.panelAcceso.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelAcceso.Location = new System.Drawing.Point(440, 0);
            this.panelAcceso.Name = "panelAcceso";
            this.panelAcceso.Size = new System.Drawing.Size(660, 700);
            this.panelAcceso.TabIndex = 1;
            // 
            // tarjetaRegistro
            // 
            this.tarjetaRegistro.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.tarjetaRegistro.Controls.Add(this.linkIniciarSesion);
            this.tarjetaRegistro.Controls.Add(this.separadorRegistro);
            this.tarjetaRegistro.Controls.Add(this.botonCrear);
            this.tarjetaRegistro.Controls.Add(this.botonCancelar);
            this.tarjetaRegistro.Controls.Add(this.aviso);
            this.tarjetaRegistro.Controls.Add(this.campoConfirmar);
            this.tarjetaRegistro.Controls.Add(this.lblConfirmar);
            this.tarjetaRegistro.Controls.Add(this.campoClave);
            this.tarjetaRegistro.Controls.Add(this.lblClave);
            this.tarjetaRegistro.Controls.Add(this.campoCorreo);
            this.tarjetaRegistro.Controls.Add(this.lblCorreo);
            this.tarjetaRegistro.Controls.Add(this.campoNombre);
            this.tarjetaRegistro.Controls.Add(this.lblNombre);
            this.tarjetaRegistro.Controls.Add(this.lblSubtitulo);
            this.tarjetaRegistro.Controls.Add(this.lblTitulo);
            this.tarjetaRegistro.Location = new System.Drawing.Point(110, 48);
            this.tarjetaRegistro.Name = "tarjetaRegistro";
            this.tarjetaRegistro.Size = new System.Drawing.Size(440, 604);
            this.tarjetaRegistro.TabIndex = 0;
            // 
            // linkIniciarSesion
            // 
            this.linkIniciarSesion.ActiveLinkColor = ReservasHotel.UI.Controles.Paleta.TextoPrimarioContenedor;
            this.linkIniciarSesion.Font = ReservasHotel.UI.Controles.Tipografia.TextoPequeno;
            this.linkIniciarSesion.ForeColor = ReservasHotel.UI.Controles.Paleta.TextoSecundario;
            this.linkIniciarSesion.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.linkIniciarSesion.LinkColor = ReservasHotel.UI.Controles.Paleta.Primario;
            this.linkIniciarSesion.Location = new System.Drawing.Point(32, 548);
            this.linkIniciarSesion.Name = "linkIniciarSesion";
            this.linkIniciarSesion.Size = new System.Drawing.Size(376, 24);
            this.linkIniciarSesion.TabIndex = 6;
            this.linkIniciarSesion.TabStop = true;
            this.linkIniciarSesion.Text = "¿Ya tienes cuenta? Iniciar sesión";
            this.linkIniciarSesion.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.linkIniciarSesion.VisitedLinkColor = ReservasHotel.UI.Controles.Paleta.Primario;
            // 
            // separadorRegistro
            // 
            this.separadorRegistro.BackColor = ReservasHotel.UI.Controles.Paleta.Borde;
            this.separadorRegistro.Location = new System.Drawing.Point(32, 534);
            this.separadorRegistro.Name = "separadorRegistro";
            this.separadorRegistro.Size = new System.Drawing.Size(376, 1);
            this.separadorRegistro.TabIndex = 16;
            // 
            // botonCrear
            // 
            this.botonCrear.Location = new System.Drawing.Point(184, 472);
            this.botonCrear.Name = "botonCrear";
            this.botonCrear.Size = new System.Drawing.Size(224, 44);
            this.botonCrear.TabIndex = 5;
            this.botonCrear.Text = "Crear cuenta";
            // 
            // botonCancelar
            // 
            this.botonCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.botonCancelar.Estilo = ReservasHotel.UI.Controles.EstiloBoton.Secundario;
            this.botonCancelar.Location = new System.Drawing.Point(32, 472);
            this.botonCancelar.Name = "botonCancelar";
            this.botonCancelar.Size = new System.Drawing.Size(140, 44);
            this.botonCancelar.TabIndex = 4;
            this.botonCancelar.Text = "Cancelar";
            // 
            // aviso
            // 
            this.aviso.ColorRelleno = ReservasHotel.UI.Controles.Paleta.SuperficieVariante;
            this.aviso.Controls.Add(this.lblAviso);
            this.aviso.Location = new System.Drawing.Point(32, 404);
            this.aviso.Name = "aviso";
            this.aviso.Radio = 12;
            this.aviso.Size = new System.Drawing.Size(376, 52);
            this.aviso.TabIndex = 10;
            // 
            // lblAviso
            // 
            this.lblAviso.Font = ReservasHotel.UI.Controles.Tipografia.TextoPequeno;
            this.lblAviso.ForeColor = ReservasHotel.UI.Controles.Paleta.TextoSecundario;
            this.lblAviso.Location = new System.Drawing.Point(16, 0);
            this.lblAviso.Name = "lblAviso";
            this.lblAviso.Size = new System.Drawing.Size(344, 52);
            this.lblAviso.TabIndex = 0;
            this.lblAviso.Text = "El sistema asignará automáticamente el rol Cliente a esta cuenta.";
            this.lblAviso.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // campoConfirmar
            // 
            this.campoConfirmar.Location = new System.Drawing.Point(32, 352);
            this.campoConfirmar.MaxLength = 128;
            this.campoConfirmar.MostrarAlternador = false;
            this.campoConfirmar.Name = "campoConfirmar";
            this.campoConfirmar.Size = new System.Drawing.Size(376, 40);
            this.campoConfirmar.TabIndex = 3;
            // 
            // lblConfirmar
            // 
            this.lblConfirmar.Location = new System.Drawing.Point(32, 330);
            this.lblConfirmar.Name = "lblConfirmar";
            this.lblConfirmar.Obligatorio = true;
            this.lblConfirmar.Size = new System.Drawing.Size(376, 20);
            this.lblConfirmar.TabIndex = 12;
            this.lblConfirmar.Text = "Confirmar contraseña";
            // 
            // campoClave
            // 
            this.campoClave.Location = new System.Drawing.Point(32, 278);
            this.campoClave.MaxLength = 128;
            this.campoClave.MostrarAlternador = false;
            this.campoClave.Name = "campoClave";
            this.campoClave.Size = new System.Drawing.Size(376, 40);
            this.campoClave.TabIndex = 2;
            // 
            // lblClave
            // 
            this.lblClave.Location = new System.Drawing.Point(32, 256);
            this.lblClave.Name = "lblClave";
            this.lblClave.Nota = "(mínimo 6 caracteres)";
            this.lblClave.Obligatorio = true;
            this.lblClave.Size = new System.Drawing.Size(376, 20);
            this.lblClave.TabIndex = 13;
            this.lblClave.Text = "Contraseña";
            // 
            // campoCorreo
            // 
            this.campoCorreo.Location = new System.Drawing.Point(32, 204);
            this.campoCorreo.MaxLength = 120;
            this.campoCorreo.Name = "campoCorreo";
            this.campoCorreo.Size = new System.Drawing.Size(376, 40);
            this.campoCorreo.TabIndex = 1;
            // 
            // lblCorreo
            // 
            this.lblCorreo.Location = new System.Drawing.Point(32, 182);
            this.lblCorreo.Name = "lblCorreo";
            this.lblCorreo.Obligatorio = true;
            this.lblCorreo.Size = new System.Drawing.Size(376, 20);
            this.lblCorreo.TabIndex = 14;
            this.lblCorreo.Text = "Correo electrónico";
            // 
            // campoNombre
            // 
            this.campoNombre.Location = new System.Drawing.Point(32, 130);
            this.campoNombre.MaxLength = 100;
            this.campoNombre.Name = "campoNombre";
            this.campoNombre.Size = new System.Drawing.Size(376, 40);
            this.campoNombre.TabIndex = 0;
            // 
            // lblNombre
            // 
            this.lblNombre.Location = new System.Drawing.Point(32, 108);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Obligatorio = true;
            this.lblNombre.Size = new System.Drawing.Size(376, 20);
            this.lblNombre.TabIndex = 15;
            this.lblNombre.Text = "Nombre completo";
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.Font = ReservasHotel.UI.Controles.Tipografia.Texto;
            this.lblSubtitulo.ForeColor = ReservasHotel.UI.Controles.Paleta.TextoSecundario;
            this.lblSubtitulo.Location = new System.Drawing.Point(32, 70);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(376, 24);
            this.lblSubtitulo.TabIndex = 17;
            this.lblSubtitulo.Text = "Cree una cuenta nueva para reservar habitaciones.";
            this.lblSubtitulo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTitulo
            // 
            this.lblTitulo.Font = ReservasHotel.UI.Controles.Tipografia.Titulo;
            this.lblTitulo.ForeColor = ReservasHotel.UI.Controles.Paleta.Texto;
            this.lblTitulo.Location = new System.Drawing.Point(32, 30);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(376, 36);
            this.lblTitulo.TabIndex = 18;
            this.lblTitulo.Text = "Crear cuenta";
            this.lblTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // errores
            // 
            this.errores.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errores.ContainerControl = this;
            // 
            // FrmRegistro
            // 
            this.AcceptButton = this.botonCrear;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = ReservasHotel.UI.Controles.Paleta.Fondo;
            this.CancelButton = this.botonCancelar;
            this.ClientSize = new System.Drawing.Size(1100, 700);
            this.Controls.Add(this.panelAcceso);
            this.Controls.Add(this.panelMarca);
            this.DoubleBuffered = true;
            this.Font = ReservasHotel.UI.Controles.Tipografia.Texto;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmRegistro";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Claria · Crear cuenta";
            this.panelMarca.ResumeLayout(false);
            this.panelAcceso.ResumeLayout(false);
            this.tarjetaRegistro.ResumeLayout(false);
            this.aviso.ResumeLayout(false);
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
        private ReservasHotel.UI.Controles.PanelRedondeado tarjetaRegistro;
        private System.Windows.Forms.LinkLabel linkIniciarSesion;
        private System.Windows.Forms.Panel separadorRegistro;
        private ReservasHotel.UI.Controles.Boton botonCrear;
        private ReservasHotel.UI.Controles.Boton botonCancelar;
        private ReservasHotel.UI.Controles.PanelRedondeado aviso;
        private System.Windows.Forms.Label lblAviso;
        private ReservasHotel.UI.Controles.CampoContrasena campoConfirmar;
        private ReservasHotel.UI.Controles.EtiquetaCampo lblConfirmar;
        private ReservasHotel.UI.Controles.CampoContrasena campoClave;
        private ReservasHotel.UI.Controles.EtiquetaCampo lblClave;
        private ReservasHotel.UI.Controles.CampoTexto campoCorreo;
        private ReservasHotel.UI.Controles.EtiquetaCampo lblCorreo;
        private ReservasHotel.UI.Controles.CampoTexto campoNombre;
        private ReservasHotel.UI.Controles.EtiquetaCampo lblNombre;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.ErrorProvider errores;
    }
}
