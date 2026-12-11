using System;
using System.Security.Cryptography;
using System.Text;

namespace ReservasHotel.BL
{
    public static class HashService
    {
        /// <summary>
        /// SHA-256 sobre UTF-8 en hexadecimal MAYÚSCULAS, igual que
        /// CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', ...), 2) en SQL Server.
        /// </summary>
        public static string Hash(string contrasena)
        {
            if (contrasena == null)
            {
                throw new ArgumentNullException(nameof(contrasena));
            }

            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(contrasena);
                return BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-", string.Empty);
            }
        }
    }
}
