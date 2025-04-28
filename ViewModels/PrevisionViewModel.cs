using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore;
using PharmaStock_1._0.Models;
using PharmaStock_1._0.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LiveCharts.Configurations;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using LiveChartsCore.Kernel;
using CommunityToolkit.Mvvm.Messaging;
using System.Diagnostics;

namespace PharmaStock_1._0.ViewModels
{
    public partial class PrevisionViewModel : ObservableObject
    {
        private readonly ServiceMedico medicamentService;
        private readonly RungeKutta rgk = new RungeKutta();
        private bool isClicked;

        [ObservableProperty]
        private ObservableCollection<Medicament> medicaments = new();

        [ObservableProperty]
        private int demande;

        [ObservableProperty]
        private int quantite;

        [ObservableProperty]
        private int jour;

        [ObservableProperty]
        private string resultat;

        [ObservableProperty]
        private string height;



        [ObservableProperty]
        private string bgresult;

        [ObservableProperty]
        private int stock;

        [ObservableProperty]
        private int seuil;

        [ObservableProperty]
        private int jourAppro;

        [ObservableProperty]
        private Medicament selectMedoc;

        [ObservableProperty]
        private ObservableCollection<StockModel> stocks = new();

        public PrevisionViewModel() {
            var databaseService = new DatabaseService();
            medicamentService = new ServiceMedico(databaseService);

            LoadMedicaments(); 

            WeakReferenceMessenger.Default.Register<SendValue>(this, (r, m) =>
            {
                Debug.WriteLine($"Réception du message avec : {m.Medicament?.Nom}, {m.IsClicked}");
                isClicked = m.IsClicked;
                if (m.Medicament != null)
                    SelectMedoc = m.Medicament; 
                Debug.WriteLine($"Réception : {SelectMedoc?.Nom}, {isClicked}");
            });

            Bgresult = "#D0F0E0";
            Height = "0";
        }

        [ObservableProperty]
        private ISeries[] series;
       
        public Axis[] XAxes { get; set; } = new Axis[]
        {
            new Axis
            {
                Name = "Jour",
             
                LabelsRotation = 0
            }
        };

        public Axis[] YAxes { get; set; } = new Axis[]
        {
            new Axis
            {
                Name = "Stock",
            }
        };

        private void LoadMedicaments()
        {
            Medicaments.Clear();
            var list = medicamentService.GetMedicament();
            foreach (var m in list)
            {
                Medicaments.Add(m);
            }
            
            Debug.WriteLine($"Blalalala {SelectMedoc?.Nom} ");

            if (Medicaments.Count > 0 && !isClicked)
            {
                SelectMedoc = Medicaments.First();
            }

        }

        [RelayCommand]
        private void Predire()
        {
            bool test = false;
            Height = "50";
            Stock = SelectMedoc.Stock;
            
            if (Quantite > 0 && Demande>0)
            {
                Stocks = rgk.Predire(Jour, SelectMedoc.Stock, Demande, JourAppro, Quantite);

                foreach (var s in Stocks)
                {
                    if (s.Stock <= SelectMedoc.Seuil)
                    {
                        Resultat = $"Au jour {s.Jour} vous serez en rupture avec {s.Stock} restant, commander avant le jour {s.Jour - 1}";
                        Bgresult = "#E74C3C";
                        test = true;
                        break;
                    }
                }

                if (!test)
                {
                    Bgresult = "#D0F0E0";
                    Resultat = $"Au jour {Jour} votre stock sera de {Stocks[Jour - 1].Stock}";

                }

                Series = new ISeries[]
                {
                    new LineSeries<StockModel>
                    {
                        Values = Stocks,
                        Mapping = (stockModel, point) =>
                        {
                             return new Coordinate(point+1, stockModel.Stock);
                        },
                        GeometryFill = null,
                        GeometryStroke = new SolidColorPaint(SKColors.Chocolate,3),
                        Fill = null,
                        Stroke = new SolidColorPaint(SKColors.Green, 4)
                    }
                };
            }
            else
            {
                Resultat = "Acune pédiction, remplir les champs";
            }
            Jour = 0;
            Demande = 0;
            Quantite = 0;
            JourAppro = 0;

        }

    }
}
