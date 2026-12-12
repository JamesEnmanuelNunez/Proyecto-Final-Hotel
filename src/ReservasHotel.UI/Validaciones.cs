using System;
using System.Net.Mail;

namespace ReservasHotel.UI
{
    /// <summary>
    /// Comprobaciones de presentación que no sustituyen a las de la capa de negocio.
    /// </summary>
    internal static class Validaciones
    {
        public static bool CorreoValido(string correo)
        {
            if (string.IsNullOrWhiteSpace(correo))
            {
                return false;
            }

            try
            {
                MailAddress direccion = new MailAddress(correo);
                return string.Equals(direccion.Address, correo.Trim(),
                    StringComparison.OrdinalIgnoreCase);
            }
            catch (FormatException)
            {
                return false;
            }
            catch (ArgumentException)
            {
                return false;
            }
        }
    }
}
