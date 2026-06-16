using System.Security.Cryptography;
using System.Text;

namespace Agenda.Services
{
    /// <summary>
    /// Servicio para hashear y verificar contraseñas usando PBKDF2
    /// PBKDF2 (Password-Based Key Derivation Function 2) es el estándar recomendado
    /// </summary>
    public class PasswordHashService
    {
        // Configuración de PBKDF2
        private const int SaltSize = 16; // 128 bits
        private const int HashSize = 32; // 256 bits
        private const int Iterations = 100000; // Número de iteraciones (recomendado por OWASP)

        /// <summary>
        /// Genera un hash de la contraseña usando PBKDF2
        /// </summary>
        /// <param name="password">Contraseña en texto plano</param>
        /// <returns>Hash en formato: iterations.salt.hash (todo en Base64)</returns>
        public string HashPassword(string password)
        {
            // Generar un salt aleatorio
            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);

            // Generar el hash usando PBKDF2
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password: Encoding.UTF8.GetBytes(password),
                salt: salt,
                iterations: Iterations,
                hashAlgorithm: HashAlgorithmName.SHA256,
                outputLength: HashSize
            );

            // Retornar en formato: iterations.salt.hash
            return $"{Iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
        }

        /// <summary>
        /// Verifica si una contraseña coincide con un hash
        /// </summary>
        /// <param name="password">Contraseña en texto plano a verificar</param>
        /// <param name="hashedPassword">Hash almacenado (formato: iterations.salt.hash)</param>
        /// <returns>true si la contraseña es correcta, false en caso contrario</returns>
        public bool VerifyPassword(string password, string hashedPassword)
        {
            try
            {
                // Si el hash no tiene el formato correcto, intentar comparación directa (para migración)
                if (!hashedPassword.Contains('.'))
                {
                    // Contraseña en texto plano (modo de compatibilidad)
                    return password == hashedPassword;
                }

                // Separar las partes del hash
                var parts = hashedPassword.Split('.');
                if (parts.Length != 3)
                {
                    return false;
                }

                var iterations = int.Parse(parts[0]);
                var salt = Convert.FromBase64String(parts[1]);
                var hash = Convert.FromBase64String(parts[2]);

                // Generar el hash de la contraseña proporcionada usando el mismo salt
                byte[] testHash = Rfc2898DeriveBytes.Pbkdf2(
                    password: Encoding.UTF8.GetBytes(password),
                    salt: salt,
                    iterations: iterations,
                    hashAlgorithm: HashAlgorithmName.SHA256,
                    outputLength: hash.Length
                );

                // Comparar los hashes de forma segura (timing-attack resistant)
                return CryptographicOperations.FixedTimeEquals(hash, testHash);
            }
            catch
            {
                // Si hay algún error, retornar false
                return false;
            }
        }

        /// <summary>
        /// Verifica si un hash es válido (tiene el formato correcto)
        /// </summary>
        /// <param name="hashedPassword">Hash a verificar</param>
        /// <returns>true si el hash tiene formato válido, false si es texto plano</returns>
        public bool IsHashedPassword(string hashedPassword)
        {
            if (string.IsNullOrEmpty(hashedPassword))
                return false;

            var parts = hashedPassword.Split('.');
            return parts.Length == 3 && int.TryParse(parts[0], out _);
        }

        /// <summary>
        /// Genera un hash de contraseña para propósitos de prueba
        /// (NO usar en producción, solo para desarrollo)
        /// </summary>
        /// <param name="password">Contraseña en texto plano</param>
        /// <returns>Hash de la contraseña</returns>
        public string HashPasswordForTesting(string password)
        {
            return HashPassword(password);
        }
    }
}
