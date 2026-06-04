using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Win32;
using PharmaStock_1._0.Models;
using PharmaStock_1._0.Services;
using System.Collections.ObjectModel;
using System.IO;
using System.Text;
using System.Windows;

namespace PharmaStock_1._0.ViewModels
{
    public partial class HistoriqueViewModel : ObservableObject
    {
        private readonly ServiceMedico _service;

        [ObservableProperty]
        private ObservableCollection<Mouvement> mouvements = new();

        [ObservableProperty]
        private string? recherche;

        [ObservableProperty]
        private string typeFiltre = "Tous";

        [ObservableProperty]
        private int nbMouvements;

        [ObservableProperty]
        private bool aucunMouvement;

        public ObservableCollection<string> Types { get; } = new()
        {
            "Tous", "Ajout", "Réappro", "Sortie", "Modification", "Suppression"
        };

        public HistoriqueViewModel()
        {
            _service = new ServiceMedico(DatabaseService.Default);
            Charger();
        }

        partial void OnRechercheChanged(string? value) => Charger();
        partial void OnTypeFiltreChanged(string value) => Charger();

        [RelayCommand]
        private void Charger()
        {
            var type = (string.IsNullOrEmpty(TypeFiltre) || TypeFiltre == "Tous") ? null : TypeFiltre;
            var resultats = _service.GetMouvements(type, Recherche);

            Mouvements.Clear();
            foreach (var m in resultats)
                Mouvements.Add(m);

            NbMouvements = Mouvements.Count;
            AucunMouvement = NbMouvements == 0;
        }

        [RelayCommand]
        private void Exporter()
        {
            if (Mouvements.Count == 0)
            {
                MessageBox.Show("Aucun mouvement à exporter.", "Exportation",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var dialog = new SaveFileDialog
            {
                Filter = "Fichiers CSV (*.csv)|*.csv",
                FileName = "historique-mouvements.csv"
            };
            if (dialog.ShowDialog() != true)
                return;

            var sb = new StringBuilder();
            sb.AppendLine("Date;Médicament;Type;Quantité;Stock résultant;Note");
            foreach (var m in Mouvements)
                sb.AppendLine($"{m.DateAffichee};{m.NomMedicament};{m.Type};{m.QuantiteAffichee};{m.StockResultant};\"{m.Note}\"");

            File.WriteAllText(dialog.FileName, sb.ToString(), Encoding.UTF8);
            MessageBox.Show("Exportation terminée.", "Exportation", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
