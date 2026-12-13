using System;
using System.Windows.Forms;
using ReservasHotel.BL;
using ReservasHotel.Entities;
using ReservasHotel.UI.Controles;
using ReservasHotel.UI.Recursos;

namespace ReservasHotel.UI
{
    /// <summary>
    /// Ventana principal: barra lateral con los módulos permitidos según el rol y el
    /// contenedor donde se incrustan los módulos.
    /// </summary>
    public partial class FrmPrincipal : Form
    {
        private FrmModulo _actual;

        public FrmPrincipal()
        {
            InitializeComponent();
            Icon = IconoApp.Icono;
            ConfigurarSesion();
            ConfigurarEventos();
        }

        /// <summary>
        /// true si el usuario pidió cerrar sesión (la aplicación vuelve al login);
        /// false si cerró la ventana para salir.
        /// </summary>
        public bool CerrarSesionSolicitado { get; private set; }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            Navegar("Inicio");
        }

        private void ConfigurarSesion()
        {
            Usuario usuario = SesionActual.Instancia.Usuario;
            bool admin = SesionActual.Instancia.EsAdministrador;

            lblUsuario.Text = usuario == null ? string.Empty : usuario.Nombre;
            insigniaRol.Rol = SesionActual.Instancia.Rol;

            // La BL vuelve a validar el rol en cada operación; esto solo oculta lo que no aplica.
            navHabitaciones.Visible = admin;
            navUsuarios.Visible = admin;

            if (!admin)
            {
                navReportes.Visible = false;
                navReservas.Text = "Mis reservas";
                lblSubtituloMarca.Text = "Portal del huésped";
            }
        }

        private void ConfigurarEventos()
        {
            navInicio.Click += delegate { Navegar("Inicio"); };
            navReservas.Click += delegate { Navegar("Reservas"); };
            navHabitaciones.Click += delegate { Navegar("Habitaciones"); };
            navUsuarios.Click += delegate { Navegar("Usuarios"); };
            navReportes.Click += delegate { Navegar("Reportes"); };
            botonSalir.Click += AlCerrarSesion;
        }

        private void Navegar(string clave)
        {
            if (!SesionActual.Instancia.HaySesion)
            {
                return;
            }

            bool soloAdmin = clave == "Habitaciones" || clave == "Usuarios" || clave == "Reportes";
            if (soloAdmin && !SesionActual.Instancia.EsAdministrador)
            {
                Mensajes.Aviso(this, "Solo el administrador puede acceder a este módulo.");
                return;
            }

            FrmModulo nuevo;
            switch (clave)
            {
                case "Reservas":
                    nuevo = new FrmReservas();
                    break;
                case "Habitaciones":
                    nuevo = new FrmServicios();
                    break;
                case "Usuarios":
                    nuevo = new FrmUsuarios();
                    break;
                case "Reportes":
                    nuevo = new FrmReportes();
                    break;
                default:
                    clave = "Inicio";
                    nuevo = SesionActual.Instancia.EsAdministrador ? (FrmModulo)new FrmInicio() : new FrmInicioCliente();
                    break;
            }

            nuevo.NavegarSolicitado += AlSolicitarNavegacion;

            FrmModulo anterior = _actual;
            _actual = nuevo;

            panelContenido.SuspendLayout();
            panelContenido.Controls.Add(nuevo);
            nuevo.Show();
            panelContenido.ResumeLayout(true);

            if (anterior != null)
            {
                panelContenido.Controls.Remove(anterior);
                anterior.Dispose();
            }

            navInicio.Activo = clave == "Inicio";
            navReservas.Activo = clave == "Reservas";
            navHabitaciones.Activo = clave == "Habitaciones";
            navUsuarios.Activo = clave == "Usuarios";
            navReportes.Activo = clave == "Reportes";

            nuevo.Recargar();
        }

        private void AlSolicitarNavegacion(object sender, string clave)
        {
            Navegar(clave);
        }

        private void AlCerrarSesion(object sender, EventArgs e)
        {
            if (!Mensajes.Confirmar(this, "¿Desea cerrar la sesión?"))
            {
                return;
            }

            new UsuarioService().CerrarSesion();
            CerrarSesionSolicitado = true;
            Close();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);

            // Cerrar la ventana también termina la sesión: nunca queda un usuario "abierto".
            if (SesionActual.Instancia.HaySesion)
            {
                new UsuarioService().CerrarSesion();
            }
        }
    }
}
