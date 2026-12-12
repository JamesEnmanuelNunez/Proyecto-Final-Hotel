using System;
using System.Diagnostics;
using System.Windows.Forms;
using ReservasHotel.BL;
using ReservasHotel.Entities;
using ReservasHotel.UI.Controles;
using ReservasHotel.UI.Recursos;

namespace ReservasHotel.UI
{
    /// <summary>
    /// Inicio de sesión. Valida los datos en pantalla y delega la autenticación en la BL.
    /// </summary>
    public partial class FrmLogin : Form
    {
        private const string CorreoDemostracion = "admin@gestion.test";
        private readonly UsuarioService _usuarios = new UsuarioService();

        public FrmLogin()
        {
            InitializeComponent();
            Icon = IconoApp.Icono;
            ConfigurarEnlaces();
            ConfigurarEventos();
            CargarCorreoRecordado();
        }

        /// <summary>
        /// Usuario autenticado cuando el formulario se cierra con DialogResult.OK.
        /// </summary>
        public Usuario UsuarioAutenticado { get; private set; }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            if (string.IsNullOrWhiteSpace(campoCorreo.Texto))
            {
                campoCorreo.EnfocarYSeleccionar();
            }
            else
            {
                campoContrasena.Enfocar();
            }
        }

        private void ConfigurarEnlaces()
        {
            const string textoCrear = "Crear cuenta de cliente";
            int inicio = linkCrearCuenta.Text.IndexOf(textoCrear, StringComparison.Ordinal);
            if (inicio >= 0)
            {
                linkCrearCuenta.LinkArea = new LinkArea(inicio, textoCrear.Length);
            }

            linkOlvido.LinkArea = new LinkArea(0, linkOlvido.Text.Length);
        }

        private void ConfigurarEventos()
        {
            botonIngresar.Click += AlIngresar;
            linkCrearCuenta.LinkClicked += AlCrearCuenta;
            linkOlvido.LinkClicked += AlOlvidarContrasena;
            campoCorreo.TextoCambiado += AlCambiarCorreo;
            campoContrasena.TextoCambiado += AlCambiarContrasena;
        }

        private void CargarCorreoRecordado()
        {
            string recordado = Preferencias.LeerCorreoRecordado();
            if (!string.IsNullOrEmpty(recordado))
            {
                campoCorreo.Texto = recordado;
                chkRecordar.Checked = true;
                return;
            }

            // Correo de la semilla de demostración; el usuario puede reemplazarlo.
            campoCorreo.Texto = CorreoDemostracion;
        }

        private void AlCambiarCorreo(object sender, EventArgs e)
        {
            campoCorreo.LimpiarError(errores);
        }

        private void AlCambiarContrasena(object sender, EventArgs e)
        {
            campoContrasena.LimpiarError(errores);
        }

        private void AlIngresar(object sender, EventArgs e)
        {
            string correo;
            if (!ValidarEntrada(out correo))
            {
                return;
            }

            string contrasena = campoContrasena.Texto;
            ResultadoOperacion<Usuario> acceso;

            try
            {
                botonIngresar.Enabled = false;
                UseWaitCursor = true;
                acceso = _usuarios.IniciarSesion(correo, contrasena);
            }
            catch (Exception ex)
            {
                // La BL ya traduce sus errores; esto es una red de seguridad para la UI.
                Debug.WriteLine("Error inesperado al iniciar sesión: " + ex);
                MessageBox.Show(this,
                    "No se pudo iniciar sesión. Verifique la configuración e intente de nuevo.",
                    "Reservas Hotel", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            finally
            {
                botonIngresar.Enabled = true;
                UseWaitCursor = false;
            }

            if (acceso == null || !acceso.Exito)
            {
                string mensaje = acceso == null
                    ? "No se pudo iniciar sesión. Intente de nuevo."
                    : acceso.Mensaje;

                MessageBox.Show(this, mensaje, "No se pudo iniciar sesión",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);

                campoContrasena.EnfocarYSeleccionar();
                return;
            }

            UsuarioAutenticado = acceso.Datos;
            if (chkRecordar.Checked)
            {
                Preferencias.GuardarCorreo(correo);
            }
            else
            {
                Preferencias.OlvidarCorreo();
            }

            campoContrasena.Texto = string.Empty;
            MessageBox.Show(this, acceso.Mensaje, "Acceso correcto",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            if (Modal)
            {
                DialogResult = DialogResult.OK;
            }
        }

        private bool ValidarEntrada(out string correo)
        {
            correo = campoCorreo.Texto.Trim();
            CampoTexto primerError = null;

            if (correo.Length == 0)
            {
                campoCorreo.MostrarError(errores, "Ingrese su correo electrónico.");
                primerError = campoCorreo;
            }
            else if (!Validaciones.CorreoValido(correo))
            {
                campoCorreo.MostrarError(errores, "Indique un correo electrónico válido.");
                primerError = campoCorreo;
            }

            if (string.IsNullOrEmpty(campoContrasena.Texto))
            {
                campoContrasena.MostrarError(errores, "Ingrese su contraseña.");
                if (primerError == null)
                {
                    primerError = campoContrasena;
                }
            }

            if (primerError != null)
            {
                primerError.Enfocar();
                return false;
            }

            return true;
        }

        private void AlCrearCuenta(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (FrmRegistro registro = new FrmRegistro())
            {
                if (registro.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                if (!string.IsNullOrWhiteSpace(registro.CorreoRegistrado))
                {
                    campoCorreo.Texto = registro.CorreoRegistrado;
                    campoCorreo.LimpiarError(errores);
                }

                campoContrasena.Texto = string.Empty;
                campoContrasena.LimpiarError(errores);
                campoContrasena.Enfocar();
            }
        }

        private void AlOlvidarContrasena(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show(this,
                "Para restablecer su contraseña, comuníquese con el administrador del sistema.",
                "Recuperar contraseña", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
