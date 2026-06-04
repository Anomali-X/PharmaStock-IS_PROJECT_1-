using System;

namespace PharmaStock_1._0.Models
{
    public class Medicament
    {
        public int IdMedicament { get; set; }
        public string Nom { get; set; }
        public int Stock { get; set; }
        public string Description { get; set; } = "";
        public int Seuil { get; set; }
        public string Etat { get; set; } = "";

        /// <summary>Date de péremption (optionnelle).</summary>
        public DateTime? DatePeremption { get; set; }

        public Medicament() { }
        public Medicament(string nom, int stock, int seuil, string etat = "", string description = "")
        {
            Nom = nom;
            Stock = stock;
            Description = description;
            Seuil = seuil;
            Etat = etat;
        }

        /// <summary>Date affichée au format court, ou tiret si non renseignée.</summary>
        public string DatePeremptionAffichee =>
            DatePeremption.HasValue ? DatePeremption.Value.ToString("dd/MM/yyyy") : "—";

        /// <summary>Nombre de jours avant péremption (null si pas de date).</summary>
        public int? JoursAvantPeremption =>
            DatePeremption.HasValue ? (int)Math.Ceiling((DatePeremption.Value.Date - DateTime.Today).TotalDays) : null;

        /// <summary>
        /// Statut de péremption : "Périmé", "Bientôt" (≤ 30 jours), "Valide" ou "" (non renseigné).
        /// </summary>
        public string EtatPeremption
        {
            get
            {
                if (!JoursAvantPeremption.HasValue) return "";
                if (JoursAvantPeremption.Value < 0) return "Périmé";
                if (JoursAvantPeremption.Value <= 30) return "Bientôt";
                return "Valide";
            }
        }
    }
}
