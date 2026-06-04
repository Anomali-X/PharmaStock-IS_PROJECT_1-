using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PharmaStock_1._0.Models;
using PharmaStock_1._0.Services;
using System;
using System.Collections.ObjectModel;

namespace PharmaStock_1._0.ViewModels
{
    public partial class AlertViewModel : ObservableObject
    {
        private readonly ServiceMedico medicamentService;

        [ObservableProperty]
        private ObservableCollection<AlertItem> alertes = new();

        [ObservableProperty]
        private ObservableCollection<PeremptionItem> peremptions = new();

        [ObservableProperty]
        private int nbAlertes;

        [ObservableProperty]
        private int nbPeremptions;

        [ObservableProperty]
        private bool aucuneAlerte;

        [ObservableProperty]
        private bool aucuneAlerteStock;

        [ObservableProperty]
        private bool aucunePeremption;

        public AlertViewModel()
        {
            medicamentService = new ServiceMedico(DatabaseService.Default);
            Charger();
        }

        [RelayCommand]
        private void Charger()
        {
            // ---- Alertes de stock ----
            Alertes.Clear();
            foreach (var m in medicamentService.GetLowStock())
            {
                int aCommander = Math.Max(m.Seuil * 2 - m.Stock, m.Seuil);
                Alertes.Add(new AlertItem
                {
                    Nom = m.Nom,
                    Stock = m.Stock,
                    Seuil = m.Seuil,
                    Niveau = m.Stock == 0 ? "RUPTURE" : "CRITIQUE",
                    Couleur = m.Stock == 0 ? "#C0392B" : "#E67E22",
                    QuantiteAConseiller = aCommander,
                });
            }

            // ---- Alertes de péremption (≤ 30 jours ou dépassée) ----
            Peremptions.Clear();
            foreach (var m in medicamentService.GetPeremptionProche(30))
            {
                int jours = m.JoursAvantPeremption ?? 0;
                bool perime = jours < 0;
                Peremptions.Add(new PeremptionItem
                {
                    Nom = m.Nom,
                    DateAffichee = m.DatePeremptionAffichee,
                    Niveau = perime ? "PÉRIMÉ" : "BIENTÔT",
                    Detail = perime
                        ? $"Périmé depuis {Math.Abs(jours)} jour(s)"
                        : $"Expire dans {jours} jour(s)",
                    CouleurKey = perime ? "DangerBrush" : "WarningBrush",
                });
            }

            NbAlertes = Alertes.Count;
            NbPeremptions = Peremptions.Count;
            AucuneAlerteStock = NbAlertes == 0;
            AucunePeremption = NbPeremptions == 0;
            AucuneAlerte = NbAlertes == 0 && NbPeremptions == 0;
        }
    }

    public class AlertItem
    {
        public string Nom { get; set; } = "";
        public int Stock { get; set; }
        public int Seuil { get; set; }
        public string Niveau { get; set; } = "";
        public string Couleur { get; set; } = "#E67E22";
        public int QuantiteAConseiller { get; set; }
    }

    public class PeremptionItem
    {
        public string Nom { get; set; } = "";
        public string DateAffichee { get; set; } = "";
        public string Niveau { get; set; } = "";
        public string Detail { get; set; } = "";
        public string CouleurKey { get; set; } = "WarningBrush";
    }
}
