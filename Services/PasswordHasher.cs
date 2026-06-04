using System.Security.Cryptography;
using System.Text;

namespace PharmaStock_1._0.Services
{
    /// <summary>Hachage SHA-256 des mots de passe (suffisant pour ce projet ; pas de stockage en clair).</summary>
    public static class PasswordHasher
    {
        public static string Hash(string motDePasse)
        {
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(motDePasse ?? ""));
            var sb = new StringBuilder(bytes.Length * 2);
            foreach (var b in bytes)
                sb.Append(b.ToString("x2"));
            return sb.ToString();
        }
    }
}
