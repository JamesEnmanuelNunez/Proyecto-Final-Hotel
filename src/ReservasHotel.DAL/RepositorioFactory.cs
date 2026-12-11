using ReservasHotel.DAL.Repositorios;

namespace ReservasHotel.DAL
{
    /// <summary>
    /// Factory: único punto de creación de repositorios.
    /// </summary>
    public static class RepositorioFactory
    {
        public static IUsuarioRepository CrearUsuarioRepository()
        {
            return new UsuarioRepository();
        }

        public static IServicioRepository CrearServicioRepository()
        {
            return new ServicioRepository();
        }

        public static IReservaRepository CrearReservaRepository()
        {
            return new ReservaRepository();
        }
    }
}
