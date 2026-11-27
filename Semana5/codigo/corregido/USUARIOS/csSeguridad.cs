using System;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace CapaDeNegocios.USUARIOS
{
    /// <summary>
    /// H-02: punto único para el cifrado de contraseñas, antes duplicado en csInicioSesion y csUsuario.
    /// </summary>
    public static class csSeguridad
    {
        public static string CifrarContrasena(string contrasena)
        {
            if (contrasena == null) throw new ArgumentNullException(nameof(contrasena));

            using (SHA256 sha = SHA256.Create())
            {
                byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(contrasena));
                StringBuilder sb = new StringBuilder(hash.Length * 2);
                foreach (byte b in hash)
                    sb.Append(b.ToString("x2", CultureInfo.InvariantCulture));
                return sb.ToString();
            }
        }
    }
}
