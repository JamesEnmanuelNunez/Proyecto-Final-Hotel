using System;
using System.Diagnostics;
using System.Globalization;
using System.Windows.Forms;
using ReservasHotel.BL;
using ReservasHotel.Entities;
using ReservasHotel.UI.Recursos;

namespace ReservasHotel.UI
{
    /// <summary>
    /// Diálogo para mover una reserva confirmada a otra fecha. La disponibilidad la revalida
    /// el procedimiento almacenado, excluyendo la propia reserva.
    /// </summary>
    public partial class FrmReprogramar : Form
    {
        private readonly Reserva _reserva;
        private readonly bool _porDia;

        public FrmReprogramar(Reserva reserva)
        {
            if (reserva == null)
            {
                throw new ArgumentNullException(nameof(reserva));
            }

            _reserva = reserva;
            _porDia = reserva.EsPorDiaCompleto;

            InitializeComponent();
            Icon = IconoApp.Icono;
            Configurar();
            botonGuardar.Click += AlGuardar;
        }

        private void Configurar()
        {
            string actual = _porDia
                ? _reserva.FechaHora.ToString("dd/MM/yyyy", CultureInfo.CurrentCulture)
                : _reserva.FechaHora.ToString("dd/MM/yyyy HH:mm", CultureInfo.CurrentCulture);

            lblDetalle.Text = _reserva.Servicio + Environment.NewLine + "Fecha actual: " + actual;
            lblNota.Text = _porDia
                ? "Se mueve únicamente esta noche: cada noche de una estadía es una reserva."
                : "La disponibilidad se revalida sin contar esta misma reserva.";

            dtpFecha.MinDate = DateTime.Today;
            dtpFecha.Value = _reserva.FechaHora.Date < DateTime.Today ? DateTime.Today : _reserva.FechaHora.Date;

            lblHora.Visible = !_porDia;
            marcoHora.Visible = !_porDia;
            if (!_porDia)
            {
                dtpHora.Value = DateTime.Today.Add(_reserva.FechaHora.TimeOfDay);
            }
        }

        private void AlGuardar(object sender, EventArgs e)
        {
            DateTime nueva = dtpFecha.Value.Date;
            if (!_porDia)
            {
                nueva = nueva.Add(dtpHora.Value.TimeOfDay);
            }

            ResultadoOperacion<Reserva> resultado;
            try
            {
                botonGuardar.Enabled = false;
                UseWaitCursor = true;
                resultado = new ReservaService().Reprogramar(_reserva.IdReserva, nueva);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error inesperado al reprogramar: " + ex);
                Mensajes.Error(this, "No se pudo reprogramar la reserva. Intente de nuevo.");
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
                DialogResult = DialogResult.OK;
            }
        }
    }
}
