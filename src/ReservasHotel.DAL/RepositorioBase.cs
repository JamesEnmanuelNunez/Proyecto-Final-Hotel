using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace ReservasHotel.DAL
{
    /// <summary>
    /// Utilidades comunes de la capa de datos. Todas las llamadas usan
    /// CommandType.StoredProcedure y SqlParameter con tipo explícito.
    /// </summary>
    public abstract class RepositorioBase
    {
        protected T Ejecutar<T>(string procedimiento, Func<SqlCommand, T> operacion)
        {
            using (SqlConnection conexion = Conexion.Crear())
            using (SqlCommand comando = conexion.CreateCommand())
            {
                comando.CommandType = CommandType.StoredProcedure;
                comando.CommandText = procedimiento;
                comando.CommandTimeout = 30;
                conexion.Open();
                return operacion(comando);
            }
        }

        protected static SqlParameter Parametro(string nombre, SqlDbType tipo, object valor)
        {
            return new SqlParameter(nombre, tipo)
            {
                Value = valor ?? DBNull.Value
            };
        }

        protected static SqlParameter Parametro(string nombre, SqlDbType tipo, int tamano, object valor)
        {
            return new SqlParameter(nombre, tipo, tamano)
            {
                Value = valor ?? DBNull.Value
            };
        }

        protected static SqlParameter ParametroSalida(string nombre, SqlDbType tipo)
        {
            return new SqlParameter(nombre, tipo)
            {
                Direction = ParameterDirection.Output
            };
        }

        protected static List<T> LeerLista<T>(SqlCommand comando, Func<SqlDataReader, T> mapa)
        {
            List<T> lista = new List<T>();
            using (SqlDataReader lector = comando.ExecuteReader())
            {
                while (lector.Read())
                {
                    lista.Add(mapa(lector));
                }
            }

            return lista;
        }

        protected static T LeerUno<T>(SqlCommand comando, Func<SqlDataReader, T> mapa)
            where T : class
        {
            using (SqlDataReader lector = comando.ExecuteReader())
            {
                return lector.Read() ? mapa(lector) : null;
            }
        }

        protected static DataTable LeerTabla(SqlCommand comando)
        {
            DataTable tabla = new DataTable();
            using (SqlDataReader lector = comando.ExecuteReader())
            {
                tabla.Load(lector);
            }

            return tabla;
        }

        protected static int EjecutarNoConsulta(SqlCommand comando)
        {
            return comando.ExecuteNonQuery();
        }

        protected static string Texto(SqlDataReader lector, string columna)
        {
            object valor = lector[columna];
            return valor == DBNull.Value ? string.Empty : Convert.ToString(valor);
        }

        protected static decimal Decimal(SqlDataReader lector, string columna)
        {
            object valor = lector[columna];
            return valor == DBNull.Value ? 0m : Convert.ToDecimal(valor);
        }

        protected static int Entero(SqlDataReader lector, string columna)
        {
            object valor = lector[columna];
            return valor == DBNull.Value ? 0 : Convert.ToInt32(valor);
        }

        protected static bool Booleano(SqlDataReader lector, string columna)
        {
            object valor = lector[columna];
            return valor != DBNull.Value && Convert.ToBoolean(valor);
        }

        protected static DateTime Fecha(SqlDataReader lector, string columna)
        {
            object valor = lector[columna];
            return valor == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(valor);
        }
    }
}
