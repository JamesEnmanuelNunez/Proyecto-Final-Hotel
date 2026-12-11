using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using ReservasHotel.Entities;

namespace ReservasHotel.DAL.Repositorios
{
    public sealed class ServicioRepository : RepositorioBase, IServicioRepository
    {
        public List<Servicio> Listar(bool soloActivos = false)
        {
            return Ejecutar("dbo.sp_ListarServicios", comando =>
            {
                comando.Parameters.Add(Parametro("@SoloActivos", SqlDbType.Bit, soloActivos));
                return LeerLista(comando, MapearServicio);
            });
        }

        public int Insertar(Servicio servicio)
        {
            return Ejecutar("dbo.sp_InsertarServicio", comando =>
            {
                AgregarDatos(comando, servicio);
                SqlParameter id = ParametroSalida("@IdServicio", SqlDbType.Int);
                comando.Parameters.Add(id);
                EjecutarNoConsulta(comando);
                return Convert.ToInt32(id.Value);
            });
        }

        public void Actualizar(Servicio servicio)
        {
            Ejecutar("dbo.sp_ActualizarServicio", comando =>
            {
                comando.Parameters.Add(Parametro("@IdServicio", SqlDbType.Int, servicio.IdServicio));
                AgregarDatos(comando, servicio);
                return EjecutarNoConsulta(comando);
            });
        }

        public void CambiarEstado(int idServicio, bool estado)
        {
            Ejecutar("dbo.sp_CambiarEstadoServicio", comando =>
            {
                comando.Parameters.Add(Parametro("@IdServicio", SqlDbType.Int, idServicio));
                comando.Parameters.Add(Parametro("@Estado", SqlDbType.Bit, estado));
                return EjecutarNoConsulta(comando);
            });
        }

        public void Eliminar(int idServicio)
        {
            Ejecutar("dbo.sp_EliminarServicio", comando =>
            {
                comando.Parameters.Add(Parametro("@IdServicio", SqlDbType.Int, idServicio));
                return EjecutarNoConsulta(comando);
            });
        }

        private static void AgregarDatos(SqlCommand comando, Servicio servicio)
        {
            comando.Parameters.Add(Parametro("@Nombre", SqlDbType.NVarChar, 100, servicio.Nombre));
            comando.Parameters.Add(Parametro("@Descripcion", SqlDbType.NVarChar, 250, servicio.Descripcion));

            SqlParameter precio = Parametro("@Precio", SqlDbType.Decimal, servicio.Precio);
            precio.Precision = 10;
            precio.Scale = 2;
            comando.Parameters.Add(precio);

            comando.Parameters.Add(Parametro("@Duracion", SqlDbType.Int, servicio.Duracion));
            comando.Parameters.Add(Parametro("@Estado", SqlDbType.Bit, servicio.Estado));
        }

        private static Servicio MapearServicio(SqlDataReader lector)
        {
            return new Servicio
            {
                IdServicio = Entero(lector, "IdServicio"),
                Nombre = Texto(lector, "Nombre"),
                Descripcion = Texto(lector, "Descripcion"),
                Precio = Decimal(lector, "Precio"),
                Duracion = Entero(lector, "Duracion"),
                Estado = Booleano(lector, "Estado")
            };
        }
    }
}
