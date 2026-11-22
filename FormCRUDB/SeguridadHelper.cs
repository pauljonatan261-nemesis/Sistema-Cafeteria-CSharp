using System;
using System.Security.Cryptography;

namespace FormCRUDB
{
    public static class SeguridadHelper
    {
        private const int TamanoSalt = 16;      // 128 bits
        private const int TamanoHash = 32;      // 256 bits
        private const int Iteraciones = 10000;

        /// <summary>
        /// Genera un hash seguro con salt aleatorio en formato Base64(Salt):Base64(Hash).
        /// </summary>
        public static string GenerarHashPassword(string passwordPlano)
        {
            byte[] salt = new byte[TamanoSalt];
            using (var rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(salt);
            }

            using (var pbkdf2 = new Rfc2898DeriveBytes(passwordPlano, salt, Iteraciones))
            {
                byte[] hash = pbkdf2.GetBytes(TamanoHash);
                return $"{Convert.ToBase64String(salt)}:{Convert.ToBase64String(hash)}";
            }
        }

        /// <summary>
        /// Verifica una contraseña en texto plano contra el valor almacenado en SQL Server.
        /// </summary>
        public static bool VerificarPassword(string passwordPlano, string hashAlmacenado)
        {
            if (string.IsNullOrWhiteSpace(passwordPlano) || string.IsNullOrWhiteSpace(hashAlmacenado))
                return false;

            string[] partes = hashAlmacenado.Split(':');
            if (partes.Length != 2)
                return false;

            try
            {
                byte[] salt = Convert.FromBase64String(partes[0]);
                byte[] hashEsperado = Convert.FromBase64String(partes[1]);

                using (var pbkdf2 = new Rfc2898DeriveBytes(passwordPlano, salt, Iteraciones))
                {
                    byte[] hashCalculado = pbkdf2.GetBytes(hashEsperado.Length);
                    return CompararEnTiempoConstante(hashEsperado, hashCalculado);
                }
            }
            catch
            {
                return false;
            }
        }

        private static bool CompararEnTiempoConstante(byte[] a, byte[] b)
        {
            if (a.Length != b.Length) return false;

            int diferencia = 0;
            for (int i = 0; i < a.Length; i++)
            {
                diferencia |= a[i] ^ b[i];
            }
            return diferencia == 0;
        }
    }
}