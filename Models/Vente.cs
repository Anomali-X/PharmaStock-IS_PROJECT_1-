using System;

namespace PharmaStock_1._0.Models
{
    /// <summary>Une vente / sortie de stock enregistrée.</summary>
    public class Vente
    {
        public int IdMedicament { get; set; }
        public string Nom { get; set; } = "";
        public int Quantite { get; set; }
        public DateTime Date { get; set; }

        public string DateAffichee => Date.ToString("dd/MM/yyyy");
    }
}
