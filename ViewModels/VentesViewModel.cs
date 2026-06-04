using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PharmaStock_1._0.Models;
using PharmaStock_1._0.Services;
using System;
using System.Collections.ObjectModel;
using System.Windows;

namespace PharmaStock_1._0.ViewModels
{
    public partial class VentesViewModel : ObservableObject
    {
        private readonly ServiceMedico _service;

        [ObservableProperty]
        private ObservableCollection<Medicament> medicaments = new();

        [ObservableProperty]
        private ObservableCollection<Vente> ventesRecentes = new();

        [ObservableProperty]
        private Medicament? selectMedoc;

        [ObservableProperty]
        private int quantite;

        [ObservableProperty]
        private DateTime dateVente = DateTime.Today;

        [ObservableProperty]
        private int stockDispo;

        [ObservableProperty]
        private bool aucuneVente;

        public VentesViewModel()
        {
            _service = new ServiceMedico(DatabaseService.Default);
            Charger();
        }

        partial void OnSelectMedocChanged(Medicament? value) => StockDispo = value?.Stock ?? 0;

        private void Charger()
        {
            Medicaments.Clear();
            foreach (var m in _service.GetMedicament())
                Medicaments.Add(m);

            VentesRecentes.Clear();
            foreach (var v in _service.GetVentesRecentes(50))
                VentesRecentes.Add(v);

            AucuneVente = VentesRecentes.Count == 0;
            StockDispo = SelectMedoc?.Stock ?? 0;
        }

        [RelayCommand]
        private void EnregistrerVente()
        {
            if (SelectMedoc == null)
            {
                MessageBox.Show("Sélectionnez un médicament.", "Vente", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            if (Quantite <= 0)
            {
                MessageBox.Show("Entrez une quantité positive.", "Vente", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (SelectMedoc.Stock <= 0)
            {
                MessageBox.Show($"« {SelectMedoc.Nom} » est en rupture de stock.", "Vente", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Capture avant rechargement (la collection liée est remplacée ensuite).
            var cible = SelectMedoc;
            var nom = cible.Nom;
            int demande = Quantite;

            int vendu = _service.EnregistrerVente(cible, demande, DateVente.Date);

            Charger();
            Quantite = 0;

            if (vendu < demande)
                MessageBox.Show($"Stock insuffisant : seulement {vendu} unité(s) de « {nom} » vendue(s).",
                    "Vente partielle", MessageBoxButton.OK, MessageBoxImage.Warning);
            else
                MessageBox.Show($"{vendu} unité(s) de « {nom} » vendue(s).",
                    "Vente enregistrée", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
