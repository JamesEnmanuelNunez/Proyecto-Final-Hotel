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
            this.panelTarjeta = new ReservasHotel.UI.Controles.PanelRedondeado();
            this.botonCrear = new ReservasHotel.UI.Controles.Boton();
            this.botonCancelar = new ReservasHotel.UI.Controles.Boton();
            this.aviso = new ReservasHotel.UI.Controles.PanelRedondeado();
            this.lblAviso = new System.Windows.Forms.Label();
            this.iconoInfo = new ReservasHotel.UI.Controles.IconoInfo();
            this.campoConfirmar = new ReservasHotel.UI.Controles.CampoContrasena();
            this.lblConfirmar = new ReservasHotel.UI.Controles.EtiquetaCampo();
            this.campoClave = new ReservasHotel.UI.Controles.CampoContrasena();
            this.lblClave = new ReservasHotel.UI.Controles.EtiquetaCampo();
            this.campoCorreo = new ReservasHotel.UI.Controles.CampoTexto();
            this.lblCorreo = new ReservasHotel.UI.Controles.EtiquetaCampo();
            this.campoNombre = new ReservasHotel.UI.Controles.CampoTexto();
            this.lblNombre = new ReservasHotel.UI.Controles.EtiquetaCampo();
            this.separador = new System.Windows.Forms.Panel();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.iconoTarjeta = new ReservasHotel.UI.Controles.IconoTarjeta();
            this.linkIniciarSesion = new System.Windows.Forms.LinkLabel();
            this.errores = new System.Windows.Forms.ErrorProvider(this.components);
            this.panelTarjeta.SuspendLayout();
            this.aviso.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errores)).BeginInit();
            this.SuspendLayout();
            // 
            // panelTarjeta
            // 
            this.panelTarjeta.BackColor = ReservasHotel.UI.Controles.Paleta.GrisFondo;
            this.panelTarjeta.ColorBorde = ReservasHotel.UI.Controles.Paleta.BordeSuave;
            this.panelTarjeta.ColorRelleno = System.Drawing.Color.White;
            this.panelTarjeta.Controls.Add(this.botonCrear);
            this.panelTarjeta.Controls.Add(this.botonCancelar);
            this.panelTarjeta.Controls.Add(this.aviso);
            this.panelTarjeta.Controls.Add(this.campoConfirmar);
            this.panelTarjeta.Controls.Add(this.lblConfirmar);
            this.panelTarjeta.Controls.Add(this.campoClave);
            this.panelTarjeta.Controls.Add(this.lblClave);
            this.panelTarjeta.Controls.Add(this.campoCorreo);
            this.panelTarjeta.Controls.Add(this.lblCorreo);
            this.panelTarjeta.Controls.Add(this.campoNombre);
            this.panelTarjeta.Controls.Add(this.lblNombre);
            this.panelTarjeta.Controls.Add(this.separador);
            this.panelTarjeta.Controls.Add(this.lblSubtitulo);
            this.panelTarjeta.Controls.Add(this.lblTitulo);
            this.panelTarjeta.Controls.Add(this.iconoTarjeta);
            this.panelTarjeta.Location = new System.Drawing.Point(28, 22);
            this.panelTarjeta.Name = "panelTarjeta";
            this.panelTarjeta.Radio = 18;
            this.panelTarjeta.Size = new System.Drawing.Size(544, 578);
            this.panelTarjeta.TabIndex = 0;
            // 
            // botonCrear
            // 
            this.botonCrear.BackColor = System.Drawing.Color.White;
            this.botonCrear.Font = ReservasHotel.UI.Controles.Tipografia.BotonMediano;
            this.botonCrear.Location = new System.Drawing.Point(342, 516);
            this.botonCrear.Name = "botonCrear";
            this.botonCrear.Primario = true;
            this.botonCrear.Radio = 8;
            this.botonCrear.Size = new System.Drawing.Size(170, 42);
            this.botonCrear.TabIndex = 5;
            this.botonCrear.Text = "Crear cuenta";
            // 
            // botonCancelar
            // 
            this.botonCancelar.BackColor = System.Drawing.Color.White;
            this.botonCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.botonCancelar.Font = ReservasHotel.UI.Controles.Tipografia.BotonMediano;
            this.botonCancelar.Location = new System.Drawing.Point(212, 516);
            this.botonCancelar.Name = "botonCancelar";
            this.botonCancelar.Primario = false;
            this.botonCancelar.Radio = 8;
            this.botonCancelar.Size = new System.Drawing.Size(118, 42);
            this.botonCancelar.TabIndex = 4;
            this.botonCancelar.Text = "Cancelar";
            // 
            // aviso
            // 
            this.aviso.BackColor = System.Drawing.Color.White;
            this.aviso.ColorBorde = ReservasHotel.UI.Controles.Paleta.AzulAvisoBorde;
            this.aviso.ColorRelleno = ReservasHotel.UI.Controles.Paleta.AzulAvisoFondo;
            this.aviso.Controls.Add(this.lblAviso);
            this.aviso.Controls.Add(this.iconoInfo);
            this.aviso.Location = new System.Drawing.Point(32, 452);
            this.aviso.Name = "aviso";
            this.aviso.Radio = 8;
            this.aviso.Size = new System.Drawing.Size(480, 48);
            this.aviso.TabIndex = 10;
            // 
            // lblAviso
            // 
            this.lblAviso.BackColor = ReservasHotel.UI.Controles.Paleta.AzulAvisoFondo;
            this.lblAviso.Font = ReservasHotel.UI.Controles.Tipografia.TextoPequeno;
            this.lblAviso.ForeColor = ReservasHotel.UI.Controles.Paleta.AzulAvisoTexto;
            this.lblAviso.Location = new System.Drawing.Point(46, 0);
            this.lblAviso.Name = "lblAviso";
            this.lblAviso.Size = new System.Drawing.Size(418, 48);
            this.lblAviso.TabIndex = 0;
            this.lblAviso.Text = "El sistema asignará automáticamente el rol Cliente a esta cuenta.";
            this.lblAviso.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // iconoInfo
            // 
            this.iconoInfo.BackColor = ReservasHotel.UI.Controles.Paleta.AzulAvisoFondo;
            this.iconoInfo.Location = new System.Drawing.Point(16, 14);
            this.iconoInfo.Name = "iconoInfo";
            this.iconoInfo.Size = new System.Drawing.Size(20, 20);
            this.iconoInfo.TabIndex = 0;
            // 
            // campoConfirmar
            // 
            this.campoConfirmar.BackColor = System.Drawing.Color.White;
            this.campoConfirmar.Font = ReservasHotel.UI.Controles.Tipografia.Entrada;
            this.campoConfirmar.Location = new System.Drawing.Point(32, 400);
            this.campoConfirmar.MaxLength = 128;
            this.campoConfirmar.MostrarAlternador = false;
            this.campoConfirmar.Name = "campoConfirmar";
            this.campoConfirmar.Size = new System.Drawing.Size(480, 38);
            this.campoConfirmar.TabIndex = 3;
            // 
            // lblConfirmar
            // 
            this.lblConfirmar.BackColor = System.Drawing.Color.White;
            this.lblConfirmar.Font = ReservasHotel.UI.Controles.Tipografia.Etiqueta;
            this.lblConfirmar.ForeColor = ReservasHotel.UI.Controles.Paleta.TextoEtiqueta;
            this.lblConfirmar.Location = new System.Drawing.Point(32, 380);
            this.lblConfirmar.Name = "lblConfirmar";
            this.lblConfirmar.Obligatorio = true;
            this.lblConfirmar.Size = new System.Drawing.Size(480, 18);
            this.lblConfirmar.TabIndex = 12;
            this.lblConfirmar.Text = "Confirmar contraseña";
            // 
            // campoClave
            // 
            this.campoClave.BackColor = System.Drawing.Color.White;
            this.campoClave.Font = ReservasHotel.UI.Controles.Tipografia.Entrada;
            this.campoClave.Location = new System.Drawing.Point(32, 332);
            this.campoClave.MaxLength = 128;
            this.campoClave.MostrarAlternador = false;
            this.campoClave.Name = "campoClave";
            this.campoClave.Size = new System.Drawing.Size(480, 38);
            this.campoClave.TabIndex = 2;
            // 
            // lblClave
            // 
            this.lblClave.BackColor = System.Drawing.Color.White;
            this.lblClave.Font = ReservasHotel.UI.Controles.Tipografia.Etiqueta;
            this.lblClave.ForeColor = ReservasHotel.UI.Controles.Paleta.TextoEtiqueta;
            this.lblClave.Location = new System.Drawing.Point(32, 312);
            this.lblClave.Name = "lblClave";
            this.lblClave.Nota = "(mínimo 6 caracteres)";
            this.lblClave.Obligatorio = true;
            this.lblClave.Size = new System.Drawing.Size(480, 18);
            this.lblClave.TabIndex = 13;
            this.lblClave.Text = "Contraseña";
            // 
            // campoCorreo
            // 
            this.campoCorreo.BackColor = System.Drawing.Color.White;
            this.campoCorreo.Font = ReservasHotel.UI.Controles.Tipografia.Entrada;
            this.campoCorreo.Location = new System.Drawing.Point(32, 264);
            this.campoCorreo.MaxLength = 120;
            this.campoCorreo.Name = "campoCorreo";
            this.campoCorreo.Size = new System.Drawing.Size(480, 38);
            this.campoCorreo.TabIndex = 1;
            // 
            // lblCorreo
            // 
            this.lblCorreo.BackColor = System.Drawing.Color.White;
            this.lblCorreo.Font = ReservasHotel.UI.Controles.Tipografia.Etiqueta;
            this.lblCorreo.ForeColor = ReservasHotel.UI.Controles.Paleta.TextoEtiqueta;
            this.lblCorreo.Location = new System.Drawing.Point(32, 244);
            this.lblCorreo.Name = "lblCorreo";
            this.lblCorreo.Obligatorio = true;
            this.lblCorreo.Size = new System.Drawing.Size(480, 18);
            this.lblCorreo.TabIndex = 14;
            this.lblCorreo.Text = "Correo electrónico";
            // 
            // campoNombre
            // 
            this.campoNombre.BackColor = System.Drawing.Color.White;
            this.campoNombre.Font = ReservasHotel.UI.Controles.Tipografia.Entrada;
            this.campoNombre.Location = new System.Drawing.Point(32, 196);
            this.campoNombre.MaxLength = 100;
            this.campoNombre.Name = "campoNombre";
            this.campoNombre.Size = new System.Drawing.Size(480, 38);
            this.campoNombre.TabIndex = 0;
            // 
            // lblNombre
            // 
            this.lblNombre.BackColor = System.Drawing.Color.White;
            this.lblNombre.Font = ReservasHotel.UI.Controles.Tipografia.Etiqueta;
            this.lblNombre.ForeColor = ReservasHotel.UI.Controles.Paleta.TextoEtiqueta;
            this.lblNombre.Location = new System.Drawing.Point(32, 176);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Obligatorio = true;
            this.lblNombre.Size = new System.Drawing.Size(480, 18);
            this.lblNombre.TabIndex = 15;
            this.lblNombre.Text = "Nombre completo";
            // 
            // separador
            // 
            this.separador.BackColor = ReservasHotel.UI.Controles.Paleta.BordeSuave;
            this.separador.Location = new System.Drawing.Point(32, 158);
            this.separador.Name = "separador";
            this.separador.Size = new System.Drawing.Size(480, 1);
            this.separador.TabIndex = 16;
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.BackColor = System.Drawing.Color.White;
            this.lblSubtitulo.Font = ReservasHotel.UI.Controles.Tipografia.Subtitulo;
            this.lblSubtitulo.ForeColor = ReservasHotel.UI.Controles.Paleta.TextoSecundario;
            this.lblSubtitulo.Location = new System.Drawing.Point(32, 124);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(480, 20);
            this.lblSubtitulo.TabIndex = 17;
            this.lblSubtitulo.Text = "Cree una cuenta nueva para reservar habitaciones";
            this.lblSubtitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTitulo
            // 
            this.lblTitulo.BackColor = System.Drawing.Color.White;
            this.lblTitulo.Font = ReservasHotel.UI.Controles.Tipografia.Titulo;
            this.lblTitulo.ForeColor = ReservasHotel.UI.Controles.Paleta.TextoTitulo;
            this.lblTitulo.Location = new System.Drawing.Point(32, 92);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(480, 30);
            this.lblTitulo.TabIndex = 18;
            this.lblTitulo.Text = "Registro de Cliente";
            this.lblTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // iconoTarjeta
            // 
            this.iconoTarjeta.BackColor = System.Drawing.Color.White;
            this.iconoTarjeta.Location = new System.Drawing.Point(244, 26);
            this.iconoTarjeta.Name = "iconoTarjeta";
            this.iconoTarjeta.Size = new System.Drawing.Size(56, 56);
            this.iconoTarjeta.TabIndex = 0;
            // 
            // linkIniciarSesion
            // 
            this.linkIniciarSesion.ActiveLinkColor = ReservasHotel.UI.Controles.Paleta.AzulEnlaceActivo;
            this.linkIniciarSesion.BackColor = ReservasHotel.UI.Controles.Paleta.GrisFondo;
            this.linkIniciarSesion.Font = ReservasHotel.UI.Controles.Tipografia.Texto;
            this.linkIniciarSesion.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.linkIniciarSesion.LinkColor = ReservasHotel.UI.Controles.Paleta.AzulEnlace;
            this.linkIniciarSesion.Location = new System.Drawing.Point(28, 612);
            this.linkIniciarSesion.Name = "linkIniciarSesion";
            this.linkIniciarSesion.Size = new System.Drawing.Size(544, 24);
            this.linkIniciarSesion.TabIndex = 6;
            this.linkIniciarSesion.TabStop = true;
            this.linkIniciarSesion.Text = "¿Ya tienes cuenta? Iniciar sesión";
            this.linkIniciarSesion.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.linkIniciarSesion.VisitedLinkColor = ReservasHotel.UI.Controles.Paleta.AzulEnlace;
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
            this.BackColor = ReservasHotel.UI.Controles.Paleta.GrisFondo;
            this.CancelButton = this.botonCancelar;
            this.ClientSize = new System.Drawing.Size(600, 660);
            this.Controls.Add(this.linkIniciarSesion);
            this.Controls.Add(this.panelTarjeta);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular,
                System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmRegistro";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "FrmRegistro - Registrar Cliente";
            this.panelTarjeta.ResumeLayout(false);
            this.aviso.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.errores)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private ReservasHotel.UI.Controles.PanelRedondeado panelTarjeta;
        private ReservasHotel.UI.Controles.Boton botonCrear;
        private ReservasHotel.UI.Controles.Boton botonCancelar;
        private ReservasHotel.UI.Controles.PanelRedondeado aviso;
        private System.Windows.Forms.Label lblAviso;
        private ReservasHotel.UI.Controles.IconoInfo iconoInfo;
        private ReservasHotel.UI.Controles.CampoContrasena campoConfirmar;
        private ReservasHotel.UI.Controles.EtiquetaCampo lblConfirmar;
        private ReservasHotel.UI.Controles.CampoContrasena campoClave;
        private ReservasHotel.UI.Controles.EtiquetaCampo lblClave;
        private ReservasHotel.UI.Controles.CampoTexto campoCorreo;
        private ReservasHotel.UI.Controles.EtiquetaCampo lblCorreo;
        private ReservasHotel.UI.Controles.CampoTexto campoNombre;
        private ReservasHotel.UI.Controles.EtiquetaCampo lblNombre;
        private System.Windows.Forms.Panel separador;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Label lblTitulo;
        private ReservasHotel.UI.Controles.IconoTarjeta iconoTarjeta;
        private System.Windows.Forms.LinkLabel linkIniciarSesion;
        private System.Windows.Forms.ErrorProvider errores;
    }
}
