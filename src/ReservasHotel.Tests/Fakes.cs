using System;
using System.Collections.Generic;
using System.Data;
using ReservasHotel.BL;
using ReservasHotel.DAL;
using ReservasHotel.Entities;

namespace ReservasHotel.Tests
{
    internal sealed class FakeUsuarioRepository : IUsuarioRepository
    {
        public Usuario UsuarioLogin { get; set; }

        public List<Usuario> Usuarios { get; set; } = new List<Usuario>();

        public Usuario Autenticar(string correo, string hash)
        {
            return UsuarioLogin;
        }

        public int Registrar(Usuario usuario, string hash)
        {
            return 10;
        }

        public int RegistrarCliente(Usuario usuario, string hash)
        {
            return 11;
        }

        public void Actualizar(Usuario usuario)
        {
        }

        public void CambiarContrasena(int idUsuario, string hashNuevo)
        {
        }

        public List<Usuario> Listar(string filtro = null, string rol = null, bool? estado = null)
        {
            return Usuarios;
        }
    }

    internal sealed class FakeServicioRepository : IServicioRepository
    {
        public List<Servicio> Servicios { get; set; } = new List<Servicio>();

        public bool InsertarLlamado { get; private set; }

        public List<Servicio> Listar(bool soloActivos = false)
        {
            return Servicios;
        }

        public int Insertar(Servicio servicio)
        {
            InsertarLlamado = true;
            return 20;
        }

        public void Actualizar(Servicio servicio)
        {
        }

        public void CambiarEstado(int idServicio, bool estado)
        {
        }

        public void Eliminar(int idServicio)
        {
        }
    }

    internal sealed class FakeReservaRepository : IReservaRepository
    {
        public Func<int, int, DateTime, Reserva> RegistrarHandler { get; set; }

        public Func<int, DateTime?, string, Reserva> ModificarHandler { get; set; }

        public Func<int?, int?, string, bool, List<Reserva>> ListarHandler { get; set; }

        public Func<int?, DateTime?, DateTime?, string, DataTable> ReporteHandler { get; set; }

        public int? UltimoUsuarioListado { get; private set; }

        public int? UltimoUsuarioReporte { get; private set; }

        public List<Tuple<int, DateTime?, string>> Modificaciones { get; } =
            new List<Tuple<int, DateTime?, string>>();

        public Reserva Registrar(int idUsuario, int idServicio, DateTime fechaHora)
        {
            if (RegistrarHandler == null)
            {
                throw new InvalidOperationException("RegistrarHandler no configurado.");
            }

            return RegistrarHandler(idUsuario, idServicio, fechaHora);
        }

        public Reserva Modificar(int idReserva, DateTime? nuevaFechaHora, string nuevoEstado)
        {
            Modificaciones.Add(Tuple.Create(idReserva, nuevaFechaHora, nuevoEstado));
            if (ModificarHandler == null)
            {
                throw new InvalidOperationException("ModificarHandler no configurado.");
            }

            return ModificarHandler(idReserva, nuevaFechaHora, nuevoEstado);
        }

        public List<Reserva> Listar(int? idUsuario = null, int? idServicio = null,
            string estado = null, bool soloFuturas = false)
        {
            UltimoUsuarioListado = idUsuario;
            return ListarHandler == null
                ? new List<Reserva>()
                : ListarHandler(idUsuario, idServicio, estado, soloFuturas);
        }

        public DataTable Reporte(int? idUsuario, DateTime? fechaInicio, DateTime? fechaFin, string estado)
        {
            UltimoUsuarioReporte = idUsuario;
            return ReporteHandler(idUsuario, fechaInicio, fechaFin, estado);
        }

        public List<RangoDisponibilidad> ConsultarDisponibilidad(int idServicio,
            DateTime? desde = null, DateTime? hasta = null)
        {
            return new List<RangoDisponibilidad>();
        }
    }

    internal sealed class FakeCorreoService : ICorreoService
    {
        public bool Resultado { get; set; } = true;

        public string UltimoError => Resultado ? string.Empty : "error simulado.";

        public int Confirmaciones { get; private set; }

        public bool EnviarConfirmacion(IReadOnlyList<Reserva> reservas)
        {
            Confirmaciones++;
            return Resultado;
        }

        public bool EnviarReprogramacion(Reserva reserva)
        {
            return Resultado;
        }

        public bool EnviarCancelacion(Reserva reserva)
        {
            return Resultado;
        }
    }
}
