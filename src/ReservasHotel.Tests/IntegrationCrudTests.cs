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
    public class IntegrationCrudTests
    {
        public IntegrationCrudTests()
        {
            SesionActual.Instancia.Cerrar();
        }

        [Fact]
        public void Crud_UsuariosYServicios_ContraSqlServer()
        {
            if (string.IsNullOrWhiteSpace(
                Environment.GetEnvironmentVariable(Configuracion.VariableEntorno)))
            {
                return;
            }

            int idUsuario = 0;
            int idServicio = 0;
            try
            {
                Assert.True(new UsuarioService()
                    .IniciarSesion("admin@gestion.test", "Admin123").Exito);

                string correo = "prueba." + Guid.NewGuid().ToString("N") + "@gestion.test";
                UsuarioService usuarios = new UsuarioService();
                ResultadoOperacion<int> alta = usuarios.RegistrarCliente(
                    "Usuario de Prueba", correo, "Temporal123");

                Assert.True(alta.Exito, alta.Mensaje);
                idUsuario = alta.Datos;

                ResultadoOperacion<List<Usuario>> listado = usuarios.Listar(correo);
                Usuario creado = Assert.Single(listado.Datos);
                Assert.Equal("Cliente", creado.Rol);

                creado.Nombre = "Usuario Actualizado";
                Assert.True(usuarios.ActualizarUsuario(creado).Exito);
                Assert.True(usuarios.CambiarContrasena(idUsuario, "NuevaClave123").Exito);
                Assert.True(usuarios.CambiarEstadoUsuario(idUsuario, false).Exito);

                ResultadoOperacion<Usuario> inactivo =
                    usuarios.IniciarSesion(correo, "NuevaClave123");
                Assert.False(inactivo.Exito);
                Assert.Equal(CodigosError.UsuarioInactivo, inactivo.Codigo);

                Assert.True(usuarios.IniciarSesion("admin@gestion.test", "Admin123").Exito);

                string nombre = "Servicio " + Guid.NewGuid().ToString("N").Substring(0, 8);
                ServicioService servicios = new ServicioService();
                ResultadoOperacion<int> nuevo = servicios.Insertar(new Servicio
                {
                    Nombre = nombre,
                    Descripcion = "Creado por la prueba de integración",
                    Precio = 99.99m,
                    Duracion = 1440,
                    Estado = true
                });

                Assert.True(nuevo.Exito, nuevo.Mensaje);
                idServicio = nuevo.Datos;

                Servicio servicio = servicios.Listar(false).Datos
                    .Single(s => s.IdServicio == idServicio);
                servicio.Precio = 120.50m;
                servicio.Descripcion = "Actualizado";
                Assert.True(servicios.Actualizar(servicio).Exito);

                Assert.True(servicios.CambiarEstado(idServicio, false).Exito);
                Assert.True(servicios.Eliminar(idServicio).Exito);
                idServicio = 0;
            }
            finally
            {
                LimpiarUsuario(idUsuario);
                LimpiarServicio(idServicio);
                SesionActual.Instancia.Cerrar();
            }
        }

        private static void LimpiarUsuario(int id)
        {
            Ejecutar("DELETE FROM dbo.Usuarios WHERE IdUsuario = @Id", id);
        }

        private static void LimpiarServicio(int id)
        {
            Ejecutar("DELETE FROM dbo.Servicios WHERE IdServicio = @Id", id);
        }

        private static void Ejecutar(string sql, int id)
        {
            if (id <= 0)
            {
                return;
            }

            try
            {
                using (SqlConnection conexion = Conexion.Crear())
                using (SqlCommand comando = conexion.CreateCommand())
                {
                    comando.CommandText = sql;
                    comando.Parameters.Add(new SqlParameter("@Id", id));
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
