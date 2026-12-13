using System;
using System.Collections.Generic;
using System.Linq;
using ReservasHotel.DAL;
using ReservasHotel.Entities;

namespace ReservasHotel.BL
{
    public class ReservaService
    {
        private readonly IReservaRepository _reservas;
        private readonly IServicioRepository _servicios;
        private readonly ICorreoService _correo;

        public ReservaService()
            : this(RepositorioFactory.CrearReservaRepository(),
                   RepositorioFactory.CrearServicioRepository(),
                   new CorreoService())
        {
        }

        public ReservaService(IReservaRepository reservas, IServicioRepository servicios,
            ICorreoService correo)
        {
            if (reservas == null)
            {
                throw new ArgumentNullException(nameof(reservas));
            }

            if (servicios == null)
            {
                throw new ArgumentNullException(nameof(servicios));
            }

            if (correo == null)
            {
                throw new ArgumentNullException(nameof(correo));
            }

            _reservas = reservas;
            _servicios = servicios;
            _correo = correo;
        }

        public ResultadoOperacion<List<Reserva>> Listar(int? idServicio = null,
            string estado = null, bool soloFuturas = false)
        {
            if (!SesionActual.Instancia.HaySesion)
            {
                return ResultadoOperacion.CrearFallo<List<Reserva>>(
                    "La sesión expiró. Inicie sesión de nuevo.", CodigosError.SinSesion);
            }

            if (!string.IsNullOrWhiteSpace(estado) && !Validador.EstadoReservaValido(estado))
            {
                return ResultadoOperacion.CrearFallo<List<Reserva>>(
                    "El estado indicado no es válido.", CodigosError.ValorNoPermitido);
            }

            int? filtroUsuario = SesionActual.Instancia.EsAdministrador
                ? (int?)null
                : SesionActual.Instancia.IdUsuario;

            try
            {
                List<Reserva> lista = _reservas.Listar(
                    filtroUsuario,
                    idServicio.HasValue && idServicio.Value > 0 ? idServicio : null,
                    string.IsNullOrWhiteSpace(estado) ? null : estado,
                    soloFuturas);

                return ResultadoOperacion.CrearExito(lista);
            }
            catch (Exception ex)
            {
                ErrorTraducido traducido = ErrorMapper.Traducir(ex, "ListarReservas");
                return ResultadoOperacion.CrearFallo<List<Reserva>>(traducido.Mensaje, traducido.Codigo);
            }
        }

        public ResultadoOperacion<Reserva> Registrar(int idCliente, int idServicio,
            DateTime fechaHora)
        {
            string errorSesion;
            if (!ResolverCliente(idCliente, out idCliente, out errorSesion))
            {
                return ResultadoOperacion.CrearFallo<Reserva>(
                    errorSesion, CodigosError.SinPermiso);
            }

            if (idServicio <= 0)
            {
                return ResultadoOperacion.CrearFallo<Reserva>(
                    "Seleccione un servicio.", CodigosError.ParametrosInvalidos);
            }

            if (fechaHora == DateTime.MinValue)
            {
                return ResultadoOperacion.CrearFallo<Reserva>(
                    "Indique la fecha y hora de la reserva.", CodigosError.DatoObligatorio);
            }

            try
            {
                Reserva reserva = _reservas.Registrar(idCliente, idServicio, fechaHora);
                if (reserva == null)
                {
                    return ResultadoOperacion.CrearFallo<Reserva>(
                        "No se pudo recuperar la reserva registrada.", CodigosError.ReservaInexistente);
                }

                bool correo = _correo.EnviarConfirmacion(new[] { reserva });
                string mensaje = correo
                    ? "Reserva registrada correctamente."
                    : "Reserva registrada. El correo no se pudo enviar." + MotivoCorreo();

                return ResultadoOperacion.CrearExito(reserva, mensaje);
            }
            catch (Exception ex)
            {
                ErrorTraducido traducido = ErrorMapper.Traducir(ex, "RegistrarReserva");
                return ResultadoOperacion.CrearFallo<Reserva>(traducido.Mensaje, traducido.Codigo);
            }
        }

        /// <summary>
        /// Registra una estadía de N noches como N reservas consecutivas. Si una noche falla,
        /// cancela las anteriores para no dejar una estadía partida (compensación en BL).
        /// </summary>
        public ResultadoOperacion<ResultadoEstadia> RegistrarEstadia(int idCliente,
            int idServicio, DateTime entrada, int noches)
        {
            string errorSesion;
            if (!ResolverCliente(idCliente, out idCliente, out errorSesion))
            {
                return ResultadoOperacion.CrearFallo<ResultadoEstadia>(
                    errorSesion, CodigosError.SinPermiso);
            }

            if (idServicio <= 0)
            {
                return ResultadoOperacion.CrearFallo<ResultadoEstadia>(
                    "Seleccione un servicio.", CodigosError.ParametrosInvalidos);
            }

            if (entrada == DateTime.MinValue)
            {
                return ResultadoOperacion.CrearFallo<ResultadoEstadia>(
                    "Indique la fecha de entrada.", CodigosError.DatoObligatorio);
            }

            if (noches < 1 || noches > 30)
            {
                return ResultadoOperacion.CrearFallo<ResultadoEstadia>(
                    "La cantidad de noches debe estar entre 1 y 30.", CodigosError.ParametrosInvalidos);
            }

            Servicio servicio;
            try
            {
                servicio = _servicios.Listar(false).FirstOrDefault(s => s.IdServicio == idServicio);
            }
            catch (Exception ex)
            {
                ErrorTraducido traducido = ErrorMapper.Traducir(ex, "RegistrarEstadiaServicio");
                return ResultadoOperacion.CrearFallo<ResultadoEstadia>(traducido.Mensaje, traducido.Codigo);
            }

            if (servicio == null)
            {
                return ResultadoOperacion.CrearFallo<ResultadoEstadia>(
                    "El servicio seleccionado no existe.", CodigosError.ServicioInexistente);
            }

            if (!servicio.Estado)
            {
                return ResultadoOperacion.CrearFallo<ResultadoEstadia>(
                    "El servicio está inactivo y no admite reservas.", CodigosError.ServicioInactivo);
            }

            if (servicio.Duracion % 1440 != 0 && noches > 1)
            {
                return ResultadoOperacion.CrearFallo<ResultadoEstadia>(
                    "Este servicio se reserva por horas: registre un solo bloque.",
                    CodigosError.ParametrosInvalidos);
            }

            List<Reserva> creadas = new List<Reserva>();
            for (int i = 0; i < noches; i++)
            {
                DateTime fecha = servicio.Duracion % 1440 == 0
                    ? entrada.Date.AddDays(i)
                    : entrada;

                try
                {
                    Reserva reserva = _reservas.Registrar(idCliente, idServicio, fecha);
                    if (reserva == null)
                    {
                        throw new InvalidOperationException("El procedimiento no devolvió la reserva creada.");
                    }

                    creadas.Add(reserva);
                }
                catch (Exception ex)
                {
                    ErrorTraducido traducido = ErrorMapper.Traducir(ex, "RegistrarEstadia");
                    int fallidas = Compensar(creadas);
                    string mensaje = "No se registró la estadía: " + traducido.Mensaje;
                    if (fallidas > 0)
                    {
                        mensaje += " Además, no se pudieron liberar " + fallidas +
                                   " noche(s) ya creadas. Revise el listado antes de reintentar.";
                    }
                    else
                    {
                        mensaje += " No quedó ninguna noche registrada.";
                    }

                    return ResultadoOperacion.CrearFallo<ResultadoEstadia>(mensaje, traducido.Codigo);
                }
            }

            ResultadoEstadia estadia = new ResultadoEstadia
            {
                Reservas = creadas,
                Noches = creadas.Count,
                Entrada = creadas.Min(r => r.FechaHora),
                Salida = creadas.Max(r => r.FechaHoraFin),
                PrecioNoche = creadas[0].Precio,
                Total = creadas.Sum(r => r.Precio)
            };

            estadia.CorreoEnviado = _correo.EnviarConfirmacion(creadas);
            if (!estadia.CorreoEnviado)
            {
                estadia.Advertencia = "Estadía registrada. El correo no se pudo enviar." + MotivoCorreo();
            }

            return ResultadoOperacion.CrearExito(
                estadia,
                estadia.CorreoEnviado
                    ? "Estadía registrada correctamente."
                    : "Estadía registrada. El correo no se pudo enviar." + MotivoCorreo());
        }

        public ResultadoOperacion<Reserva> Reprogramar(int idReserva, DateTime nuevaFechaHora)
        {
            ResultadoOperacion<Reserva> autorizacion = ObtenerParaOperar(idReserva);
            if (!autorizacion.Exito)
            {
                return autorizacion;
            }

            if (nuevaFechaHora == DateTime.MinValue)
            {
                return ResultadoOperacion.CrearFallo<Reserva>(
                    "Indique la nueva fecha y hora.", CodigosError.DatoObligatorio);
            }

            try
            {
                Reserva actualizada = _reservas.Modificar(idReserva, nuevaFechaHora, null);
                if (actualizada == null)
                {
                    return ResultadoOperacion.CrearFallo<Reserva>(
                        "La reserva ya no existe. Actualice la lista.", CodigosError.ReservaInexistente);
                }

                bool correo = _correo.EnviarReprogramacion(actualizada);
                return ResultadoOperacion.CrearExito(
                    actualizada,
                    correo
                        ? "Reserva reprogramada correctamente."
                        : "Reserva reprogramada. El correo no se pudo enviar." + MotivoCorreo());
            }
            catch (Exception ex)
            {
                ErrorTraducido traducido = ErrorMapper.Traducir(ex, "ReprogramarReserva");
                return ResultadoOperacion.CrearFallo<Reserva>(traducido.Mensaje, traducido.Codigo);
            }
        }

        public ResultadoOperacion<Reserva> Cancelar(int idReserva)
        {
            ResultadoOperacion<Reserva> autorizacion = ObtenerParaOperar(idReserva);
            if (!autorizacion.Exito)
            {
                return autorizacion;
            }

            if (autorizacion.Datos.Estado == "Cancelada")
            {
                return ResultadoOperacion.CrearExito(
                    autorizacion.Datos, "La reserva ya estaba cancelada.");
            }

            try
            {
                Reserva actualizada = _reservas.Modificar(idReserva, null, "Cancelada");
                if (actualizada == null)
                {
                    return ResultadoOperacion.CrearFallo<Reserva>(
                        "La reserva ya no existe. Actualice la lista.", CodigosError.ReservaInexistente);
                }

                bool correo = _correo.EnviarCancelacion(actualizada);
                return ResultadoOperacion.CrearExito(
                    actualizada,
                    correo
                        ? "Reserva cancelada. El horario quedó libre."
                        : "Reserva cancelada. El correo no se pudo enviar." + MotivoCorreo());
            }
            catch (Exception ex)
            {
                ErrorTraducido traducido = ErrorMapper.Traducir(ex, "CancelarReserva");
                return ResultadoOperacion.CrearFallo<Reserva>(traducido.Mensaje, traducido.Codigo);
            }
        }

        public ResultadoOperacion CancelarVarias(IEnumerable<int> idsReserva)
        {
            List<int> ids = idsReserva == null
                ? new List<int>()
                : idsReserva.Distinct().Where(id => id > 0).ToList();

            if (ids.Count == 0)
            {
                return ResultadoOperacion.CrearFallo(
                    "Seleccione al menos una reserva.", CodigosError.ParametrosInvalidos);
            }

            int canceladas = 0;
            List<string> errores = new List<string>();
            foreach (int id in ids)
            {
                ResultadoOperacion<Reserva> resultado = Cancelar(id);
                if (resultado.Exito)
                {
                    canceladas++;
                }
                else
                {
                    errores.Add("Reserva " + id + ": " + resultado.Mensaje);
                }
            }

            if (errores.Count == 0)
            {
                return ResultadoOperacion.CrearExito(
                    "Se cancelaron " + canceladas + " reserva(s).");
            }

            string mensaje = "Se cancelaron " + canceladas + " de " + ids.Count +
                             " reserva(s). " + string.Join(" ", errores);
            return ResultadoOperacion.CrearFallo(
                mensaje, canceladas > 0 ? CodigosError.ErrorInesperado : CodigosError.TransicionNoPermitida);
        }

        public ResultadoOperacion<Reserva> Completar(int idReserva)
        {
            if (!SesionActual.Instancia.HaySesion)
            {
                return ResultadoOperacion.CrearFallo<Reserva>(
                    "La sesión expiró. Inicie sesión de nuevo.", CodigosError.SinSesion);
            }

            if (!SesionActual.Instancia.EsAdministrador)
            {
                return ResultadoOperacion.CrearFallo<Reserva>(
                    "Solo el administrador puede marcar una reserva como completada.",
                    CodigosError.SinPermiso);
            }

            try
            {
                Reserva actualizada = _reservas.Modificar(idReserva, null, "Completada");
                if (actualizada == null)
                {
                    return ResultadoOperacion.CrearFallo<Reserva>(
                        "La reserva ya no existe. Actualice la lista.", CodigosError.ReservaInexistente);
                }

                return ResultadoOperacion.CrearExito(
                    actualizada, "Reserva marcada como completada.");
            }
            catch (Exception ex)
            {
                ErrorTraducido traducido = ErrorMapper.Traducir(ex, "CompletarReserva");
                return ResultadoOperacion.CrearFallo<Reserva>(traducido.Mensaje, traducido.Codigo);
            }
        }

        public ResultadoOperacion<List<RangoDisponibilidad>> ConsultarDisponibilidad(
            int idServicio, DateTime? desde = null, DateTime? hasta = null)
        {
            if (!SesionActual.Instancia.HaySesion)
            {
                return ResultadoOperacion.CrearFallo<List<RangoDisponibilidad>>(
                    "La sesión expiró. Inicie sesión de nuevo.", CodigosError.SinSesion);
            }

            if (idServicio <= 0)
            {
                return ResultadoOperacion.CrearFallo<List<RangoDisponibilidad>>(
                    "Seleccione un servicio.", CodigosError.ParametrosInvalidos);
            }

            if (desde.HasValue && hasta.HasValue && desde.Value.Date > hasta.Value.Date)
            {
                return ResultadoOperacion.CrearFallo<List<RangoDisponibilidad>>(
                    "La fecha inicial no puede ser posterior a la final.",
                    CodigosError.ParametrosInvalidos);
            }

            try
            {
                return ResultadoOperacion.CrearExito(
                    _reservas.ConsultarDisponibilidad(idServicio, desde, hasta));
            }
            catch (Exception ex)
            {
                ErrorTraducido traducido = ErrorMapper.Traducir(ex, "ConsultarDisponibilidad");
                return ResultadoOperacion.CrearFallo<List<RangoDisponibilidad>>(
                    traducido.Mensaje, traducido.Codigo);
            }
        }

        private ResultadoOperacion<Reserva> ObtenerParaOperar(int idReserva)
        {
            if (!SesionActual.Instancia.HaySesion)
            {
                return ResultadoOperacion.CrearFallo<Reserva>(
                    "La sesión expiró. Inicie sesión de nuevo.", CodigosError.SinSesion);
            }

            if (idReserva <= 0)
            {
                return ResultadoOperacion.CrearFallo<Reserva>(
                    "Seleccione una reserva.", CodigosError.ParametrosInvalidos);
            }

            try
            {
                Reserva reserva = _reservas.Listar().FirstOrDefault(r => r.IdReserva == idReserva);
                if (reserva == null)
                {
                    return ResultadoOperacion.CrearFallo<Reserva>(
                        "La reserva ya no existe. Actualice la lista.", CodigosError.ReservaInexistente);
                }

                if (!SesionActual.Instancia.EsAdministrador &&
                    reserva.IdUsuario != SesionActual.Instancia.IdUsuario)
                {
                    return ResultadoOperacion.CrearFallo<Reserva>(
                        "No puede modificar reservas de otro cliente.", CodigosError.NoPropietario);
                }

                return ResultadoOperacion.CrearExito(reserva);
            }
            catch (Exception ex)
            {
                ErrorTraducido traducido = ErrorMapper.Traducir(ex, "BuscarReserva");
                return ResultadoOperacion.CrearFallo<Reserva>(traducido.Mensaje, traducido.Codigo);
            }
        }

        private bool ResolverCliente(int idCliente, out int idResuelto, out string error)
        {
            idResuelto = idCliente;
            error = null;

            if (!SesionActual.Instancia.HaySesion)
            {
                error = "La sesión expiró. Inicie sesión de nuevo.";
                return false;
            }

            if (!SesionActual.Instancia.EsAdministrador)
            {
                idResuelto = SesionActual.Instancia.IdUsuario;
                return true;
            }

            if (idCliente <= 0)
            {
                error = "Seleccione el cliente para la reserva.";
                return false;
            }

            return true;
        }

        private int Compensar(List<Reserva> creadas)
        {
            int fallidas = 0;
            foreach (Reserva reserva in creadas)
            {
                try
                {
                    // Se reutiliza el SP de modificación; no se borra ninguna fila.
                    _reservas.Modificar(reserva.IdReserva, null, "Cancelada");
                }
                catch (Exception ex)
                {
                    fallidas++;
                    Bitacora.Escribir("errores.log",
                        "Compensación fallida para la reserva " + reserva.IdReserva + ": " +
                        ex.Message + Environment.NewLine + ex);
                }
            }

            return fallidas;
        }

        private string MotivoCorreo()
        {
            string motivo = _correo.UltimoError;
            return string.IsNullOrWhiteSpace(motivo) ? string.Empty : " Motivo: " + motivo;
        }
    }
}
