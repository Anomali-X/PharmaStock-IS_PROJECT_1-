using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using PharmaStock_1._0.Services;
using LiveChartsCore.SkiaSharpView.Painting;
using PharmaStock_1._0.Models;

namespace PharmaStock_1._0.ViewModels
{
    
    public partial class DashViewModel : ObservableObject
    {
        private readonly ServiceMedico medicamentService;
        public DashViewModel() {
            // DATABASE
            var databaseService = new DatabaseService();
            medicamentService = new ServiceMedico(databaseService);

            var Stocks = medicamentService.GetMedicamentStock();

            // GRAPHE
            Series = new ISeries[]
            {
                new ColumnSeries<double>
                {
                    Values = Stocks,
                    Fill = new SolidColorPaint(SkiaSharp.SKColor.Parse("12513f"))
                }
            };

            XAxes = new Axis[]
            {
                new Axis
                {
                    Name = "Medicaments",
                    LabelsRotation = 0,
                    Labels = medicamentService.GetMedicamentName()
                }
            };

            // LES DEUX TEXTBOXS
            StockTotal = medicamentService.GetTotalStock();
            StockMoyenne = medicamentService.GetTotalStock() / medicamentService.GetMedicamentsCount();

            // PRODUIT DANS LE SEUIL

            ListeSous = medicamentService.GetMedicamentNameAndStock();

        }

        [ObservableProperty]
        private ISeries[] series;

        public Axis[] YAxes { get; set; } = new Axis[] 
        { 
            new Axis 
            { 
                Name = "Stocks"
            } 
        };

        private int stockTotal;

        public Axis[] XAxes { get; private set; }

        public int StockTotal
        {
            get { return stockTotal; }
            set { stockTotal = value; }
        }

        private int stockMoyenne;

        public int StockMoyenne
        {
            get { return stockMoyenne; }
            set { stockMoyenne = value; }
        }

        private List<NameAndStock> listeSous;
        public List<NameAndStock> ListeSous
        {
            get { return listeSous; }
            set { listeSous = value; }
        }


    }

    
}
