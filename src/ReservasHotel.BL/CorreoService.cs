using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Net.Sockets;
using System.Text;
using ReservasHotel.Entities;

namespace ReservasHotel.BL
{
    /// <summary>
    /// Notificaciones SMTP. Un fallo de correo se registra y devuelve false,
    /// pero nunca revierte la operación de reserva (RN-18).
    /// </summary>
    public class CorreoService : ICorreoService
    {
        public string UltimoError { get; private set; } = string.Empty;

        public bool EnviarConfirmacion(IReadOnlyList<Reserva> reservas)
        {
            if (reservas == null || reservas.Count == 0)
            {
                return false;
            }

            Reserva primera = reservas[0];
            int noches = reservas.Count;
            decimal total = 0m;
            DateTime salida = primera.FechaHoraFin;
            StringBuilder filas = new StringBuilder();

            foreach (Reserva reserva in reservas)
            {
                total += reserva.Precio;
                if (reserva.FechaHoraFin > salida)
                {
                    salida = reserva.FechaHoraFin;
                }

                filas.Append("<tr><td>").Append(Html(reserva.FechaHora.ToString("dd/MM/yyyy HH:mm")))
                     .Append("</td><td>").Append(Html(reserva.FechaHoraFin.ToString("dd/MM/yyyy HH:mm")))
                     .Append("</td><td>").Append(Html(Moneda(reserva.Precio)))
                     .Append("</td></tr>");
            }

            string asunto = "Reserva confirmada — " + primera.Servicio + " — " +
                            primera.FechaHora.ToString("dd/MM/yyyy");

            string cuerpo = Plantilla(
                "Reserva confirmada",
                primera,
                "Confirmada",
                primera.FechaHora,
                salida,
                noches,
                total,
                filas.ToString());

            return Enviar(primera.Correo, asunto, cuerpo);
        }

        public bool EnviarReprogramacion(Reserva reserva)
        {
            if (reserva == null)
            {
                return false;
            }

            string asunto = "Reserva reprogramada — " + reserva.Servicio + " — " +
                            reserva.FechaHora.ToString("dd/MM/yyyy HH:mm");
            string cuerpo = Plantilla(
                "Reserva reprogramada",
                reserva,
                reserva.Estado,
                reserva.FechaHora,
                reserva.FechaHoraFin,
                1,
                reserva.Precio,
                string.Empty);

            return Enviar(reserva.Correo, asunto, cuerpo);
        }

        public bool EnviarCancelacion(Reserva reserva)
        {
            if (reserva == null)
            {
                return false;
            }

            string asunto = "Reserva cancelada — " + reserva.Servicio + " — " +
                            reserva.FechaHora.ToString("dd/MM/yyyy");
            string cuerpo = Plantilla(
                "Reserva cancelada",
                reserva,
                "Cancelada",
                reserva.FechaHora,
                reserva.FechaHoraFin,
                1,
                0m,
                string.Empty);

            return Enviar(reserva.Correo, asunto, cuerpo);
        }

        private static string Plantilla(string titulo, Reserva reserva, string estado,
            DateTime entrada, DateTime salida, int noches, decimal total, string filas)
        {
            StringBuilder html = new StringBuilder();
            html.Append("<div style=\"font-family:Segoe UI,Arial,sans-serif;color:#1f2937;max-width:640px\">")
                .Append("<h2 style=\"color:#0f766e;margin-bottom:4px\">").Append(Html(titulo)).Append("</h2>")
                .Append("<p>Hola ").Append(Html(reserva.Cliente)).Append(",</p>")
                .Append("<p>Este es el detalle de su reserva en <strong>Claria</strong>.</p>")
                .Append("<table cellpadding=\"8\" cellspacing=\"0\" style=\"border-collapse:collapse;width:100%;font-size:14px\">")
                .Append("<tr><td style=\"background:#f3f4f6;width:40%\"><strong>Servicio</strong></td><td>")
                .Append(Html(reserva.Servicio)).Append("</td></tr>")
                .Append("<tr><td style=\"background:#f3f4f6\"><strong>Entrada</strong></td><td>")
                .Append(Html(entrada.ToString("dd/MM/yyyy HH:mm"))).Append("</td></tr>")
                .Append("<tr><td style=\"background:#f3f4f6\"><strong>Salida</strong></td><td>")
                .Append(Html(salida.ToString("dd/MM/yyyy HH:mm"))).Append("</td></tr>")
                .Append("<tr><td style=\"background:#f3f4f6\"><strong>Duración</strong></td><td>")
                .Append(reserva.Duracion).Append(" minutos</td></tr>")
                .Append("<tr><td style=\"background:#f3f4f6\"><strong>Noches / bloques</strong></td><td>")
                .Append(noches).Append("</td></tr>")
                .Append("<tr><td style=\"background:#f3f4f6\"><strong>Precio por noche</strong></td><td>")
                .Append(Html(Moneda(reserva.Precio))).Append("</td></tr>")
                .Append("<tr><td style=\"background:#f3f4f6\"><strong>Total</strong></td><td>")
                .Append(Html(Moneda(total))).Append("</td></tr>")
                .Append("<tr><td style=\"background:#f3f4f6\"><strong>Estado</strong></td><td>")
                .Append(Html(estado)).Append("</td></tr>")
                .Append("</table>");

            if (!string.IsNullOrEmpty(filas))
            {
                html.Append("<h3 style=\"margin-top:20px\">Detalle por noche</h3>")
                    .Append("<table cellpadding=\"6\" cellspacing=\"0\" style=\"border-collapse:collapse;width:100%;font-size:13px\">")
                    .Append("<tr style=\"background:#0f766e;color:white\"><th align=\"left\">Entrada</th>")
                    .Append("<th align=\"left\">Salida</th><th align=\"left\">Precio</th></tr>")
                    .Append(filas).Append("</table>");
            }

            html.Append("<p style=\"margin-top:20px;color:#6b7280;font-size:12px\">")
                .Append("Correo automático del Sistema de Reservas de Hotel.</p></div>");
            return html.ToString();
        }

        private bool Enviar(string destinatario, string asunto, string cuerpoHtml)
        {
            UltimoError = string.Empty;

            if (string.IsNullOrWhiteSpace(destinatario))
            {
                Bitacora.Escribir("correo.log", "No se envió: la reserva no tiene correo de cliente.");
                UltimoError = "el cliente no tiene correo.";
                return false;
            }

            string host = Configuracion("smtpHost");
            if (string.IsNullOrWhiteSpace(host))
            {
                Bitacora.Escribir("correo.log",
                    "No se envió a " + destinatario + ": smtpHost no está configurado en App.config.");
                UltimoError = "falta smtpHost en la configuración.";
                return false;
            }

            int puerto = 25;
            int.TryParse(Configuracion("smtpPuerto"), out puerto);
            if (puerto <= 0)
            {
                puerto = 25;
            }

            bool ssl;
            bool.TryParse(Configuracion("smtpSsl"), out ssl);

            string usuario = Configuracion("smtpUsuario");
            string clave = Configuracion("smtpClave");
            string remitente = Configuracion("correoRemitente");
            if (string.IsNullOrWhiteSpace(remitente))
            {
                remitente = usuario;
            }

            if (string.IsNullOrWhiteSpace(remitente))
            {
                Bitacora.Escribir("correo.log",
                    "No se envió a " + destinatario + ": falta correoRemitente en App.config.");
                UltimoError = "falta correoRemitente en la configuración.";
                return false;
            }

            try
            {
                using (MailMessage mensaje = new MailMessage())
                using (SmtpClient cliente = new SmtpClient(host, puerto))
                {
                    mensaje.From = new MailAddress(remitente, "Claria Reservas");
                    mensaje.To.Add(destinatario);
                    mensaje.Subject = asunto;
                    mensaje.SubjectEncoding = Encoding.UTF8;
                    mensaje.Body = cuerpoHtml;
                    mensaje.BodyEncoding = Encoding.UTF8;
                    mensaje.IsBodyHtml = true;

                    // Gmail exige TLS 1.2 o superior; se garantiza aunque Windows no lo ofrezca por defecto.
                    ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;

                    cliente.EnableSsl = ssl;
                    cliente.DeliveryMethod = SmtpDeliveryMethod.Network;
                    cliente.Timeout = 10000;

                    if (!string.IsNullOrWhiteSpace(usuario))
                    {
                        cliente.Credentials = new NetworkCredential(usuario, clave);
                    }

                    cliente.Send(mensaje);
                }

                return true;
            }
            catch (Exception ex)
            {
                Bitacora.Escribir("correo.log",
                    "Fallo SMTP a " + destinatario + " usando " + host + ":" + puerto +
                    " ssl=" + ssl + " usuario=" + (string.IsNullOrWhiteSpace(usuario) ? "(ninguno)" : usuario) +
                    ": " + ex.Message + Environment.NewLine + ex);
                UltimoError = Explicar(ex, host, puerto);
                return false;
            }
        }

        private static string Explicar(Exception ex, string host, int puerto)
        {
            // Se decide por el tipo de excepción, no por su texto: los mensajes de .NET
            // salen traducidos según el idioma de Windows.
            bool cerrada = false;
            bool sinConexion = false;
            bool exigeSsl = false;
            bool credenciales = false;

            for (Exception actual = ex; actual != null; actual = actual.InnerException)
            {
                if (actual is SocketException)
                {
                    sinConexion = true;
                }

                WebException web = actual as WebException;
                if (web != null && (web.Status == WebExceptionStatus.ConnectFailure ||
                                    web.Status == WebExceptionStatus.NameResolutionFailure ||
                                    web.Status == WebExceptionStatus.Timeout))
                {
                    sinConexion = true;
                }

                if (actual is IOException)
                {
                    cerrada = true;
                }

                SmtpException smtp = actual as SmtpException;
                if (smtp != null)
                {
                    if (smtp.StatusCode == SmtpStatusCode.MustIssueStartTlsFirst)
                    {
                        exigeSsl = true;
                    }

                    // El texto de las respuestas del servidor (5.7.x) no se traduce.
                    string respuesta = smtp.Message ?? string.Empty;
                    if (respuesta.IndexOf("5.7.0", StringComparison.Ordinal) >= 0 ||
                        respuesta.IndexOf("5.7.8", StringComparison.Ordinal) >= 0 ||
                        respuesta.IndexOf("Authentication", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        respuesta.IndexOf("Username and Password", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        credenciales = true;
                    }
                }
            }

            if (credenciales)
            {
                return "el servidor rechazó el usuario o la contraseña de aplicación.";
            }

            if (exigeSsl)
            {
                return "el servidor exige conexión segura: ponga smtpSsl en true.";
            }

            if (sinConexion)
            {
                return "no se pudo conectar a " + host + ":" + puerto + ".";
            }

            if (cerrada)
            {
                return "el servidor " + host + ":" + puerto + " cerró la conexión. Verifique el puerto (587 con " +
                       "smtpSsl=true) y que ningún antivirus o firewall esté inspeccionando el correo.";
            }

            return ex.Message;
        }

        private static string Configuracion(string clave)
        {
            string valor = ConfigurationManager.AppSettings[clave];
            return (valor ?? string.Empty).Trim();
        }

        private static string Moneda(decimal valor)
        {
            return "RD$ " + valor.ToString("N2", CultureInfo.InvariantCulture);
        }

        private static string Html(string valor)
        {
            return WebUtility.HtmlEncode(valor ?? string.Empty);
        }
    }
}
