using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;

namespace TutorApp
{
    /// <summary>
    /// Класс для хеширования и проверки паролей с использованием алгоритма SHA256
    /// </summary>
    public static class PasswordHasher
    {
        /// <summary>
        /// Преобразует пароль в хеш-строку
        /// </summary>
        /// <param name="password">Пароль в открытом виде</param>
        /// <returns>Хеш пароля в виде шестнадцатеричной строки</returns>
        public static string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(password);
                var hash = sha256.ComputeHash(bytes);
                return BitConverter.ToString(hash).Replace("-", "");
            }
        }

        /// <summary>
        /// Проверяет, соответствует ли введенный пароль сохраненному хешу
        /// </summary>
        /// <param name="password">Введенный пароль</param>
        /// <param name="hashedPassword">Сохраненный хеш из базы данных</param>
        /// <returns>True, если пароли совпадают</returns>
        public static bool VerifyPassword(string password, string hashedPassword)
        {
            string hashOfInput = HashPassword(password);
            return hashOfInput.Equals(hashedPassword, StringComparison.OrdinalIgnoreCase);
        }
    }
}