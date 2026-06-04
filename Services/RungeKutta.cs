using PharmaStock_1._0.Models;
using System;
using System.Collections.ObjectModel;

namespace PharmaStock_1._0.Services
{
    /// <summary>
    /// Prévision de l'évolution du stock par la méthode de Runge-Kutta d'ordre 4.
    /// Modèle : dStock/dt = réapprovisionnement(t) - demande effective.
    /// </summary>
    public class RungeKutta
    {
        private static double Fonction(int demande, double jour, int reapproFre, int reapproQua, double stock)
        {
            int appro = Reappro(jour, reapproFre, reapproQua);
            // On ne peut pas consommer plus que le stock disponible.
            double demandeEffective = (stock >= demande) ? demande : Math.Max(0, stock);
            return appro - demandeEffective;
        }

        private static int Reappro(double jour, int reapproFre, int reapproQua)
        {
            if (reapproFre <= 0) return 0;
            int j = (int)Math.Round(jour);
            return (j % reapproFre == 0 && j != 0) ? reapproQua : 0;
        }

        public ObservableCollection<StockModel> Predire(int nbrJour, int stockI, int demande, int dateAppro, int QuantAppro)
        {
            var stocks = new ObservableCollection<StockModel>();

            const double h = 1.0;   // pas d'un jour
            double t = 0;
            double w = stockI;

            for (int i = 0; i <= nbrJour; i++)
            {
                // Stock au jour courant (jamais négatif).
                stocks.Add(new StockModel
                {
                    Stock = (int)Math.Max(0, Math.Round(w)),
                    Jour = i + 1,
                }); 

                double k1 = h * Fonction(demande, t, dateAppro, QuantAppro, w);
                double k2 = h * Fonction(demande, t + h / 2.0, dateAppro, QuantAppro, w + k1 / 2.0);
                double k3 = h * Fonction(demande, t + h / 2.0, dateAppro, QuantAppro, w + k2 / 2.0);
                double k4 = h * Fonction(demande, t + h, dateAppro, QuantAppro, w + k3);

                w += (1.0 / 6.0) * (k1 + 2 * k2 + 2 * k3 + k4);
                if (w < 0) w = 0; // le stock physique ne descend pas sous 0
                t += h;
            }

            return stocks;
        }
    }
}
