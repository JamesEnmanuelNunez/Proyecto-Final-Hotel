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
            this.tarjeta = new ReservasHotel.UI.Controles.PanelRedondeado();
            this.botonGuardar = new ReservasHotel.UI.Controles.Boton();
            this.botonCancelar = new ReservasHotel.UI.Controles.Boton();
            this.marcoHora = new ReservasHotel.UI.Controles.MarcoEntrada();
            this.dtpHora = new System.Windows.Forms.DateTimePicker();
            this.lblHora = new ReservasHotel.UI.Controles.EtiquetaCampo();
            this.marcoFecha = new ReservasHotel.UI.Controles.MarcoEntrada();
            this.dtpFecha = new System.Windows.Forms.DateTimePicker();
            this.lblFecha = new ReservasHotel.UI.Controles.EtiquetaCampo();
            this.lblNota = new System.Windows.Forms.Label();
            this.lblDetalle = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.tarjeta.SuspendLayout();
            this.marcoHora.SuspendLayout();
            this.marcoFecha.SuspendLayout();
            this.SuspendLayout();
            //
            // tarjeta
            //
            this.tarjeta.Location = new System.Drawing.Point(24, 24);
            this.tarjeta.Name = "tarjeta";
            this.tarjeta.Size = new System.Drawing.Size(432, 304);
            this.tarjeta.TabIndex = 0;
            this.tarjeta.Controls.Add(this.botonGuardar);
            this.tarjeta.Controls.Add(this.botonCancelar);
            this.tarjeta.Controls.Add(this.marcoHora);
            this.tarjeta.Controls.Add(this.lblHora);
            this.tarjeta.Controls.Add(this.marcoFecha);
            this.tarjeta.Controls.Add(this.lblFecha);
            this.tarjeta.Controls.Add(this.lblNota);
            this.tarjeta.Controls.Add(this.lblDetalle);
            this.tarjeta.Controls.Add(this.lblTitulo);
            //
            // botonGuardar
            //
            this.botonGuardar.Name = "botonGuardar";
            this.botonGuardar.Location = new System.Drawing.Point(280, 240);
            this.botonGuardar.Size = new System.Drawing.Size(128, 40);
            this.botonGuardar.TabIndex = 7;
            this.botonGuardar.Text = "Guardar cambio";
            //
            // botonCancelar
            //
            this.botonCancelar.Estilo = ReservasHotel.UI.Controles.EstiloBoton.Secundario;
            this.botonCancelar.Name = "botonCancelar";
            this.botonCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.botonCancelar.Location = new System.Drawing.Point(160, 240);
            this.botonCancelar.Size = new System.Drawing.Size(108, 40);
            this.botonCancelar.TabIndex = 8;
            this.botonCancelar.Text = "Cancelar";
            //
            // marcoHora
            //
            this.marcoHora.Location = new System.Drawing.Point(268, 174);
            this.marcoHora.Name = "marcoHora";
            this.marcoHora.Size = new System.Drawing.Size(140, 40);
            this.marcoHora.TabIndex = 6;
            this.marcoHora.Controls.Add(this.dtpHora);
            //
            // dtpHora
            //
            this.dtpHora.Font = ReservasHotel.UI.Controles.Tipografia.Entrada;
            this.dtpHora.Location = new System.Drawing.Point(10, 8);
            this.dtpHora.Name = "dtpHora";
            this.dtpHora.Size = new System.Drawing.Size(120, 25);
            this.dtpHora.TabIndex = 0;
            this.dtpHora.CustomFormat = "HH:mm";
            this.dtpHora.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpHora.ShowUpDown = true;
            //
            // lblHora
            //
            this.lblHora.Location = new System.Drawing.Point(268, 152);
            this.lblHora.Name = "lblHora";
            this.lblHora.Obligatorio = true;
            this.lblHora.Size = new System.Drawing.Size(140, 20);
            this.lblHora.TabIndex = 5;
            this.lblHora.Text = "Hora";
            //
            // marcoFecha
            //
            this.marcoFecha.Location = new System.Drawing.Point(24, 174);
            this.marcoFecha.Name = "marcoFecha";
            this.marcoFecha.Size = new System.Drawing.Size(220, 40);
            this.marcoFecha.TabIndex = 4;
            this.marcoFecha.Controls.Add(this.dtpFecha);
            //
            // dtpFecha
            //
            this.dtpFecha.Font = ReservasHotel.UI.Controles.Tipografia.Entrada;
            this.dtpFecha.Location = new System.Drawing.Point(10, 8);
            this.dtpFecha.Name = "dtpFecha";
            this.dtpFecha.Size = new System.Drawing.Size(200, 25);
            this.dtpFecha.TabIndex = 0;
            this.dtpFecha.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            //
            // lblFecha
            //
            this.lblFecha.Location = new System.Drawing.Point(24, 152);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Obligatorio = true;
            this.lblFecha.Size = new System.Drawing.Size(220, 20);
            this.lblFecha.TabIndex = 3;
            this.lblFecha.Text = "Nueva fecha de entrada";
            //
            // lblNota
            //
            this.lblNota.Font = ReservasHotel.UI.Controles.Tipografia.TextoPequeno;
            this.lblNota.ForeColor = ReservasHotel.UI.Controles.Paleta.TextoSecundario;
            this.lblNota.Location = new System.Drawing.Point(24, 106);
            this.lblNota.Name = "lblNota";
            this.lblNota.Size = new System.Drawing.Size(384, 36);
            this.lblNota.TabIndex = 2;
            //
            // lblDetalle
            //
            this.lblDetalle.Font = ReservasHotel.UI.Controles.Tipografia.Texto;
            this.lblDetalle.ForeColor = ReservasHotel.UI.Controles.Paleta.Texto;
            this.lblDetalle.Location = new System.Drawing.Point(24, 58);
            this.lblDetalle.Name = "lblDetalle";
            this.lblDetalle.Size = new System.Drawing.Size(384, 44);
            this.lblDetalle.TabIndex = 1;
            //
            // lblTitulo
            //
            this.lblTitulo.Font = ReservasHotel.UI.Controles.Tipografia.Subtitulo;
            this.lblTitulo.ForeColor = ReservasHotel.UI.Controles.Paleta.Texto;
            this.lblTitulo.Location = new System.Drawing.Point(24, 20);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(384, 32);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Reprogramar reserva";
            this.lblTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // FrmReprogramar
            //
            this.AcceptButton = this.botonGuardar;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = ReservasHotel.UI.Controles.Paleta.Fondo;
            this.CancelButton = this.botonCancelar;
            this.ClientSize = new System.Drawing.Size(480, 352);
            this.Font = ReservasHotel.UI.Controles.Tipografia.Texto;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmReprogramar";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Reprogramar reserva";
            this.Controls.Add(this.tarjeta);
            this.tarjeta.ResumeLayout(false);
            this.marcoHora.ResumeLayout(false);
            this.marcoFecha.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private ReservasHotel.UI.Controles.PanelRedondeado tarjeta;
        private ReservasHotel.UI.Controles.Boton botonGuardar;
        private ReservasHotel.UI.Controles.Boton botonCancelar;
        private ReservasHotel.UI.Controles.MarcoEntrada marcoHora;
        private System.Windows.Forms.DateTimePicker dtpHora;
        private ReservasHotel.UI.Controles.EtiquetaCampo lblHora;
        private ReservasHotel.UI.Controles.MarcoEntrada marcoFecha;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private ReservasHotel.UI.Controles.EtiquetaCampo lblFecha;
        private System.Windows.Forms.Label lblNota;
        private System.Windows.Forms.Label lblDetalle;
        private System.Windows.Forms.Label lblTitulo;
    }
}
