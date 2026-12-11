using System;
using System.Collections.Generic;

namespace ReservasHotel.Entities
{
    public class ResultadoEstadia
    {
        public ResultadoEstadia()
        {
            Reservas = new List<Reserva>();
        }

        public List<Reserva> Reservas { get; set; }

        public int Noches { get; set; }

        public DateTime Entrada { get; set; }

        public DateTime Salida { get; set; }

        public decimal PrecioNoche { get; set; }

        public decimal Total { get; set; }

        public bool CorreoEnviado { get; set; }

        public string Advertencia { get; set; }
    }
}
