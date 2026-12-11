using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using ReservasHotel.BL;
using ReservasHotel.DAL;
using ReservasHotel.Entities;
using Xunit;

namespace ReservasHotel.Tests
{
    public class IntegrationTests
    {
        public IntegrationTests()
        {
            SesionActual.Instancia.Cerrar();
        }

        [Fact]
        public void FlujoCompleto_LoginReservaChoqueCancelacionYReporte()
        {
            if (string.IsNullOrWhiteSpace(
                Environment.GetEnvironmentVariable(Configuracion.VariableEntorno)))
            {
                return; // Prueba de integración opcional: requiere RESERVAS_HOTEL_CONNECTION.
            }

            List<int> creadas = new List<int>();
            try
            {
                ResultadoOperacion<Usuario> acceso =
                    new UsuarioService().IniciarSesion("admin@gestion.test", "Admin123");

                Assert.True(acceso.Exito, acceso.Mensaje);
                Assert.True(acceso.Datos.EsAdministrador);
                Assert.True(SesionActual.Instancia.HaySesion);

                ResultadoOperacion<List<Servicio>> servicios =
                    new ServicioService().Listar(false);
                Assert.True(servicios.Exito, servicios.Mensaje);
                Assert.True(servicios.Datos.Count >= 3);

                Servicio habitacion = servicios.Datos
                    .First(s => s.Estado && s.Duracion == 1440);
                DateTime entrada = DateTime.Today.AddDays(200);
                ReservaService reservas = new ReservaService();

                // La reserva debe quedar guardada aunque el SMTP no esté configurado.
                ResultadoOperacion<ResultadoEstadia> estadia =
                    reservas.RegistrarEstadia(acceso.Datos.IdUsuario, habitacion.IdServicio,
                        entrada, 2);

                Assert.True(estadia.Exito, estadia.Mensaje);
                Assert.Equal(2, estadia.Datos.Noches);
                creadas.AddRange(estadia.Datos.Reservas.Select(r => r.IdReserva));

                ResultadoOperacion<ResultadoEstadia> choque =
                    reservas.RegistrarEstadia(acceso.Datos.IdUsuario, habitacion.IdServicio,
                        entrada, 1);

                Assert.False(choque.Exito);
                Assert.Equal(CodigosError.RangoOcupado, choque.Codigo);

                ResultadoOperacion cancelacion = reservas.CancelarVarias(creadas);
                Assert.True(cancelacion.Exito, cancelacion.Mensaje);

                ResultadoOperacion<ReporteHotel> reporte =
                    new ReporteService().Consultar(acceso.Datos.IdUsuario,
                        entrada, entrada.AddDays(2), null);

                Assert.True(reporte.Exito, reporte.Mensaje);
                Assert.True(reporte.Datos.Resumen.Total >= 2);
                Assert.Equal(3, reporte.Datos.ReservasPorEstado.Count);
            }
            finally
            {
                Limpiar(creadas);
                SesionActual.Instancia.Cerrar();
            }
        }

        private static void Limpiar(List<int> ids)
        {
            if (ids.Count == 0)
            {
                return;
            }

            try
            {
                using (SqlConnection conexion = Conexion.Crear())
                using (SqlCommand comando = conexion.CreateCommand())
                {
                    string parametros = string.Join(",",
                        ids.Select((id, i) => "@p" + i));
                    comando.CommandText = "DELETE FROM dbo.Reservas WHERE IdReserva IN (" +
                                          parametros + ")";

                    for (int i = 0; i < ids.Count; i++)
                    {
                        comando.Parameters.Add(new SqlParameter("@p" + i, ids[i]));
                    }

                    conexion.Open();
                    comando.ExecuteNonQuery();
                }
            }
            catch
            {
                // La limpieza no debe ocultar el resultado de la prueba.
            }
        }
    }
}
