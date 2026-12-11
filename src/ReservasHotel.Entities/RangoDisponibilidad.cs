using System;

namespace ReservasHotel.Entities
{
    public class RangoDisponibilidad
    {
        public int IdReserva { get; set; }

        public DateTime Entrada { get; set; }

        public DateTime Salida { get; set; }

        public string Cliente { get; set; }

        public string Estado { get; set; }
    }
}
