using System.Collections.Generic;
using ReservasHotel.Entities;

namespace ReservasHotel.BL
{
    public interface ICorreoService
    {
        string UltimoError { get; }

        bool EnviarConfirmacion(IReadOnlyList<Reserva> reservas);

        bool EnviarReprogramacion(Reserva reserva);

        bool EnviarCancelacion(Reserva reserva);
    }
}
