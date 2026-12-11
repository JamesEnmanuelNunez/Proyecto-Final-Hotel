using System;
using System.Data.SqlClient;
using ReservasHotel.Entities;

namespace ReservasHotel.BL
{
    internal sealed class ErrorTraducido
    {
        public ErrorTraducido(string mensaje, int codigo)
        {
            Mensaje = mensaje;
            Codigo = codigo;
        }

        public string Mensaje { get; private set; }

        public int Codigo { get; private set; }
    }

    internal static class ErrorMapper
    {
        public static ErrorTraducido Traducir(Exception excepcion, string contexto)
        {
            SqlException sql = excepcion as SqlException;
            if (sql != null)
            {
                switch (sql.Number)
                {
                    case CodigosError.ServicioInactivo:
                        return new ErrorTraducido("Esa habitación está fuera de servicio.", CodigosError.ServicioInactivo);
                    case CodigosError.DatoObligatorio:
                        return new ErrorTraducido("Complete los campos marcados.", CodigosError.DatoObligatorio);
                    case CodigosError.FechaPasada:
                        return new ErrorTraducido("No puede reservar en una fecha u hora que ya pasó.", CodigosError.FechaPasada);
                    case CodigosError.ServicioInexistente:
                        return new ErrorTraducido("La habitación seleccionada no existe.", CodigosError.ServicioInexistente);
                    case CodigosError.RangoOcupado:
                        return new ErrorTraducido("Esa habitación ya está ocupada en esas fechas.", CodigosError.RangoOcupado);
                    case CodigosError.ReservaInexistente:
                        return new ErrorTraducido("La reserva ya no existe. Actualice la lista.", CodigosError.ReservaInexistente);
                    case CodigosError.ValorNoPermitido:
                        return new ErrorTraducido("Valor no permitido.", CodigosError.ValorNoPermitido);
                    case CodigosError.TransicionNoPermitida:
                        return new ErrorTraducido("Esa reserva no se puede modificar en su estado actual.", CodigosError.TransicionNoPermitida);
                    case CodigosError.CorreoDuplicado:
                        return new ErrorTraducido("Ya hay un usuario con ese correo.", CodigosError.CorreoDuplicado);
                    case CodigosError.ServicioConReservas:
                        return new ErrorTraducido("Tiene reservas: desactívela en lugar de eliminarla.", CodigosError.ServicioConReservas);
                    case CodigosError.UsuarioInactivo:
                        return new ErrorTraducido("El usuario está inactivo.", CodigosError.UsuarioInactivo);
                    case CodigosError.CredencialesInvalidas:
                        return new ErrorTraducido("Correo o contraseña incorrectos.", CodigosError.CredencialesInvalidas);
                    case CodigosError.DuracionConReservas:
                        return new ErrorTraducido("La habitación tiene reservas: no se puede cambiar su duración.", CodigosError.DuracionConReservas);
                    case -2:
                        Bitacora.Escribir("errores.log", contexto + " timeout: " + sql.Message);
                        return new ErrorTraducido("El servidor tardó demasiado en responder. Intente de nuevo.", CodigosError.ErrorInesperado);
                    case 2601:
                    case 2627:
                        return new ErrorTraducido("Ya existe un registro con esos datos.", CodigosError.CorreoDuplicado);
                }

                Bitacora.Escribir("errores.log",
                    contexto + " SQL " + sql.Number + ": " + sql.Message + Environment.NewLine + sql);
            }
            else
            {
                Bitacora.Escribir("errores.log",
                    contexto + ": " + excepcion.Message + Environment.NewLine + excepcion);
            }

            return new ErrorTraducido(
                "Ocurrió un error inesperado. Intente de nuevo.",
                CodigosError.ErrorInesperado);
        }
    }
}
