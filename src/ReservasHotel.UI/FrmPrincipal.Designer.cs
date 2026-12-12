namespace ReservasHotel.UI
{
    partial class FrmPrincipal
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
            this.panelLateral = new System.Windows.Forms.Panel();
            this.panelPie = new System.Windows.Forms.Panel();
            this.botonSalir = new ReservasHotel.UI.Controles.BotonNavegacion();
            this.insigniaRol = new ReservasHotel.UI.Controles.InsigniaRol();
            this.lblUsuario = new System.Windows.Forms.Label();
            this.lineaPie = new System.Windows.Forms.Panel();
            this.flujoNavegacion = new System.Windows.Forms.FlowLayoutPanel();
            this.navInicio = new ReservasHotel.UI.Controles.BotonNavegacion();
            this.navReservas = new ReservasHotel.UI.Controles.BotonNavegacion();
            this.navHabitaciones = new ReservasHotel.UI.Controles.BotonNavegacion();
            this.navUsuarios = new ReservasHotel.UI.Controles.BotonNavegacion();
            this.navReportes = new ReservasHotel.UI.Controles.BotonNavegacion();
            this.lblSubtituloMarca = new System.Windows.Forms.Label();
            this.lblNombreMarca = new System.Windows.Forms.Label();
            this.logoMarca = new ReservasHotel.UI.Controles.LogoClaria();
            this.lineaLateral = new System.Windows.Forms.Panel();
            this.panelContenido = new System.Windows.Forms.Panel();
            this.panelLateral.SuspendLayout();
            this.panelPie.SuspendLayout();
            this.flujoNavegacion.SuspendLayout();
            this.SuspendLayout();
            //
            // panelLateral
            //
            this.panelLateral.BackColor = ReservasHotel.UI.Controles.Paleta.Superficie;
            this.panelLateral.Controls.Add(this.panelPie);
            this.panelLateral.Controls.Add(this.flujoNavegacion);
            this.panelLateral.Controls.Add(this.lblSubtituloMarca);
            this.panelLateral.Controls.Add(this.lblNombreMarca);
            this.panelLateral.Controls.Add(this.logoMarca);
            this.panelLateral.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelLateral.Location = new System.Drawing.Point(0, 0);
            this.panelLateral.Name = "panelLateral";
            this.panelLateral.Padding = new System.Windows.Forms.Padding(16);
            this.panelLateral.Size = new System.Drawing.Size(232, 760);
            this.panelLateral.TabIndex = 0;
            //
            // panelPie
            //
            this.panelPie.Controls.Add(this.botonSalir);
            this.panelPie.Controls.Add(this.insigniaRol);
            this.panelPie.Controls.Add(this.lblUsuario);
            this.panelPie.Controls.Add(this.lineaPie);
            this.panelPie.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelPie.Location = new System.Drawing.Point(16, 622);
            this.panelPie.Name = "panelPie";
            this.panelPie.Size = new System.Drawing.Size(200, 122);
            this.panelPie.TabIndex = 1;
            //
            // botonSalir
            //
            this.botonSalir.Icono = ReservasHotel.UI.Controles.Icono.Salir;
            this.botonSalir.Location = new System.Drawing.Point(0, 76);
            this.botonSalir.Name = "botonSalir";
            this.botonSalir.Size = new System.Drawing.Size(200, 40);
            this.botonSalir.TabIndex = 2;
            this.botonSalir.Text = "Cerrar sesión";
            //
            // insigniaRol
            //
            this.insigniaRol.Location = new System.Drawing.Point(8, 44);
            this.insigniaRol.Name = "insigniaRol";
            this.insigniaRol.Size = new System.Drawing.Size(184, 20);
            this.insigniaRol.TabIndex = 1;
            //
            // lblUsuario
            //
            this.lblUsuario.AutoEllipsis = true;
            this.lblUsuario.Font = ReservasHotel.UI.Controles.Tipografia.Etiqueta;
            this.lblUsuario.ForeColor = ReservasHotel.UI.Controles.Paleta.Texto;
            this.lblUsuario.Location = new System.Drawing.Point(8, 18);
            this.lblUsuario.Name = "lblUsuario";
            this.lblUsuario.Size = new System.Drawing.Size(184, 22);
            this.lblUsuario.TabIndex = 0;
            this.lblUsuario.Text = "Usuario";
            this.lblUsuario.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lineaPie
            //
            this.lineaPie.BackColor = ReservasHotel.UI.Controles.Paleta.Borde;
            this.lineaPie.Dock = System.Windows.Forms.DockStyle.Top;
            this.lineaPie.Location = new System.Drawing.Point(0, 0);
            this.lineaPie.Name = "lineaPie";
            this.lineaPie.Size = new System.Drawing.Size(200, 1);
            this.lineaPie.TabIndex = 3;
            //
            // flujoNavegacion
            //
            this.flujoNavegacion.Controls.Add(this.navInicio);
            this.flujoNavegacion.Controls.Add(this.navReservas);
            this.flujoNavegacion.Controls.Add(this.navHabitaciones);
            this.flujoNavegacion.Controls.Add(this.navUsuarios);
            this.flujoNavegacion.Controls.Add(this.navReportes);
            this.flujoNavegacion.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flujoNavegacion.Location = new System.Drawing.Point(16, 88);
            this.flujoNavegacion.Name = "flujoNavegacion";
            this.flujoNavegacion.Size = new System.Drawing.Size(200, 220);
            this.flujoNavegacion.TabIndex = 2;
            this.flujoNavegacion.WrapContents = false;
            //
            // navInicio
            //
            this.navInicio.Icono = ReservasHotel.UI.Controles.Icono.Inicio;
            this.navInicio.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.navInicio.Name = "navInicio";
            this.navInicio.Size = new System.Drawing.Size(200, 40);
            this.navInicio.TabIndex = 0;
            this.navInicio.Text = "Inicio";
            //
            // navReservas
            //
            this.navReservas.Icono = ReservasHotel.UI.Controles.Icono.Reservas;
            this.navReservas.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.navReservas.Name = "navReservas";
            this.navReservas.Size = new System.Drawing.Size(200, 40);
            this.navReservas.TabIndex = 1;
            this.navReservas.Text = "Reservas";
            //
            // navHabitaciones
            //
            this.navHabitaciones.Icono = ReservasHotel.UI.Controles.Icono.Habitaciones;
            this.navHabitaciones.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.navHabitaciones.Name = "navHabitaciones";
            this.navHabitaciones.Size = new System.Drawing.Size(200, 40);
            this.navHabitaciones.TabIndex = 2;
            this.navHabitaciones.Text = "Habitaciones";
            //
            // navUsuarios
            //
            this.navUsuarios.Icono = ReservasHotel.UI.Controles.Icono.Usuarios;
            this.navUsuarios.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.navUsuarios.Name = "navUsuarios";
            this.navUsuarios.Size = new System.Drawing.Size(200, 40);
            this.navUsuarios.TabIndex = 3;
            this.navUsuarios.Text = "Usuarios";
            //
            // navReportes
            //
            this.navReportes.Icono = ReservasHotel.UI.Controles.Icono.Reportes;
            this.navReportes.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.navReportes.Name = "navReportes";
            this.navReportes.Size = new System.Drawing.Size(200, 40);
            this.navReportes.TabIndex = 4;
            this.navReportes.Text = "Reportes";
            //
            // lblSubtituloMarca
            //
            this.lblSubtituloMarca.Font = ReservasHotel.UI.Controles.Tipografia.TextoPequeno;
            this.lblSubtituloMarca.ForeColor = ReservasHotel.UI.Controles.Paleta.TextoSecundario;
            this.lblSubtituloMarca.Location = new System.Drawing.Point(64, 38);
            this.lblSubtituloMarca.Name = "lblSubtituloMarca";
            this.lblSubtituloMarca.Size = new System.Drawing.Size(152, 18);
            this.lblSubtituloMarca.TabIndex = 3;
            this.lblSubtituloMarca.Text = "Gestión de reservas";
            this.lblSubtituloMarca.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblNombreMarca
            //
            this.lblNombreMarca.Font = ReservasHotel.UI.Controles.Tipografia.TituloTarjeta;
            this.lblNombreMarca.ForeColor = ReservasHotel.UI.Controles.Paleta.Texto;
            this.lblNombreMarca.Location = new System.Drawing.Point(64, 16);
            this.lblNombreMarca.Name = "lblNombreMarca";
            this.lblNombreMarca.Size = new System.Drawing.Size(152, 24);
            this.lblNombreMarca.TabIndex = 4;
            this.lblNombreMarca.Text = "Claria";
            this.lblNombreMarca.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // logoMarca
            //
            this.logoMarca.Location = new System.Drawing.Point(16, 16);
            this.logoMarca.Name = "logoMarca";
            this.logoMarca.Size = new System.Drawing.Size(40, 40);
            this.logoMarca.SoloMarca = true;
            this.logoMarca.TabIndex = 5;
            //
            // lineaLateral
            //
            this.lineaLateral.BackColor = ReservasHotel.UI.Controles.Paleta.Borde;
            this.lineaLateral.Dock = System.Windows.Forms.DockStyle.Left;
            this.lineaLateral.Location = new System.Drawing.Point(232, 0);
            this.lineaLateral.Name = "lineaLateral";
            this.lineaLateral.Size = new System.Drawing.Size(1, 760);
            this.lineaLateral.TabIndex = 2;
            //
            // panelContenido
            //
            this.panelContenido.BackColor = ReservasHotel.UI.Controles.Paleta.Fondo;
            this.panelContenido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContenido.Location = new System.Drawing.Point(233, 0);
            this.panelContenido.Name = "panelContenido";
            this.panelContenido.Size = new System.Drawing.Size(1047, 760);
            this.panelContenido.TabIndex = 1;
            //
            // FrmPrincipal
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = ReservasHotel.UI.Controles.Paleta.Fondo;
            this.ClientSize = new System.Drawing.Size(1280, 760);
            this.Controls.Add(this.panelContenido);
            this.Controls.Add(this.lineaLateral);
            this.Controls.Add(this.panelLateral);
            this.Font = ReservasHotel.UI.Controles.Tipografia.Texto;
            this.MinimumSize = new System.Drawing.Size(1200, 700);
            this.Name = "FrmPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Claria — Reservas de Hotel";
            this.panelLateral.ResumeLayout(false);
            this.panelPie.ResumeLayout(false);
            this.flujoNavegacion.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelLateral;
        private System.Windows.Forms.Panel panelPie;
        private ReservasHotel.UI.Controles.BotonNavegacion botonSalir;
        private ReservasHotel.UI.Controles.InsigniaRol insigniaRol;
        private System.Windows.Forms.Label lblUsuario;
        private System.Windows.Forms.Panel lineaPie;
        private System.Windows.Forms.FlowLayoutPanel flujoNavegacion;
        private ReservasHotel.UI.Controles.BotonNavegacion navInicio;
        private ReservasHotel.UI.Controles.BotonNavegacion navReservas;
        private ReservasHotel.UI.Controles.BotonNavegacion navHabitaciones;
        private ReservasHotel.UI.Controles.BotonNavegacion navUsuarios;
        private ReservasHotel.UI.Controles.BotonNavegacion navReportes;
        private System.Windows.Forms.Label lblSubtituloMarca;
        private System.Windows.Forms.Label lblNombreMarca;
        private ReservasHotel.UI.Controles.LogoClaria logoMarca;
        private System.Windows.Forms.Panel lineaLateral;
        private System.Windows.Forms.Panel panelContenido;
    }
}
