/*using BCrypt.Net;
using Org.BouncyCastle.Crypto.Generators;

namespace InnovaStock.API.Service
{
    public class PasswordHasher
    {
        public string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        public bool Verificar(string password, string hashed)
        {
            return BCrypt.Net.BCrypt.Verify(password, hashed);
        }
    }
}
**/