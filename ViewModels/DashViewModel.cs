using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.Generic;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using PharmaStock_1._0.Services;
using LiveChartsCore.SkiaSharpView.Painting;
using PharmaStock_1._0.Models;
using SkiaSharp;

namespace PharmaStock_1._0.ViewModels
{
    public partial class DashViewModel : ObservableObject
    {
        private readonly ServiceMedico medicamentService;

        public DashViewModel()
        {
            medicamentService = new ServiceMedico(DatabaseService.Default);

            var stocks = medicamentService.GetMedicamentStock();

            // Couleur de texte des axes : gris neutre, lisible en clair comme en sombre.
            var axisPaint = new SolidColorPaint(SKColor.Parse("#8194A1"));
            var separatorPaint = new SolidColorPaint(SKColor.Parse("#33808080"));

            // GRAPHE
            Series = new ISeries[]
            {
                new ColumnSeries<double>
                {
                    Name = "Stock",
                    Values = stocks,
                    Rx = 6, Ry = 6,
                    Fill = new SolidColorPaint(SKColor.Parse("#1FA98C"))
                }
            };

            XAxes = new Axis[]
            {
                new Axis
                {
                    Name = "Médicaments",
                    LabelsRotation = 15,
                    Labels = medicamentService.GetMedicamentName(),
                    LabelsPaint = axisPaint,
                    NamePaint = axisPaint,
                    SeparatorsPaint = separatorPaint
                }
            };

            YAxes = new Axis[]
            {
                new Axis
                {
                    Name = "Stocks",
                    LabelsPaint = axisPaint,
                    NamePaint = axisPaint,
                    SeparatorsPaint = separatorPaint
                }
            };

            // CARTES RÉCAPITULATIVES
            StockTotal = medicamentService.GetTotalStock();
            var count = medicamentService.GetMedicamentsCount();
            StockMoyenne = count > 0 ? StockTotal / count : 0;
            NbCritique = medicamentService.GetLowStockCount();
            NbPeremption = medicamentService.GetPeremptionProcheCount(30);

            // PRODUITS SOUS LE SEUIL
            ListeSous = medicamentService.GetMedicamentNameAndStock();
            AucunSousSeuil = ListeSous.Count == 0;
        }

        [ObservableProperty]
        private ISeries[] series = System.Array.Empty<ISeries>();

        public Axis[] YAxes { get; private set; } = System.Array.Empty<Axis>();

        public Axis[] XAxes { get; private set; } = System.Array.Empty<Axis>();

        [ObservableProperty]
        private int stockTotal;

        [ObservableProperty]
        private int stockMoyenne;

        [ObservableProperty]
        private int nbCritique;

        [ObservableProperty]
        private int nbPeremption;

        [ObservableProperty]
        private bool aucunSousSeuil;

        [ObservableProperty]
        private List<NameAndStock> listeSous = new();
    }
}
