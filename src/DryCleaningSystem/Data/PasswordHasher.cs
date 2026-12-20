using System;
using System.Security.Cryptography;
using System.Text;

namespace DryCleaningSystem.Data
{
    /// <summary>
    /// Вычисление хеша пароля по алгоритму SHA-256.
    /// </summary>
    internal static class PasswordHasher
    {
        public static string ComputeHash(string password)
        {
            if (password == null)
            {
                password = string.Empty;
            }

            using (var sha = SHA256.Create())
            {
                var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
                var builder = new StringBuilder(bytes.Length * 2);
                foreach (var value in bytes)
                {
                    builder.Append(value.ToString("X2"));
                }

                return builder.ToString();
            }
        }
    }
}
