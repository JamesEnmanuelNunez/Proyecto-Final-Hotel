using System;
using System.Diagnostics;
using System.Windows.Forms;
using ReservasHotel.Entities;
using ReservasHotel.UI.Controles;

namespace ReservasHotel.UI
{
    /// <summary>
    /// Base de los módulos (Reservas, Habitaciones, Usuarios, Reportes, Inicio).
    /// Se incrustan dentro de FrmPrincipal como formularios sin borde.
    /// </summary>
    public partial class FrmModulo : Form
    {
        public FrmModulo()
        {
            TopLevel = false;
            FormBorderStyle = FormBorderStyle.None;
            Dock = DockStyle.Fill;
            BackColor = Paleta.FondoContenido;
            Font = Tipografia.Texto;
            ShowInTaskbar = false;
        }

        /// <summary>
        /// Solicita a FrmPrincipal abrir otro módulo (por ejemplo, Reservas desde Inicio).
        /// </summary>
        public event EventHandler<string> NavegarSolicitado;

        /// <summary>
        /// Vuelve a leer los datos del módulo.
        /// </summary>
        public virtual void Recargar()
        {
        }

        protected void PedirNavegacion(string modulo)
        {
            EventHandler<string> manejador = NavegarSolicitado;
            if (manejador != null)
            {
                manejador(this, modulo);
            }
        }

        /// <summary>
        /// Ejecuta una llamada a la BL con cursor de espera. Cualquier excepción inesperada
        /// se registra y se informa con un mensaje amable; nunca se muestra el detalle técnico.
        /// </summary>
        protected T Llamar<T>(Func<T> operacion) where T : ResultadoOperacion
        {
            try
            {
                UseWaitCursor = true;
                return operacion();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error inesperado en " + GetType().Name + ": " + ex);
                Mensajes.Error(this, "No se pudo completar la operación. Intente de nuevo.");
                return null;
            }
            finally
            {
                UseWaitCursor = false;
            }
        }
    }
}
