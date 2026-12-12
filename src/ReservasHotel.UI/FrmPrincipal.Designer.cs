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
            this.franjaOro = new System.Windows.Forms.Panel();
            this.panelPie = new System.Windows.Forms.Panel();
            this.botonSalir = new ReservasHotel.UI.Controles.BotonNavegacion();
            this.insigniaRol = new ReservasHotel.UI.Controles.InsigniaRol();
            this.lblUsuario = new System.Windows.Forms.Label();
            this.flujoNavegacion = new System.Windows.Forms.FlowLayoutPanel();
            this.navInicio = new ReservasHotel.UI.Controles.BotonNavegacion();
            this.navReservas = new ReservasHotel.UI.Controles.BotonNavegacion();
            this.navHabitaciones = new ReservasHotel.UI.Controles.BotonNavegacion();
            this.navUsuarios = new ReservasHotel.UI.Controles.BotonNavegacion();
            this.navReportes = new ReservasHotel.UI.Controles.BotonNavegacion();
            this.lblSubtituloMarca = new System.Windows.Forms.Label();
            this.tituloHotel = new ReservasHotel.UI.Controles.TextoEspaciado();
            this.escudo = new ReservasHotel.UI.Controles.EscudoHotel();
            this.panelContenido = new System.Windows.Forms.Panel();
            this.panelLateral.SuspendLayout();
            this.panelPie.SuspendLayout();
            this.flujoNavegacion.SuspendLayout();
            this.SuspendLayout();
            //
            // panelLateral
            //
            this.panelLateral.BackColor = ReservasHotel.UI.Controles.Paleta.AzulNoche;
            this.panelLateral.Controls.Add(this.franjaOro);
            this.panelLateral.Controls.Add(this.panelPie);
            this.panelLateral.Controls.Add(this.flujoNavegacion);
            this.panelLateral.Controls.Add(this.lblSubtituloMarca);
            this.panelLateral.Controls.Add(this.tituloHotel);
            this.panelLateral.Controls.Add(this.escudo);
            this.panelLateral.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelLateral.Location = new System.Drawing.Point(0, 0);
            this.panelLateral.Name = "panelLateral";
            this.panelLateral.Size = new System.Drawing.Size(240, 760);
            this.panelLateral.TabIndex = 0;
            //
            // franjaOro
            //
            this.franjaOro.BackColor = ReservasHotel.UI.Controles.Paleta.Dorado;
            this.franjaOro.Dock = System.Windows.Forms.DockStyle.Right;
            this.franjaOro.Location = new System.Drawing.Point(237, 0);
            this.franjaOro.Name = "franjaOro";
            this.franjaOro.Size = new System.Drawing.Size(3, 760);
            this.franjaOro.TabIndex = 0;
            //
            // panelPie
            //
            this.panelPie.BackColor = ReservasHotel.UI.Controles.Paleta.AzulNoche;
            this.panelPie.Controls.Add(this.botonSalir);
            this.panelPie.Controls.Add(this.insigniaRol);
            this.panelPie.Controls.Add(this.lblUsuario);
            this.panelPie.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelPie.Location = new System.Drawing.Point(0, 630);
            this.panelPie.Name = "panelPie";
            this.panelPie.Size = new System.Drawing.Size(237, 130);
            this.panelPie.TabIndex = 1;
            //
            // botonSalir
            //
            this.botonSalir.Icono = ReservasHotel.UI.Controles.IconoNav.Salir;
            this.botonSalir.Location = new System.Drawing.Point(0, 82);
            this.botonSalir.Name = "botonSalir";
            this.botonSalir.Size = new System.Drawing.Size(237, 46);
            this.botonSalir.TabIndex = 2;
            this.botonSalir.Text = "Cerrar sesión";
            //
            // insigniaRol
            //
            this.insigniaRol.Location = new System.Drawing.Point(24, 46);
            this.insigniaRol.Name = "insigniaRol";
            this.insigniaRol.Size = new System.Drawing.Size(110, 22);
            this.insigniaRol.TabIndex = 1;
            //
            // lblUsuario
            //
            this.lblUsuario.AutoEllipsis = true;
            this.lblUsuario.Font = ReservasHotel.UI.Controles.Tipografia.BotonMediano;
            this.lblUsuario.ForeColor = System.Drawing.Color.White;
            this.lblUsuario.Location = new System.Drawing.Point(24, 14);
            this.lblUsuario.Name = "lblUsuario";
            this.lblUsuario.Size = new System.Drawing.Size(196, 24);
            this.lblUsuario.TabIndex = 0;
            this.lblUsuario.Text = "Usuario";
            //
            // flujoNavegacion
            //
            this.flujoNavegacion.Controls.Add(this.navInicio);
            this.flujoNavegacion.Controls.Add(this.navReservas);
            this.flujoNavegacion.Controls.Add(this.navHabitaciones);
            this.flujoNavegacion.Controls.Add(this.navUsuarios);
            this.flujoNavegacion.Controls.Add(this.navReportes);
            this.flujoNavegacion.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flujoNavegacion.Location = new System.Drawing.Point(0, 188);
            this.flujoNavegacion.Name = "flujoNavegacion";
            this.flujoNavegacion.Size = new System.Drawing.Size(237, 260);
            this.flujoNavegacion.TabIndex = 2;
            this.flujoNavegacion.WrapContents = false;
            //
            // navInicio
            //
            this.navInicio.Icono = ReservasHotel.UI.Controles.IconoNav.Inicio;
            this.navInicio.Margin = new System.Windows.Forms.Padding(0);
            this.navInicio.Name = "navInicio";
            this.navInicio.Size = new System.Drawing.Size(237, 46);
            this.navInicio.TabIndex = 0;
            this.navInicio.Text = "Inicio";
            //
            // navReservas
            //
            this.navReservas.Icono = ReservasHotel.UI.Controles.IconoNav.Reservas;
            this.navReservas.Margin = new System.Windows.Forms.Padding(0);
            this.navReservas.Name = "navReservas";
            this.navReservas.Size = new System.Drawing.Size(237, 46);
            this.navReservas.TabIndex = 1;
            this.navReservas.Text = "Reservas";
            //
            // navHabitaciones
            //
            this.navHabitaciones.Icono = ReservasHotel.UI.Controles.IconoNav.Habitaciones;
            this.navHabitaciones.Margin = new System.Windows.Forms.Padding(0);
            this.navHabitaciones.Name = "navHabitaciones";
            this.navHabitaciones.Size = new System.Drawing.Size(237, 46);
            this.navHabitaciones.TabIndex = 2;
            this.navHabitaciones.Text = "Habitaciones";
            //
            // navUsuarios
            //
            this.navUsuarios.Icono = ReservasHotel.UI.Controles.IconoNav.Usuarios;
            this.navUsuarios.Margin = new System.Windows.Forms.Padding(0);
            this.navUsuarios.Name = "navUsuarios";
            this.navUsuarios.Size = new System.Drawing.Size(237, 46);
            this.navUsuarios.TabIndex = 3;
            this.navUsuarios.Text = "Usuarios";
            //
            // navReportes
            //
            this.navReportes.Icono = ReservasHotel.UI.Controles.IconoNav.Reportes;
            this.navReportes.Margin = new System.Windows.Forms.Padding(0);
            this.navReportes.Name = "navReportes";
            this.navReportes.Size = new System.Drawing.Size(237, 46);
            this.navReportes.TabIndex = 4;
            this.navReportes.Text = "Reportes";
            //
            // lblSubtituloMarca
            //
            this.lblSubtituloMarca.Font = ReservasHotel.UI.Controles.Tipografia.TextoPequeno;
            this.lblSubtituloMarca.ForeColor = ReservasHotel.UI.Controles.Paleta.TextoSobreOscuroSuave;
            this.lblSubtituloMarca.Location = new System.Drawing.Point(0, 140);
            this.lblSubtituloMarca.Name = "lblSubtituloMarca";
            this.lblSubtituloMarca.Size = new System.Drawing.Size(237, 20);
            this.lblSubtituloMarca.TabIndex = 3;
            this.lblSubtituloMarca.Text = "Gestión de reservas";
            this.lblSubtituloMarca.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // tituloHotel
            //
            this.tituloHotel.Espaciado = 4F;
            this.tituloHotel.Font = ReservasHotel.UI.Controles.Tipografia.Boton;
            this.tituloHotel.Location = new System.Drawing.Point(0, 108);
            this.tituloHotel.Name = "tituloHotel";
            this.tituloHotel.Size = new System.Drawing.Size(237, 30);
            this.tituloHotel.TabIndex = 4;
            this.tituloHotel.Text = "HOTEL GESTIÓN";
            //
            // escudo
            //
            this.escudo.Location = new System.Drawing.Point(80, 24);
            this.escudo.Name = "escudo";
            this.escudo.Size = new System.Drawing.Size(76, 80);
            this.escudo.TabIndex = 5;
            //
            // panelContenido
            //
            this.panelContenido.BackColor = ReservasHotel.UI.Controles.Paleta.FondoContenido;
            this.panelContenido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContenido.Location = new System.Drawing.Point(240, 0);
            this.panelContenido.Name = "panelContenido";
            this.panelContenido.Size = new System.Drawing.Size(1040, 760);
            this.panelContenido.TabIndex = 1;
            //
            // FrmPrincipal
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = ReservasHotel.UI.Controles.Paleta.FondoContenido;
            this.ClientSize = new System.Drawing.Size(1280, 760);
            this.Controls.Add(this.panelContenido);
            this.Controls.Add(this.panelLateral);
            this.Font = ReservasHotel.UI.Controles.Tipografia.Texto;
            this.MinimumSize = new System.Drawing.Size(1100, 680);
            this.Name = "FrmPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Reservas Hotel";
            this.panelLateral.ResumeLayout(false);
            this.panelPie.ResumeLayout(false);
            this.flujoNavegacion.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelLateral;
        private System.Windows.Forms.Panel franjaOro;
        private System.Windows.Forms.Panel panelPie;
        private ReservasHotel.UI.Controles.BotonNavegacion botonSalir;
        private ReservasHotel.UI.Controles.InsigniaRol insigniaRol;
        private System.Windows.Forms.Label lblUsuario;
        private System.Windows.Forms.FlowLayoutPanel flujoNavegacion;
        private ReservasHotel.UI.Controles.BotonNavegacion navInicio;
        private ReservasHotel.UI.Controles.BotonNavegacion navReservas;
        private ReservasHotel.UI.Controles.BotonNavegacion navHabitaciones;
        private ReservasHotel.UI.Controles.BotonNavegacion navUsuarios;
        private ReservasHotel.UI.Controles.BotonNavegacion navReportes;
        private System.Windows.Forms.Label lblSubtituloMarca;
        private ReservasHotel.UI.Controles.TextoEspaciado tituloHotel;
        private ReservasHotel.UI.Controles.EscudoHotel escudo;
        private System.Windows.Forms.Panel panelContenido;
    }
}
