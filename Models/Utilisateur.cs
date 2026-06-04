namespace PharmaStock_1._0.Models
{
    public class Utilisateur
    {
        public int IdUtilisateur { get; set; }
        public string Nom { get; set; } = "";
        public string Contact { get; set; } = "";
        public string Email { get; set; } = "";
        public string Role { get; set; } = "Pharmacien";

        /// <summary>Mot de passe haché (SHA-256, jamais en clair).</summary>
        public string MotDePasse { get; set; } = "";
    }
}
