using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

namespace ReservasHotel.UI
{
    /// <summary>
    /// Preferencias locales del usuario. Solo se guarda el correo recordado; nunca la contraseña.
    /// </summary>
    internal static class Preferencias
    {
        private const string NombreCarpeta = "ReservasHotel";
        private const string NombreArchivo = "correo-recordado.txt";

        public static string LeerCorreoRecordado()
        {
            try
            {
                string ruta = RutaArchivo();
                if (!File.Exists(ruta))
                {
                    return null;
                }

                string correo = File.ReadAllText(ruta).Trim();
                return correo.Length == 0 ? null : correo;
            }
            catch (Exception ex)
            {
                // Una preferencia ilegible nunca debe impedir el inicio de sesión.
                Debug.WriteLine("No se pudo leer el correo recordado: " + ex.Message);
                return null;
            }
        }

        public static void GuardarCorreo(string correo)
        {
            try
            {
                string ruta = RutaArchivo();
                string carpeta = Path.GetDirectoryName(ruta);
                if (!string.IsNullOrEmpty(carpeta))
                {
                    Directory.CreateDirectory(carpeta);
                }

                File.WriteAllText(ruta, correo ?? string.Empty);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("No se pudo guardar el correo recordado: " + ex.Message);
            }
        }

        public static void OlvidarCorreo()
        {
            try
            {
                string ruta = RutaArchivo();
                if (File.Exists(ruta))
                {
                    File.Delete(ruta);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("No se pudo borrar el correo recordado: " + ex.Message);
            }
        }

        private static string RutaArchivo()
        {
            string datos = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            return Path.Combine(datos, NombreCarpeta, NombreArchivo);
        }
    }
}
