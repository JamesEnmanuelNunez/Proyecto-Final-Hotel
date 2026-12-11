using System;

namespace ReservasHotel.Entities
{
    public class Reserva
    {
        public int IdReserva { get; set; }

        public DateTime FechaHora { get; set; }

        public DateTime FechaHoraFin { get; set; }

        public int IdUsuario { get; set; }

        public string Cliente { get; set; }

        public string Correo { get; set; }

        public string Rol { get; set; }

        public int IdServicio { get; set; }

        public string Servicio { get; set; }

        public decimal Precio { get; set; }

        public int Duracion { get; set; }

        public string Estado { get; set; }

        public decimal Ingreso { get; set; }

        public bool EsPorDiaCompleto
        {
            get { return Duracion > 0 && Duracion % 1440 == 0; }
        }
    }
}
