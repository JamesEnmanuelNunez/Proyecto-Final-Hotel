using System.Data.SqlClient;

namespace ReservasHotel.DAL
{
    /// <summary>
    /// Fábrica de conexiones. Cada operación abre y cierra su propia conexión.
    /// </summary>
    public static class Conexion
    {
        public static SqlConnection Crear()
        {
            return new SqlConnection(Configuracion.Instancia.CadenaConexion);
        }
    }
}
