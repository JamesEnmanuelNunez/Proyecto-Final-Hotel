using System;
using System.Collections.Generic;
using System.Data;
using ReservasHotel.Entities;

namespace ReservasHotel.DAL
{
    public interface IReservaRepository
    {
        Reserva Registrar(int idUsuario, int idServicio, DateTime fechaHora);

        Reserva Modificar(int idReserva, DateTime? nuevaFechaHora, string nuevoEstado);

        List<Reserva> Listar(int? idUsuario = null, int? idServicio = null,
            string estado = null, bool soloFuturas = false);

        DataTable Reporte(int? idUsuario, DateTime? fechaInicio, DateTime? fechaFin, string estado);

        List<RangoDisponibilidad> ConsultarDisponibilidad(int idServicio,
            DateTime? desde = null, DateTime? hasta = null);
    }
}
