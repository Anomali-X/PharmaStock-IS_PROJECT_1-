using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore;
using PharmaStock_1._0.Models;
using PharmaStock_1._0.Services;
using System.Collections.ObjectModel;
using System.Linq;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using LiveChartsCore.Kernel;
using CommunityToolkit.Mvvm.Messaging;
using System.Diagnostics;
using System.Windows;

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
        private string? resultat;

        [ObservableProperty]
        private string height = "0";

        [ObservableProperty]
        private string bgresult = "#D0F0E0";

        [ObservableProperty]
        private int stock;

        [ObservableProperty]
        private int seuil;

        [ObservableProperty]
        private int jourAppro;

        [ObservableProperty]
        private Medicament? selectMedoc;

        [ObservableProperty]
        private ObservableCollection<StockModel> stocks = new();

        [ObservableProperty]
        private ISeries[] series = System.Array.Empty<ISeries>();

        public PrevisionViewModel()
        {
            medicamentService = new ServiceMedico(DatabaseService.Default);

            LoadMedicaments();

            WeakReferenceMessenger.Default.Register<SendValue>(this, (r, m) =>
            {
                isClicked = m.IsClicked;
                if (m.Medicament != null)
                {
                    // On re-sélectionne l'instance présente dans la liste locale.
                    SelectMedoc = Medicaments.FirstOrDefault(x => x.IdMedicament == m.Medicament.IdMedicament)
                                  ?? m.Medicament;
                }
            });
        }

        private static readonly SolidColorPaint AxisPaint = new(SKColor.Parse("#8194A1"));
        private static readonly SolidColorPaint SeparatorPaint = new(SKColor.Parse("#33808080"));

        public Axis[] XAxes { get; } = new Axis[]
        {
            new Axis { Name = "Jour", LabelsRotation = 0, LabelsPaint = AxisPaint, NamePaint = AxisPaint, SeparatorsPaint = SeparatorPaint }
        };

        public Axis[] YAxes { get; } = new Axis[]
        {
            new Axis { Name = "Stock", LabelsPaint = AxisPaint, NamePaint = AxisPaint, SeparatorsPaint = SeparatorPaint }
        };

        private void LoadMedicaments()
        {
            Medicaments.Clear();
            foreach (var m in medicamentService.GetMedicament())
                Medicaments.Add(m);

            if (Medicaments.Count > 0 && !isClicked)
                SelectMedoc = Medicaments.First();
        }

        // Quand on choisit un médicament, on pré-remplit la demande journalière avec
        // la moyenne réelle calculée sur les ventes enregistrées (si disponibles).
        partial void OnSelectMedocChanged(Medicament? value)
        {
            if (value == null) return;
            double moyenne = medicamentService.GetDemandeMoyenne(value.IdMedicament);
            if (moyenne > 0)
                Demande = (int)System.Math.Round(moyenne);
        }

        [RelayCommand]
        private void Predire()
        {
            if (SelectMedoc == null)
            {
                MessageBox.Show("Sélectionnez un médicament.", "Prévision",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            if (Jour <= 0 || Demande <= 0 || Quantite <= 0 || JourAppro <= 0)
            {
                Resultat = "Veuillez remplir tous les champs avec des valeurs positives.";
                Bgresult = "#F9E79F";
                Height = "50";
                return;
            }

            Height = "50";
            Stock = SelectMedoc.Stock;

            Stocks = rgk.Predire(Jour, SelectMedoc.Stock, Demande, JourAppro, Quantite);

            var rupture = Stocks.FirstOrDefault(s => s.Stock <= SelectMedoc.Seuil);
            if (rupture != null)
            {
                int jourCommande = System.Math.Max(1, rupture.Jour - 1);
                Resultat = $"Au jour {rupture.Jour}, le stock atteint un niveau critique ({rupture.Stock} restant). " +
                           $"Commandez avant le jour {jourCommande}.";
                Bgresult = "#E74C3C";
            }
            else
            {
                int dernier = Stocks.Count > 0 ? Stocks[^1].Stock : SelectMedoc.Stock;
                Resultat = $"Au jour {Jour}, votre stock prévisionnel sera de {dernier} unités. Aucune rupture détectée.";
                Bgresult = "#D0F0E0";
            }

            Series = new ISeries[]
            {
                new LineSeries<StockModel>
                {
                    Values = Stocks,
                    Mapping = (stockModel, index) => new Coordinate(index + 1, stockModel.Stock),
                    GeometryFill = null,
                    GeometryStroke = new SolidColorPaint(SKColors.Chocolate, 3),
                    Fill = null,
                    Stroke = new SolidColorPaint(SKColors.Green, 4)
                }
            };
        }
    }
}
