using System.Security.Cryptography;
using System.Text;

namespace InventarioAutopartes.Helpers
{
    public static class Seguridad
    {
        // Cifra la contraseña con SHA-256 (igual que HASHBYTES('SHA2_256', ...) en SQL Server)
        public static string Cifrar(string clave)
        {
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(clave));
            return Convert.ToHexString(bytes);
        }
    }
}
