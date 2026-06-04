using PharmaStock_1._0.Models;

namespace PharmaStock_1._0.Services
{
    /// <summary>Utilisateur actuellement connecté (session applicative).</summary>
    public static class Session
    {
        public static Utilisateur? CurrentUser { get; set; }

        public static string NomUtilisateur => CurrentUser?.Nom ?? "—";

        public static void Deconnecter() => CurrentUser = null;
    }
}
