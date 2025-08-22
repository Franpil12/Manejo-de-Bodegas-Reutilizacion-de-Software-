using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;

namespace ManejoBaseDeDatos_Bodegas.Utils
{
    public static class PasswordHasher
    {
        public static string HashPassword(string password)
        {
            // Siempre generar en BCrypt (más seguro)
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        public static bool VerifyPassword(string password, string hashedPassword)
        {
            // Detectamos si el hash es BCrypt ($2a$, $2b$, $2y$)
            if (hashedPassword.StartsWith("$2a$") || hashedPassword.StartsWith("$2b$") || hashedPassword.StartsWith("$2y$"))
            {
                return BCrypt.Net.BCrypt.Verify(password, hashedPassword);
            }

            // Si el hash es de 64 caracteres → es SHA256 en hex
            if (hashedPassword.Length == 64 && System.Text.RegularExpressions.Regex.IsMatch(hashedPassword, "^[0-9a-fA-F]+$"))
            {
                using (SHA256 sha256 = SHA256.Create())
                {
                    byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                    string hashHex = BitConverter.ToString(bytes).Replace("-", "").ToLower();
                    return hashHex == hashedPassword.ToLower();
                }
            }

            // No reconocido
            return false;
        }
    }
}
