using System;
using System.Configuration;

namespace ReservasHotel.DAL
{
    /// <summary>
    /// Singleton de configuración: la cadena de conexión se lee una sola vez.
    /// No mantiene ninguna conexión abierta.
    /// </summary>
    public sealed class Configuracion
    {
        public const string NombreCadenaConexion = "ReservasHotel";
        public const string VariableEntorno = "RESERVAS_HOTEL_CONNECTION";

        private static readonly Lazy<Configuracion> InstanciaLazy =
            new Lazy<Configuracion>(() => new Configuracion());

        private Configuracion()
        {
            CadenaConexion = LeerCadenaConexion();
        }

        public static Configuracion Instancia
        {
            get { return InstanciaLazy.Value; }
        }

        public string CadenaConexion { get; private set; }

        private static string LeerCadenaConexion()
        {
            string variable = Environment.GetEnvironmentVariable(VariableEntorno);
            if (!string.IsNullOrWhiteSpace(variable))
            {
                return variable.Trim();
            }

            ConnectionStringSettings configurada =
                ConfigurationManager.ConnectionStrings[NombreCadenaConexion];

            if (configurada == null || string.IsNullOrWhiteSpace(configurada.ConnectionString))
            {
                throw new InvalidOperationException(
                    "No se encontró la cadena de conexión '" + NombreCadenaConexion +
                    "' en App.config. Agregue <connectionStrings> al proyecto UI.");
            }

            return configurada.ConnectionString.Trim();
        }
    }
}
