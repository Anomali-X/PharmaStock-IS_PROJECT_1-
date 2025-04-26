using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;

namespace PharmaStock_1._0.ViewModels
{
    
    public partial class DashViewModel : ObservableObject
    {
        public DashViewModel() {
            Series = new ISeries[]
                {
                     new LineSeries<double>
                    {
                         Values = new List<double> { 3, 5, 2, 8, 6 },
                         Name = "Ventes"
                     }
                };

            Labels = new[] { "Jan", "Fév", "Mars", "Avr", "Mai" };

            YAxes = new Axis[]
        {
            new Axis
            {
                Name = "Valeurs",
                MinLimit = 0
            }
        };
        }

        [ObservableProperty]
        private ISeries[] series;

        [ObservableProperty]
        private string[] labels;

        [ObservableProperty]
        private Axis[] yAxes;
    }

    
}
