using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using ReservasHotel.BL;
using ReservasHotel.Entities;
using Xunit;

namespace ReservasHotel.Tests
{
    public class BackendTests
    {
        public BackendTests()
        {
            SesionActual.Instancia.Cerrar();
        }

        [Fact]
        public void Hash_CoincideConLosHashesDeLaSemilla()
        {
            Assert.Equal(
                "3B612C75A7B5048A435FB6EC81E52FF92D6D795A8B5A9C17070F6A63C97A53B2",
                HashService.Hash("Admin123"));
            Assert.Equal(
                "34E422278EA745B5D87BA6592F0EA3FE32A2EB7593F5960AC72D7094FB121F3D",
                HashService.Hash("Cliente123"));
        }

        [Fact]
        public void Login_UsuarioInactivo_NoAbreSesion()
        {
            FakeUsuarioRepository repositorio = new FakeUsuarioRepository
            {
                UsuarioLogin = new Usuario
                {
                    IdUsuario = 8,
                    Nombre = "Inactivo",
                    Correo = "inactivo@gestion.test",
                    Rol = "Cliente",
                    Estado = false
                }
            };

            ResultadoOperacion<Usuario> resultado =
                new UsuarioService(repositorio).IniciarSesion("inactivo@gestion.test", "Clave123");

            Assert.False(resultado.Exito);
            Assert.Equal(CodigosError.UsuarioInactivo, resultado.Codigo);
            Assert.False(SesionActual.Instancia.HaySesion);
        }

        [Fact]
        public void Login_CredencialesInvalidas_DevuelveErrorControlado()
        {
            ResultadoOperacion<Usuario> resultado =
                new UsuarioService(new FakeUsuarioRepository())
                    .IniciarSesion("admin@gestion.test", "incorrecta");

            Assert.False(resultado.Exito);
            Assert.Equal(CodigosError.CredencialesInvalidas, resultado.Codigo);
        }

        [Fact]
        public void ListarReservas_ClienteSiempreFiltraPorSuPropioId()
        {
            IniciarSesionCliente(2);
            FakeReservaRepository reservas = new FakeReservaRepository
            {
                ListarHandler = (usuario, servicio, estado, futuras) => new List<Reserva>()
            };

            ResultadoOperacion<List<Reserva>> resultado =
                new ReservaService(reservas, ServicioDeNoche(), new FakeCorreoService()).Listar();

            Assert.True(resultado.Exito);
            Assert.Equal(2, reservas.UltimoUsuarioListado);
        }

        [Fact]
        public void Servicio_ClienteNoPuedeInsertar()
        {
            IniciarSesionCliente(2);
            FakeServicioRepository repositorio = new FakeServicioRepository();

            ResultadoOperacion<int> resultado = new ServicioService(repositorio).Insertar(
                new Servicio { Nombre = "Suite", Precio = 100m, Duracion = 1440, Estado = true });

            Assert.False(resultado.Exito);
            Assert.Equal(CodigosError.SinPermiso, resultado.Codigo);
            Assert.False(repositorio.InsertarLlamado);
        }

        [Fact]
        public void RegistrarEstadia_CompensaLaNocheAnteriorSiFallaLaSiguiente()
        {
            IniciarSesionCliente(2);
            int llamadas = 0;
            DateTime entrada = DateTime.Today.AddDays(40);

            FakeReservaRepository reservas = new FakeReservaRepository
            {
                RegistrarHandler = (usuario, servicio, fecha) =>
                {
                    llamadas++;
                    if (llamadas == 1)
                    {
                        Assert.Equal(2, usuario);
                        return new Reserva
                        {
                            IdReserva = 501,
                            IdUsuario = 2,
                            IdServicio = 1,
                            FechaHora = fecha,
                            FechaHoraFin = fecha.AddDays(1),
                            Precio = 150m,
                            Duracion = 1440,
                            Estado = "Confirmada"
                        };
                    }

                    throw new InvalidOperationException("Conflicto simulado.");
                },
                ModificarHandler = (id, fecha, estado) => new Reserva
                {
                    IdReserva = id,
                    Estado = estado
                }
            };

            ResultadoOperacion<ResultadoEstadia> resultado =
                new ReservaService(reservas, ServicioDeNoche(), new FakeCorreoService())
                    .RegistrarEstadia(999, 1, entrada, 2);

            Assert.False(resultado.Exito);
            Tuple<int, DateTime?, string> compensacion = Assert.Single(reservas.Modificaciones);
            Assert.Equal(501, compensacion.Item1);
            Assert.Equal("Cancelada", compensacion.Item3);
            Assert.Contains("No quedó ninguna noche", resultado.Mensaje);
        }

        [Fact]
        public void Cancelar_ClienteNoPuedeModificarUnaReservaAjena()
        {
            IniciarSesionCliente(2);
            FakeReservaRepository reservas = new FakeReservaRepository
            {
                ListarHandler = (usuario, servicio, estado, futuras) => new List<Reserva>
                {
                    new Reserva
                    {
                        IdReserva = 77,
                        IdUsuario = 9,
                        Estado = "Confirmada"
                    }
                }
            };

            ResultadoOperacion<Reserva> resultado =
                new ReservaService(reservas, ServicioDeNoche(), new FakeCorreoService())
                    .Cancelar(77);

            Assert.False(resultado.Exito);
            Assert.Equal(CodigosError.NoPropietario, resultado.Codigo);
            Assert.Empty(reservas.Modificaciones);
        }

        [Fact]
        public void Reporte_CalculaIndicadoresSobreElMismoDataTableYFuerzaCliente()
        {
            IniciarSesionCliente(2);
            DataTable tabla = TablaReporte();
            FakeReservaRepository reservas = new FakeReservaRepository
            {
                ReporteHandler = (usuario, desde, hasta, estado) => tabla
            };

            ResultadoOperacion<ReporteHotel> resultado =
                new ReporteService(reservas).Consultar(99, DateTime.Today.AddDays(-30),
                    DateTime.Today.AddDays(30), null);

            Assert.True(resultado.Exito);
            Assert.Equal(2, reservas.UltimoUsuarioReporte);
            Assert.Equal(2, resultado.Datos.Resumen.Total);
            Assert.Equal(1, resultado.Datos.Resumen.Canceladas);
            Assert.Equal(50m, resultado.Datos.Resumen.PorcentajeCancelacion);
            Assert.Equal(150m, resultado.Datos.Resumen.Ingresos);
            Assert.Equal(1, resultado.Datos.Resumen.NochesVendidas);
            Assert.Equal(3, resultado.Datos.ReservasPorEstado.Count);
        }

        [Fact]
        public void Completar_SoloLoPuedeHacerElAdministrador()
        {
            IniciarSesionCliente(2);
            FakeReservaRepository reservas = new FakeReservaRepository();

            ResultadoOperacion<Reserva> resultado =
                new ReservaService(reservas, ServicioDeNoche(), new FakeCorreoService())
                    .Completar(5);

            Assert.False(resultado.Exito);
            Assert.Equal(CodigosError.SinPermiso, resultado.Codigo);
            Assert.Empty(reservas.Modificaciones);
        }

        private static FakeServicioRepository ServicioDeNoche()
        {
            return new FakeServicioRepository
            {
                Servicios = new List<Servicio>
                {
                    new Servicio
                    {
                        IdServicio = 1,
                        Nombre = "Suite Junior",
                        Precio = 150m,
                        Duracion = 1440,
                        Estado = true
                    }
                }
            };
        }

        private static void IniciarSesionCliente(int id)
        {
            SesionActual.Instancia.Iniciar(new Usuario
            {
                IdUsuario = id,
                Nombre = "Cliente Prueba",
                Correo = "cliente@gestion.test",
                Rol = "Cliente",
                Estado = true
            });
        }

        private static DataTable TablaReporte()
        {
            DataTable tabla = new DataTable();
            tabla.Columns.Add("IdReserva", typeof(int));
            tabla.Columns.Add("FechaHora", typeof(DateTime));
            tabla.Columns.Add("FechaHoraFin", typeof(DateTime));
            tabla.Columns.Add("IdUsuario", typeof(int));
            tabla.Columns.Add("Cliente", typeof(string));
            tabla.Columns.Add("Correo", typeof(string));
            tabla.Columns.Add("Rol", typeof(string));
            tabla.Columns.Add("IdServicio", typeof(int));
            tabla.Columns.Add("Servicio", typeof(string));
            tabla.Columns.Add("Precio", typeof(decimal));
            tabla.Columns.Add("Duracion", typeof(int));
            tabla.Columns.Add("Estado", typeof(string));
            tabla.Columns.Add("Ingreso", typeof(decimal));

            DateTime hoy = DateTime.Today;
            tabla.Rows.Add(1, hoy.AddDays(2), hoy.AddDays(3), 2, "Ana", "ana@test.com",
                "Cliente", 1, "Suite Junior", 150m, 1440, "Confirmada", 150m);
            tabla.Rows.Add(2, hoy.AddDays(4), hoy.AddDays(5), 2, "Ana", "ana@test.com",
                "Cliente", 1, "Suite Junior", 150m, 1440, "Cancelada", 0m);

            return tabla;
        }
    }
}
