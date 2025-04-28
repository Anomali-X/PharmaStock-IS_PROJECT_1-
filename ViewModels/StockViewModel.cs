using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using PharmaStock_1._0.Models;
using PharmaStock_1._0.Services;
using PharmaStock_1._0.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Navigation;
using static PharmaStock_1._0.Views.Stock;

namespace PharmaStock_1._0.ViewModels
{
    public partial class StockViewModel : ObservableObject
    {

        private readonly ServiceMedico medicamentService;

        [ObservableProperty]
        private ObservableCollection<Medicament> medicaments = new();

        [ObservableProperty]
        private string nomMed;

        [ObservableProperty]
        private bool isChange ;

        [ObservableProperty]
        private Medicament selectMedoc;

        [ObservableProperty]
        private int stock;

        [ObservableProperty]
        private string etat;

        [ObservableProperty]
        private string descri;

        private ObservableCollection<Medicament> staticMedicament = new();

        private bool isClicked = false;

        [ObservableProperty]
        private int seuil;

        public StockViewModel(){
            var databaseService = new DatabaseService();
            medicamentService = new ServiceMedico(databaseService);

            staticMedicament = new ObservableCollection<Medicament>()
            {
                new Medicament("Paracétamol", 150,20),
                new Medicament("Efferalgan", 220,15),
                new Medicament("Vitamine C", 125,30),
                new Medicament("Vitamine D", 75,10),
                new Medicament("Smecta", 140,20),
                new Medicament("Doliprane", 250,40),
                new Medicament("Amoxicyline", 200,35),
                new Medicament("Fervex", 80,15),
                new Medicament("Pertamol", 100,20),
            };
            foreach (var item in staticMedicament)
            {
                try
                {
                    medicamentService.AddMedoc(item);
                }
                catch
                {

                }
            }
            
            isClicked = false;
            LoadMedicaments();
        }

        [RelayCommand]
        private void LoadMedicaments()
        {
            Medicaments.Clear();
            var list = medicamentService.GetMedicament();
            foreach (var m in list)
            {
                if(m.Stock <= m.Seuil)
                {
                    m.Etat = "Critique";
                }
                else
                {
                    m.Etat = "Bon";
                }

                try
                {
                    Medicaments.Add(m);
                }
                catch
                {

                }


            }

            
        }

        [RelayCommand]
        private void AddMedoc()
        {
            try
            {
                var medoc = new Medicament()
                {
                    Nom = NomMed,
                    Stock = Stock,
                    Seuil = Seuil,
                };

                medicamentService.AddMedoc(medoc);
            }
            catch { }
            LoadMedicaments();

            NomMed = string.Empty;
            Stock = 0;
            Seuil = 0;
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
            }
        }

        [RelayCommand]
        private void EnregistrerMedoc()
        {
            if (IsChange)
            {
                SelectMedoc.Nom = NomMed;
                SelectMedoc.Stock = Stock;
                SelectMedoc.Seuil = Seuil;

                medicamentService.UpdateMedico(SelectMedoc);

            }
            else
            {
                var medoc = new Medicament()
                {
                    Nom = NomMed,
                    Stock = Stock,
                    Seuil = Seuil,
                };

                medicamentService.AddMedoc(medoc);
            }

            
            LoadMedicaments();

            NomMed = string.Empty;
            Stock = 0;
            Seuil = 0;
            IsChange = false;
            SelectMedoc = null;
        }


        [RelayCommand]
        private void Delete()
        {
           
            medicamentService.RemoveMedoc(SelectMedoc);
            LoadMedicaments();

            SelectMedoc = null;
        }

        [RelayCommand]
        private async void Predire()
        {
            isClicked = true;
            WeakReferenceMessenger.Default.Send(new SendValue(SelectMedoc, isClicked));

            await Task.Delay(100);

            RouteService.Navigate(new Prevision());
        }

    }
}
