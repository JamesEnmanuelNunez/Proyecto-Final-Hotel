using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using ReservasHotel.Entities;

namespace ReservasHotel.DAL.Repositorios
{
    public sealed class ReservaRepository : RepositorioBase, IReservaRepository
    {
        public Reserva Registrar(int idUsuario, int idServicio, DateTime fechaHora)
        {
            return Ejecutar("dbo.sp_RegistrarReserva", comando =>
            {
                comando.Parameters.Add(Parametro("@IdUsuario", SqlDbType.Int, idUsuario));
                comando.Parameters.Add(Parametro("@IdServicio", SqlDbType.Int, idServicio));
                comando.Parameters.Add(Parametro("@FechaHora", SqlDbType.DateTime, fechaHora));
                comando.Parameters.Add(ParametroSalida("@IdReservaCreada", SqlDbType.Int));
                return LeerUno(comando, MapearReserva);
            });
        }

        public Reserva Modificar(int idReserva, DateTime? nuevaFechaHora, string nuevoEstado)
        {
            return Ejecutar("dbo.sp_ModificarReserva", comando =>
            {
                comando.Parameters.Add(Parametro("@IdReserva", SqlDbType.Int, idReserva));
                comando.Parameters.Add(Parametro("@NuevaFechaHora", SqlDbType.DateTime,
                    nuevaFechaHora.HasValue ? (object)nuevaFechaHora.Value : null));
                comando.Parameters.Add(Parametro("@NuevoEstado", SqlDbType.NVarChar, 20, nuevoEstado));
                return LeerUno(comando, MapearReserva);
            });
        }

        public List<Reserva> Listar(int? idUsuario = null, int? idServicio = null,
            string estado = null, bool soloFuturas = false)
        {
            return Ejecutar("dbo.sp_ListarReservas", comando =>
            {
                comando.Parameters.Add(Parametro("@IdUsuario", SqlDbType.Int,
                    idUsuario.HasValue ? (object)idUsuario.Value : null));
                comando.Parameters.Add(Parametro("@IdServicio", SqlDbType.Int,
                    idServicio.HasValue ? (object)idServicio.Value : null));
                comando.Parameters.Add(Parametro("@Estado", SqlDbType.NVarChar, 20, estado));
                comando.Parameters.Add(Parametro("@SoloFuturas", SqlDbType.Bit, soloFuturas));
                return LeerLista(comando, MapearReserva);
            });
        }

        public DataTable Reporte(int? idUsuario, DateTime? fechaInicio, DateTime? fechaFin, string estado)
        {
            return Ejecutar("dbo.sp_ReporteReservas", comando =>
            {
                comando.Parameters.Add(Parametro("@IdUsuario", SqlDbType.Int,
                    idUsuario.HasValue ? (object)idUsuario.Value : null));
                comando.Parameters.Add(Parametro("@FechaInicio", SqlDbType.Date,
                    fechaInicio.HasValue ? (object)fechaInicio.Value.Date : null));
                comando.Parameters.Add(Parametro("@FechaFin", SqlDbType.Date,
                    fechaFin.HasValue ? (object)fechaFin.Value.Date : null));
                comando.Parameters.Add(Parametro("@Estado", SqlDbType.NVarChar, 20, estado));
                return LeerTabla(comando);
            });
        }

        public List<RangoDisponibilidad> ConsultarDisponibilidad(int idServicio,
            DateTime? desde = null, DateTime? hasta = null)
        {
            return Ejecutar("dbo.sp_ConsultarDisponibilidad", comando =>
            {
                comando.Parameters.Add(Parametro("@IdServicio", SqlDbType.Int, idServicio));
                comando.Parameters.Add(Parametro("@Desde", SqlDbType.Date,
                    desde.HasValue ? (object)desde.Value.Date : null));
                comando.Parameters.Add(Parametro("@Hasta", SqlDbType.Date,
                    hasta.HasValue ? (object)hasta.Value.Date : null));
                return LeerLista(comando, MapearRango);
            });
        }

        private static Reserva MapearReserva(SqlDataReader lector)
        {
            return new Reserva
            {
                IdReserva = Entero(lector, "IdReserva"),
                FechaHora = Fecha(lector, "FechaHora"),
                FechaHoraFin = Fecha(lector, "FechaHoraFin"),
                IdUsuario = Entero(lector, "IdUsuario"),
                Cliente = Texto(lector, "Cliente"),
                Correo = Texto(lector, "Correo"),
                Rol = TieneColumna(lector, "Rol") ? Texto(lector, "Rol") : string.Empty,
                IdServicio = Entero(lector, "IdServicio"),
                Servicio = Texto(lector, "Servicio"),
                Precio = Decimal(lector, "Precio"),
                Duracion = Entero(lector, "Duracion"),
                Estado = Texto(lector, "Estado"),
                Ingreso = TieneColumna(lector, "Ingreso") ? Decimal(lector, "Ingreso") : 0m
            };
        }

        private static RangoDisponibilidad MapearRango(SqlDataReader lector)
        {
            return new RangoDisponibilidad
            {
                IdReserva = Entero(lector, "IdReserva"),
                Entrada = Fecha(lector, "Entrada"),
                Salida = Fecha(lector, "Salida"),
                Cliente = Texto(lector, "Cliente"),
                Estado = Texto(lector, "Estado")
            };
        }

        private static bool TieneColumna(SqlDataReader lector, string columna)
        {
            for (int i = 0; i < lector.FieldCount; i++)
            {
                if (string.Equals(lector.GetName(i), columna, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
