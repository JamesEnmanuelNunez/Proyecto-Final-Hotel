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
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblUsuario = new System.Windows.Forms.Label();
            this.lblClave = new ReservasHotel.UI.Controles.EtiquetaCampo();
            this.campoClave = new ReservasHotel.UI.Controles.CampoContrasena();
            this.botonGuardar = new ReservasHotel.UI.Controles.Boton();
            this.botonCancelar = new ReservasHotel.UI.Controles.Boton();
            this.errores = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.errores)).BeginInit();
            this.SuspendLayout();
            //
            // lblTitulo
            //
            this.lblTitulo.Font = ReservasHotel.UI.Controles.Tipografia.Titulo;
            this.lblTitulo.ForeColor = ReservasHotel.UI.Controles.Paleta.TextoTitulo;
            this.lblTitulo.Location = new System.Drawing.Point(28, 22);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(384, 34);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Restablecer contraseña";
            //
            // lblUsuario
            //
            this.lblUsuario.Font = ReservasHotel.UI.Controles.Tipografia.Texto;
            this.lblUsuario.ForeColor = ReservasHotel.UI.Controles.Paleta.TextoSecundario;
            this.lblUsuario.Location = new System.Drawing.Point(28, 62);
            this.lblUsuario.Name = "lblUsuario";
            this.lblUsuario.Size = new System.Drawing.Size(384, 40);
            this.lblUsuario.TabIndex = 1;
            //
            // lblClave
            //
            this.lblClave.Location = new System.Drawing.Point(28, 112);
            this.lblClave.Name = "lblClave";
            this.lblClave.Nota = "(mínimo 6 caracteres)";
            this.lblClave.Obligatorio = true;
            this.lblClave.Size = new System.Drawing.Size(384, 18);
            this.lblClave.TabIndex = 2;
            this.lblClave.Text = "Nueva contraseña";
            //
            // campoClave
            //
            this.campoClave.Location = new System.Drawing.Point(28, 134);
            this.campoClave.MaxLength = 128;
            this.campoClave.Name = "campoClave";
            this.campoClave.Size = new System.Drawing.Size(384, 38);
            this.campoClave.TabIndex = 3;
            //
            // botonGuardar
            //
            this.botonGuardar.BackColor = System.Drawing.Color.White;
            this.botonGuardar.Font = ReservasHotel.UI.Controles.Tipografia.BotonMediano;
            this.botonGuardar.Location = new System.Drawing.Point(28, 198);
            this.botonGuardar.Name = "botonGuardar";
            this.botonGuardar.Size = new System.Drawing.Size(190, 44);
            this.botonGuardar.TabIndex = 4;
            this.botonGuardar.Text = "Guardar";
            //
            // botonCancelar
            //
            this.botonCancelar.BackColor = System.Drawing.Color.White;
            this.botonCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.botonCancelar.Font = ReservasHotel.UI.Controles.Tipografia.BotonMediano;
            this.botonCancelar.Location = new System.Drawing.Point(230, 198);
            this.botonCancelar.Name = "botonCancelar";
            this.botonCancelar.Primario = false;
            this.botonCancelar.Size = new System.Drawing.Size(182, 44);
            this.botonCancelar.TabIndex = 5;
            this.botonCancelar.Text = "Cancelar";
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
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.botonCancelar;
            this.ClientSize = new System.Drawing.Size(440, 266);
            this.Controls.Add(this.botonCancelar);
            this.Controls.Add(this.botonGuardar);
            this.Controls.Add(this.campoClave);
            this.Controls.Add(this.lblClave);
            this.Controls.Add(this.lblUsuario);
            this.Controls.Add(this.lblTitulo);
            this.Font = ReservasHotel.UI.Controles.Tipografia.Texto;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmClaveNueva";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Restablecer contraseña";
            ((System.ComponentModel.ISupportInitialize)(this.errores)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblUsuario;
        private ReservasHotel.UI.Controles.EtiquetaCampo lblClave;
        private ReservasHotel.UI.Controles.CampoContrasena campoClave;
        private ReservasHotel.UI.Controles.Boton botonGuardar;
        private ReservasHotel.UI.Controles.Boton botonCancelar;
        private System.Windows.Forms.ErrorProvider errores;
    }
}
