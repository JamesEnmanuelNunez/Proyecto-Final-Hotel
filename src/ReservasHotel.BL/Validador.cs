using System;
using System.Net.Mail;

namespace ReservasHotel.BL
{
    internal static class Validador
    {
        public static string Limpiar(string valor)
        {
            return (valor ?? string.Empty).Trim();
        }

        public static bool CorreoValido(string correo)
        {
            if (string.IsNullOrWhiteSpace(correo))
            {
                return false;
            }

            try
            {
                MailAddress direccion = new MailAddress(correo);
                return string.Equals(direccion.Address, correo.Trim(), StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }

        public static bool RolValido(string rol)
        {
            return rol == "Administrador" || rol == "Cliente";
        }

        public static bool EstadoReservaValido(string estado)
        {
            return estado == "Confirmada" || estado == "Cancelada" || estado == "Completada";
        }
    }
}
