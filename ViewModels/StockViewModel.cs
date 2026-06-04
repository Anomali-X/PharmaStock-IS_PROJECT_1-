using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Win32;
using PharmaStock_1._0.Models;
using PharmaStock_1._0.Services;
using PharmaStock_1._0.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace PharmaStock_1._0.ViewModels
{
    public partial class StockViewModel : ObservableObject
    {
        private readonly ServiceMedico medicamentService;

        [ObservableProperty]
        private ObservableCollection<Medicament> medicaments = new();

        [ObservableProperty]
        private ObservableCollection<Medicament> medicamentsView = new();

        [ObservableProperty]
        private string? nomMed;

        [ObservableProperty]
        private bool isChange;

        [ObservableProperty]
        private Medicament? selectMedoc;

        [ObservableProperty]
        private int stock;

        [ObservableProperty]
        private string? etat;

        [ObservableProperty]
        private string? descri;

        [ObservableProperty]
        private int seuil;

        [ObservableProperty]
        private DateTime? datePeremption;

        [ObservableProperty]
        private string? recherche;

        [ObservableProperty]
        private string filtreEtat = "Tous";

        [ObservableProperty]
        private int quantiteAjustement;

        [ObservableProperty]
        private string? exportStatus;

        // Compteurs pour les puces de filtre
        [ObservableProperty]
        private int nbTotal;

        [ObservableProperty]
        private int nbBon;

        [ObservableProperty]
        private int nbCritique;

        [ObservableProperty]
        private int nbRupture;

        public StockViewModel()
        {
            medicamentService = new ServiceMedico(DatabaseService.Default);
            LoadMedicaments();
        }

        partial void OnRechercheChanged(string? value) => AppliquerFiltre();
        partial void OnFiltreEtatChanged(string value) => AppliquerFiltre();

        private void AppliquerFiltre()
        {
            IEnumerable<Medicament> source = Medicaments;

            var filtre = Recherche?.Trim();
            if (!string.IsNullOrEmpty(filtre))
                source = source.Where(m => m.Nom != null &&
                    m.Nom.Contains(filtre, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrEmpty(FiltreEtat) && FiltreEtat != "Tous")
                source = source.Where(m => m.Etat == FiltreEtat);

            MedicamentsView = new ObservableCollection<Medicament>(source);
        }

        [RelayCommand]
        private void SetFiltre(string etat) => FiltreEtat = etat ?? "Tous";

        [RelayCommand]
        private void LoadMedicaments()
        {
            Medicaments.Clear();
            foreach (var m in medicamentService.GetMedicament())
            {
                m.Etat = m.Stock == 0 ? "Rupture" : (m.Stock <= m.Seuil ? "Critique" : "Bon");
                Medicaments.Add(m);
            }

            NbTotal = Medicaments.Count;
            NbBon = Medicaments.Count(m => m.Etat == "Bon");
            NbCritique = Medicaments.Count(m => m.Etat == "Critique");
            NbRupture = Medicaments.Count(m => m.Etat == "Rupture");

            AppliquerFiltre();
        }

        private bool ValiderSaisie()
        {
            if (string.IsNullOrWhiteSpace(NomMed))
            {
                MessageBox.Show("Le nom du médicament est obligatoire.", "Validation",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            if (Stock < 0 || Seuil < 0)
            {
                MessageBox.Show("Le stock et le seuil ne peuvent pas être négatifs.", "Validation",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            return true;
        }

        [RelayCommand]
        private void Modify(Medicament medoc)
        {
            if (medoc != null)
            {
                IsChange = true;
                SelectMedoc = medoc;
                NomMed = medoc.Nom;
                Stock = medoc.Stock;
                Seuil = medoc.Seuil;
                Descri = medoc.Description;
                DatePeremption = medoc.DatePeremption;
            }
        }

        [RelayCommand]
        private void EnregistrerMedoc()
        {
            if (!ValiderSaisie())
                return;

            if (IsChange && SelectMedoc != null)
            {
                int ancienStock = SelectMedoc.Stock;
                SelectMedoc.Nom = NomMed!;
                SelectMedoc.Stock = Stock;
                SelectMedoc.Seuil = Seuil;
                SelectMedoc.Description = Descri ?? "";
                SelectMedoc.DatePeremption = DatePeremption;
                medicamentService.UpdateMedico(SelectMedoc);
                medicamentService.AjouterMouvement(SelectMedoc, "Modification", Stock - ancienStock, "Fiche modifiée");
            }
            else
            {
                var medoc = new Medicament
                {
                    Nom = NomMed!,
                    Stock = Stock,
                    Seuil = Seuil,
                    Description = Descri ?? "",
                    DatePeremption = DatePeremption,
                };

                if (!medicamentService.AddMedoc(medoc))
                {
                    MessageBox.Show($"Le médicament « {medoc.Nom} » existe déjà.", "Doublon",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                medicamentService.AjouterMouvement(medoc, "Ajout", medoc.Stock, "Nouveau médicament");
            }

            LoadMedicaments();
            Reinitialiser();
        }

        [RelayCommand]
        private void Delete(Medicament? medoc)
        {
            var cible = medoc ?? SelectMedoc;
            if (cible == null)
            {
                MessageBox.Show("Sélectionnez d'abord un médicament à supprimer.", "Suppression",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var confirme = MessageBox.Show(
                $"Supprimer « {cible.Nom} » ?", "Confirmation",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (confirme != MessageBoxResult.Yes)
                return;

            medicamentService.AjouterMouvement(cible, "Suppression", -cible.Stock, "Médicament supprimé");
            medicamentService.RemoveMedoc(cible);
            LoadMedicaments();
            Reinitialiser();
        }

        [RelayCommand]
        private void ResetForm()
        {
            Reinitialiser();
        }

        [RelayCommand]
        private void Reapprovisionner()
        {
            if (SelectMedoc == null)
            {
                MessageBox.Show("Sélectionnez un médicament avant de réapprovisionner.", "Réapprovisionnement",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (QuantiteAjustement <= 0)
            {
                MessageBox.Show("Entrez une quantité positive à ajouter.", "Réapprovisionnement",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // On capture la cible et son nom AVANT le rechargement : LoadMedicaments()
            // remplace la collection liée et le DataGrid remet SelectMedoc à null.
            var cible = SelectMedoc;
            var nom = cible.Nom;
            var montantAjoute = QuantiteAjustement;

            cible.Stock += montantAjoute;
            medicamentService.UpdateMedico(cible);
            medicamentService.AjouterMouvement(cible, "Réappro", montantAjoute, "Réapprovisionnement");
            LoadMedicaments();
            QuantiteAjustement = 0;
            MessageBox.Show($"{montantAjoute} unité(s) ajoutée(s) à {nom}.", "Réapprovisionnement",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        [RelayCommand]
        private void Exporter()
        {
            if (MedicamentsView.Count == 0)
            {
                MessageBox.Show("Aucun médicament à exporter.", "Exportation",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var dialog = new SaveFileDialog
            {
                Filter = "Fichiers CSV (*.csv)|*.csv",
                FileName = "export-stock.csv"
            };

            if (dialog.ShowDialog() != true)
                return;

            var builder = new StringBuilder();
            builder.AppendLine("Nom;Stock;Seuil;Etat;Peremption;Description");

            foreach (var med in MedicamentsView)
            {
                var description = med.Description?.Replace("\"", "\"\"") ?? string.Empty;
                builder.AppendLine($"{med.Nom};{med.Stock};{med.Seuil};{med.Etat};{med.DatePeremptionAffichee};\"{description}\"");
            }

            File.WriteAllText(dialog.FileName, builder.ToString(), Encoding.UTF8);
            ExportStatus = $"Export terminé : {dialog.FileName}";
            MessageBox.Show("Exportation terminée.", "Exportation", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Reinitialiser()
        {
            NomMed = string.Empty;
            Descri = string.Empty;
            Stock = 0;
            Seuil = 0;
            DatePeremption = null;
            IsChange = false;
            SelectMedoc = null;
        }

        [RelayCommand]
        private async Task Predire()
        {
            if (SelectMedoc == null)
            {
                MessageBox.Show("Sélectionnez un médicament avant de lancer la prévision.", "Prévision",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            WeakReferenceMessenger.Default.Send(new SendValue(SelectMedoc, true));
            await Task.Delay(100);
            RouteService.Navigate(new Prevision());
        }
    }
}
