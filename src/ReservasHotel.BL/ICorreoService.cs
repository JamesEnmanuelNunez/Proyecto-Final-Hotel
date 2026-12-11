using System.Collections.Generic;
using ReservasHotel.Entities;

namespace ReservasHotel.BL
{
    public interface ICorreoService
    {
        bool EnviarConfirmacion(IReadOnlyList<Reserva> reservas);

        bool EnviarReprogramacion(Reserva reserva);

        bool EnviarCancelacion(Reserva reserva);
    }
}
