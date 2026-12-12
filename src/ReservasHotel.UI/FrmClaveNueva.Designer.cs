namespace ReservasHotel.UI
{
    partial class FrmClaveNueva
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
            this.tarjeta = new ReservasHotel.UI.Controles.PanelRedondeado();
            this.botonGuardar = new ReservasHotel.UI.Controles.Boton();
            this.botonCancelar = new ReservasHotel.UI.Controles.Boton();
            this.campoClave = new ReservasHotel.UI.Controles.CampoContrasena();
            this.lblClave = new ReservasHotel.UI.Controles.EtiquetaCampo();
            this.lblUsuario = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.errores = new System.Windows.Forms.ErrorProvider(this.components);
            this.tarjeta.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errores)).BeginInit();
            this.SuspendLayout();
            //
            // tarjeta
            //
            this.tarjeta.Location = new System.Drawing.Point(24, 24);
            this.tarjeta.Name = "tarjeta";
            this.tarjeta.Size = new System.Drawing.Size(432, 260);
            this.tarjeta.TabIndex = 0;
            this.tarjeta.Controls.Add(this.botonGuardar);
            this.tarjeta.Controls.Add(this.botonCancelar);
            this.tarjeta.Controls.Add(this.campoClave);
            this.tarjeta.Controls.Add(this.lblClave);
            this.tarjeta.Controls.Add(this.lblUsuario);
            this.tarjeta.Controls.Add(this.lblTitulo);
            //
            // botonGuardar
            //
            this.botonGuardar.Name = "botonGuardar";
            this.botonGuardar.Location = new System.Drawing.Point(280, 196);
            this.botonGuardar.Size = new System.Drawing.Size(128, 40);
            this.botonGuardar.TabIndex = 4;
            this.botonGuardar.Text = "Guardar";
            //
            // botonCancelar
            //
            this.botonCancelar.Estilo = ReservasHotel.UI.Controles.EstiloBoton.Secundario;
            this.botonCancelar.Name = "botonCancelar";
            this.botonCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.botonCancelar.Location = new System.Drawing.Point(160, 196);
            this.botonCancelar.Size = new System.Drawing.Size(108, 40);
            this.botonCancelar.TabIndex = 5;
            this.botonCancelar.Text = "Cancelar";
            //
            // campoClave
            //
            this.campoClave.Location = new System.Drawing.Point(24, 134);
            this.campoClave.MaxLength = 128;
            this.campoClave.Name = "campoClave";
            this.campoClave.Size = new System.Drawing.Size(384, 40);
            this.campoClave.TabIndex = 3;
            //
            // lblClave
            //
            this.lblClave.Location = new System.Drawing.Point(24, 112);
            this.lblClave.Name = "lblClave";
            this.lblClave.Nota = "(mínimo 6 caracteres)";
            this.lblClave.Obligatorio = true;
            this.lblClave.Size = new System.Drawing.Size(384, 20);
            this.lblClave.TabIndex = 2;
            this.lblClave.Text = "Nueva contraseña";
            //
            // lblUsuario
            //
            this.lblUsuario.Font = ReservasHotel.UI.Controles.Tipografia.Texto;
            this.lblUsuario.ForeColor = ReservasHotel.UI.Controles.Paleta.TextoSecundario;
            this.lblUsuario.Location = new System.Drawing.Point(24, 58);
            this.lblUsuario.Name = "lblUsuario";
            this.lblUsuario.Size = new System.Drawing.Size(384, 44);
            this.lblUsuario.TabIndex = 1;
            //
            // lblTitulo
            //
            this.lblTitulo.Font = ReservasHotel.UI.Controles.Tipografia.Subtitulo;
            this.lblTitulo.ForeColor = ReservasHotel.UI.Controles.Paleta.Texto;
            this.lblTitulo.Location = new System.Drawing.Point(24, 20);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(384, 32);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Restablecer contraseña";
            this.lblTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // errores
            //
            this.errores.ContainerControl = this;
            //
            // FrmClaveNueva
            //
            this.AcceptButton = this.botonGuardar;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = ReservasHotel.UI.Controles.Paleta.Fondo;
            this.CancelButton = this.botonCancelar;
            this.ClientSize = new System.Drawing.Size(480, 308);
            this.Font = ReservasHotel.UI.Controles.Tipografia.Texto;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmClaveNueva";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Restablecer contraseña";
            this.Controls.Add(this.tarjeta);
            this.tarjeta.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.errores)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private ReservasHotel.UI.Controles.PanelRedondeado tarjeta;
        private ReservasHotel.UI.Controles.Boton botonGuardar;
        private ReservasHotel.UI.Controles.Boton botonCancelar;
        private ReservasHotel.UI.Controles.CampoContrasena campoClave;
        private ReservasHotel.UI.Controles.EtiquetaCampo lblClave;
        private System.Windows.Forms.Label lblUsuario;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.ErrorProvider errores;
    }
}
