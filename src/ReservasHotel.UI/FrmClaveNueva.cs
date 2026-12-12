using System;
using System.Diagnostics;
using System.Windows.Forms;
using ReservasHotel.BL;
using ReservasHotel.Entities;
using ReservasHotel.UI.Recursos;

namespace ReservasHotel.UI
{
    /// <summary>
    /// Diálogo para que el administrador asigne una contraseña nueva a un usuario.
    /// </summary>
    public partial class FrmClaveNueva : Form
    {
        private const int LongitudMinima = 6;
        private readonly Usuario _usuario;

        public FrmClaveNueva(Usuario usuario)
        {
            if (usuario == null)
            {
                throw new ArgumentNullException(nameof(usuario));
            }

            _usuario = usuario;
            InitializeComponent();
            Icon = IconoApp.Icono;
            lblUsuario.Text = usuario.Nombre + Environment.NewLine + usuario.Correo;
            botonGuardar.Click += AlGuardar;
            campoClave.TextoCambiado += delegate { campoClave.LimpiarError(errores); };
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            campoClave.Enfocar();
        }

        private void AlGuardar(object sender, EventArgs e)
        {
            string clave = campoClave.Texto;
            if (clave.Length < LongitudMinima)
            {
                campoClave.MostrarError(errores,
                    "La contraseña debe tener al menos " + LongitudMinima + " caracteres.");
                campoClave.Enfocar();
                return;
            }

            ResultadoOperacion resultado;
            try
            {
                botonGuardar.Enabled = false;
                UseWaitCursor = true;
                resultado = new UsuarioService().CambiarContrasena(_usuario.IdUsuario, clave);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error inesperado al cambiar la contraseña: " + ex);
                Mensajes.Error(this, "No se pudo cambiar la contraseña. Intente de nuevo.");
                return;
            }
            finally
            {
                UseWaitCursor = false;
                botonGuardar.Enabled = true;
            }

            Mensajes.Mostrar(this, resultado);
            if (resultado != null && resultado.Exito)
            {
                campoClave.Texto = string.Empty;
                DialogResult = DialogResult.OK;
            }
        }
    }
}
