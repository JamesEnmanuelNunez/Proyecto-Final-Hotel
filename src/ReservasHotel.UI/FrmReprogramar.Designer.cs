namespace ReservasHotel.UI
{
    partial class FrmReprogramar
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
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblDetalle = new System.Windows.Forms.Label();
            this.lblNota = new System.Windows.Forms.Label();
            this.lblFecha = new ReservasHotel.UI.Controles.EtiquetaCampo();
            this.dtpFecha = new System.Windows.Forms.DateTimePicker();
            this.lblHora = new ReservasHotel.UI.Controles.EtiquetaCampo();
            this.dtpHora = new System.Windows.Forms.DateTimePicker();
            this.botonGuardar = new ReservasHotel.UI.Controles.Boton();
            this.botonCancelar = new ReservasHotel.UI.Controles.Boton();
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
            this.lblTitulo.Text = "Reprogramar reserva";
            //
            // lblDetalle
            //
            this.lblDetalle.Font = ReservasHotel.UI.Controles.Tipografia.Texto;
            this.lblDetalle.ForeColor = ReservasHotel.UI.Controles.Paleta.TextoEtiqueta;
            this.lblDetalle.Location = new System.Drawing.Point(28, 64);
            this.lblDetalle.Name = "lblDetalle";
            this.lblDetalle.Size = new System.Drawing.Size(384, 44);
            this.lblDetalle.TabIndex = 1;
            //
            // lblNota
            //
            this.lblNota.Font = ReservasHotel.UI.Controles.Tipografia.TextoPequeno;
            this.lblNota.ForeColor = ReservasHotel.UI.Controles.Paleta.TextoSecundario;
            this.lblNota.Location = new System.Drawing.Point(28, 112);
            this.lblNota.Name = "lblNota";
            this.lblNota.Size = new System.Drawing.Size(384, 38);
            this.lblNota.TabIndex = 2;
            //
            // lblFecha
            //
            this.lblFecha.Location = new System.Drawing.Point(28, 162);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Obligatorio = true;
            this.lblFecha.Size = new System.Drawing.Size(190, 18);
            this.lblFecha.TabIndex = 3;
            this.lblFecha.Text = "Nueva fecha de entrada";
            //
            // dtpFecha
            //
            this.dtpFecha.Font = ReservasHotel.UI.Controles.Tipografia.Texto;
            this.dtpFecha.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFecha.Location = new System.Drawing.Point(28, 184);
            this.dtpFecha.Name = "dtpFecha";
            this.dtpFecha.Size = new System.Drawing.Size(180, 25);
            this.dtpFecha.TabIndex = 4;
            //
            // lblHora
            //
            this.lblHora.Location = new System.Drawing.Point(230, 162);
            this.lblHora.Name = "lblHora";
            this.lblHora.Obligatorio = true;
            this.lblHora.Size = new System.Drawing.Size(100, 18);
            this.lblHora.TabIndex = 5;
            this.lblHora.Text = "Hora";
            //
            // dtpHora
            //
            this.dtpHora.CustomFormat = "HH:mm";
            this.dtpHora.Font = ReservasHotel.UI.Controles.Tipografia.Texto;
            this.dtpHora.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpHora.Location = new System.Drawing.Point(230, 184);
            this.dtpHora.Name = "dtpHora";
            this.dtpHora.ShowUpDown = true;
            this.dtpHora.Size = new System.Drawing.Size(100, 25);
            this.dtpHora.TabIndex = 6;
            //
            // botonGuardar
            //
            this.botonGuardar.BackColor = System.Drawing.Color.White;
            this.botonGuardar.Font = ReservasHotel.UI.Controles.Tipografia.BotonMediano;
            this.botonGuardar.Location = new System.Drawing.Point(28, 246);
            this.botonGuardar.Name = "botonGuardar";
            this.botonGuardar.Size = new System.Drawing.Size(190, 44);
            this.botonGuardar.TabIndex = 7;
            this.botonGuardar.Text = "Guardar cambio";
            //
            // botonCancelar
            //
            this.botonCancelar.BackColor = System.Drawing.Color.White;
            this.botonCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.botonCancelar.Font = ReservasHotel.UI.Controles.Tipografia.BotonMediano;
            this.botonCancelar.Location = new System.Drawing.Point(230, 246);
            this.botonCancelar.Name = "botonCancelar";
            this.botonCancelar.Primario = false;
            this.botonCancelar.Size = new System.Drawing.Size(182, 44);
            this.botonCancelar.TabIndex = 8;
            this.botonCancelar.Text = "Cancelar";
            //
            // FrmReprogramar
            //
            this.AcceptButton = this.botonGuardar;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.botonCancelar;
            this.ClientSize = new System.Drawing.Size(440, 318);
            this.Controls.Add(this.botonCancelar);
            this.Controls.Add(this.botonGuardar);
            this.Controls.Add(this.dtpHora);
            this.Controls.Add(this.lblHora);
            this.Controls.Add(this.dtpFecha);
            this.Controls.Add(this.lblFecha);
            this.Controls.Add(this.lblNota);
            this.Controls.Add(this.lblDetalle);
            this.Controls.Add(this.lblTitulo);
            this.Font = ReservasHotel.UI.Controles.Tipografia.Texto;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmReprogramar";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Reprogramar reserva";
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblDetalle;
        private System.Windows.Forms.Label lblNota;
        private ReservasHotel.UI.Controles.EtiquetaCampo lblFecha;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private ReservasHotel.UI.Controles.EtiquetaCampo lblHora;
        private System.Windows.Forms.DateTimePicker dtpHora;
        private ReservasHotel.UI.Controles.Boton botonGuardar;
        private ReservasHotel.UI.Controles.Boton botonCancelar;
    }
}
