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
    /// Autorregistro de clientes. El rol siempre lo asigna la BL (Cliente).
    /// </summary>
    public partial class FrmRegistro : Form
    {
        private readonly UsuarioService _usuarios = new UsuarioService();

        public FrmRegistro()
        {
            InitializeComponent();
            Icon = IconoApp.Icono;
            ConfigurarEnlaces();
            ConfigurarEventos();
        }

        /// <summary>
        /// Correo registrado, para que el formulario de acceso lo deje listo.
        /// </summary>
        public string CorreoRegistrado { get; private set; }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            campoNombre.Enfocar();
        }

        private void ConfigurarEnlaces()
        {
            const string textoIngresar = "Iniciar sesión";
            int inicio = linkIniciarSesion.Text.IndexOf(textoIngresar, StringComparison.Ordinal);
            if (inicio >= 0)
            {
                linkIniciarSesion.LinkArea = new LinkArea(inicio, textoIngresar.Length);
            }
        }

        private void ConfigurarEventos()
        {
            botonCrear.Click += AlCrearCuenta;
            botonCancelar.Click += AlCancelar;
            linkIniciarSesion.LinkClicked += AlIniciarSesion;
            campoNombre.TextoCambiado += AlCambiarNombre;
            campoCorreo.TextoCambiado += AlCambiarCorreo;
            campoClave.TextoCambiado += AlCambiarClave;
            campoConfirmar.TextoCambiado += AlCambiarConfirmacion;
        }

        private void AlCambiarNombre(object sender, EventArgs e)
        {
            campoNombre.LimpiarError(errores);
        }

        private void AlCambiarCorreo(object sender, EventArgs e)
        {
            campoCorreo.LimpiarError(errores);
        }

        private void AlCambiarClave(object sender, EventArgs e)
        {
            campoClave.LimpiarError(errores);

            if (campoConfirmar.Texto.Length > 0 &&
                string.Equals(campoClave.Texto, campoConfirmar.Texto, StringComparison.Ordinal))
            {
                campoConfirmar.LimpiarError(errores);
            }
        }

        private void AlCambiarConfirmacion(object sender, EventArgs e)
        {
            campoConfirmar.LimpiarError(errores);
        }

        private void AlCrearCuenta(object sender, EventArgs e)
        {
            string nombre;
            string correo;
            string clave;
            if (!ValidarEntrada(out nombre, out correo, out clave))
            {
                return;
            }

            ResultadoOperacion<int> resultado;
            try
            {
                botonCrear.Enabled = false;
                UseWaitCursor = true;
                resultado = _usuarios.RegistrarCliente(nombre, correo, clave);
            }
            catch (Exception ex)
            {
                // La BL ya traduce sus errores; esto es una red de seguridad para la UI.
                Debug.WriteLine("Error inesperado al registrar el cliente: " + ex);
                MessageBox.Show(this,
                    "No se pudo crear la cuenta. Verifique la configuración e intente de nuevo.",
                    "Reservas Hotel", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            finally
            {
                botonCrear.Enabled = true;
                UseWaitCursor = false;
            }

            bool correoDuplicado = resultado != null &&
                resultado.Codigo == CodigosError.CorreoDuplicado;

            if (resultado == null || !resultado.Exito)
            {
                string mensaje = resultado == null
                    ? "No se pudo crear la cuenta. Intente de nuevo."
                    : resultado.Mensaje;

                if (correoDuplicado)
                {
                    campoCorreo.MostrarError(errores, mensaje);
                }

                MessageBox.Show(this, mensaje, "No se pudo crear la cuenta",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);

                if (correoDuplicado)
                {
                    campoCorreo.EnfocarYSeleccionar();
                }

                return;
            }

            CorreoRegistrado = correo;
            MessageBox.Show(this, resultado.Mensaje, "Cuenta creada",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            if (Modal)
            {
                DialogResult = DialogResult.OK;
            }
            else
            {
                Close();
            }
        }

        private bool ValidarEntrada(out string nombre, out string correo, out string clave)
        {
            nombre = campoNombre.Texto.Trim();
            correo = campoCorreo.Texto.Trim();
            clave = campoClave.Texto;
            string confirmacion = campoConfirmar.Texto;
            CampoTexto primerError = null;

            if (nombre.Length == 0)
            {
                campoNombre.MostrarError(errores, "Ingrese su nombre completo.");
                primerError = campoNombre;
            }
            else if (nombre.Length > 100)
            {
                campoNombre.MostrarError(errores, "El nombre no puede superar 100 caracteres.");
                primerError = campoNombre;
            }

            if (correo.Length == 0)
            {
                campoCorreo.MostrarError(errores, "Ingrese su correo electrónico.");
                if (primerError == null)
                {
                    primerError = campoCorreo;
                }
            }
            else if (!Validaciones.CorreoValido(correo))
            {
                campoCorreo.MostrarError(errores, "Indique un correo electrónico válido.");
                if (primerError == null)
                {
                    primerError = campoCorreo;
                }
            }

            if (string.IsNullOrWhiteSpace(clave))
            {
                campoClave.MostrarError(errores, "Ingrese una contraseña.");
                if (primerError == null)
                {
                    primerError = campoClave;
                }
            }
            else if (clave.Length < 6)
            {
                campoClave.MostrarError(errores, "La contraseña debe tener al menos 6 caracteres.");
                if (primerError == null)
                {
                    primerError = campoClave;
                }
            }

            if (confirmacion.Length == 0)
            {
                campoConfirmar.MostrarError(errores, "Confirme la contraseña.");
                if (primerError == null)
                {
                    primerError = campoConfirmar;
                }
            }
            else if (!string.Equals(clave, confirmacion, StringComparison.Ordinal))
            {
                campoConfirmar.MostrarError(errores, "Las contraseñas no coinciden.");
                if (primerError == null)
                {
                    primerError = campoConfirmar;
                }
            }

            if (primerError != null)
            {
                primerError.Enfocar();
                return false;
            }

            return true;
        }

        private void AlCancelar(object sender, EventArgs e)
        {
            errores.Clear();

            if (!Modal)
            {
                BeginInvoke(new Action(Close));
            }
        }

        private void AlIniciarSesion(object sender, LinkLabelLinkClickedEventArgs e)
        {
            errores.Clear();

            if (Modal)
            {
                DialogResult = DialogResult.Cancel;
            }
            else
            {
                Close();
            }
        }
    }
}
