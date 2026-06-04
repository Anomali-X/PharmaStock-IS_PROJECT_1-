using System;

namespace PharmaStock_1._0.Models
{
    /// <summary>Un mouvement de stock journalisé (entrée, sortie, création, modification, suppression).</summary>
    public class Mouvement
    {
        public int IdMouvement { get; set; }
        public int IdMedicament { get; set; }
        public string NomMedicament { get; set; } = "";

        /// <summary>Type : Ajout, Réappro, Modification, Sortie, Suppression.</summary>
        public string Type { get; set; } = "";

        /// <summary>Variation de stock (peut être négative).</summary>
        public int Quantite { get; set; }

        /// <summary>Stock résultant après le mouvement.</summary>
        public int StockResultant { get; set; }

        public DateTime Date { get; set; }
        public string Note { get; set; } = "";

        /// <summary>Utilisateur ayant effectué le mouvement.</summary>
        public string Utilisateur { get; set; } = "";

        // ---- Helpers d'affichage ----
        public string DateAffichee => Date.ToString("dd/MM/yyyy HH:mm");

        public string QuantiteAffichee => Quantite > 0 ? $"+{Quantite}" : Quantite.ToString();

        /// <summary>Clé de couleur de thème associée au type de mouvement.</summary>
        public string CouleurKey => Type switch
        {
            "Ajout" => "SuccessBrush",
            "Réappro" => "SuccessBrush",
            "Sortie" => "WarningBrush",
            "Suppression" => "DangerBrush",
            "Modification" => "InfoBrush",
            _ => "TextSecondaryBrush"
        };
    }
}
