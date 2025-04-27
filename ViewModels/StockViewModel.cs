using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PharmaStock_1._0.Models;
using PharmaStock_1._0.Services;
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
        private string descri;

        [ObservableProperty]
        private int seuil;

        public StockViewModel(){
            var databaseService = new DatabaseService();
            medicamentService = new ServiceMedico(databaseService);
            LoadMedicaments();
        }

        [RelayCommand]
        private void LoadMedicaments()
        {
            Medicaments.Clear();
            var list = medicamentService.GetMedicament();
            foreach (var m in list)
            {
                Medicaments.Add(m);
            }
        }

        [RelayCommand]
        private void AddMedoc()
        {
            var medoc = new Medicament()
            {
                Nom = NomMed,
                Stock = Stock,
                Seuil = Seuil,
            };

            medicamentService.AddMedoc(medoc);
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

    }
}
