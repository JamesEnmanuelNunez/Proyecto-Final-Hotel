using System;
using System.IO;
using System.Text;

namespace ReservasHotel.BL
{
    internal static class Bitacora
    {
        private const string VariableDirectorio = "RESERVAS_HOTEL_LOG_DIR";

        public static void Escribir(string archivo, string mensaje)
        {
            try
            {
                string variable = Environment.GetEnvironmentVariable(VariableDirectorio);
                string directorio = string.IsNullOrWhiteSpace(variable)
                    ? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs")
                    : variable;

                Directory.CreateDirectory(directorio);
                string ruta = Path.Combine(directorio, archivo);
                string linea = string.Format(
                    "{0:yyyy-MM-dd HH:mm:ss} | {1}{2}",
                    DateTime.Now,
                    mensaje,
                    Environment.NewLine);

                File.AppendAllText(ruta, linea, Encoding.UTF8);
            }
            catch
            {
                // El registro nunca debe tumbar una operación válida.
            }
        }
    }
}
