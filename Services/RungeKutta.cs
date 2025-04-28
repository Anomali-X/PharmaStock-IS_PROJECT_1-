using PharmaStock_1._0.Models;
using PharmaStock_1._0.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PharmaStock_1._0.Services
{
    public partial class RungeKutta
    {
        static double Fonction(int demande, int jour, int reapproFre, int reapproQua, double stock)
        {
            int appro = Reappro((int)jour, reapproFre, reapproQua);
            int demandeEffective = (stock >= demande) ? demande : (int)stock; 
            return appro - demandeEffective;
        }
        static int Reappro(int jour, int reapproFre, int reapproQua)
        {
            int a = (jour % reapproFre == 0 && jour != 0) ? reapproQua : 0;
            return a;
        }

        public ObservableCollection<StockModel> Predire(int nbrJour, int stockI, int demande, int dateAppro, int QuantAppro)
        {
            StockModel stock = new StockModel();
            ObservableCollection<StockModel> stocks = new ObservableCollection<StockModel>();

            int h = 1;
            int t = 0;
            double w = stockI;

            double k1, k2, k3, k4;

            for (int i = 0; i <= nbrJour; i++)
            {
                k1 = h * Fonction(demande, t, dateAppro, QuantAppro, w);
                k2 = h * Fonction(demande, t + (h / 2), dateAppro, QuantAppro, w + k1/2.0);
                k3 = h * Fonction(demande, t + (h / 2), dateAppro, QuantAppro, w+k2/2.0);
                k4 = h * Fonction(demande, t + h, dateAppro, QuantAppro,w + k3);
                stock = new StockModel()
                {
                    Stock = Convert.ToInt16(w),
                    Jour = t + 1,
                };

                w = w + (1.0f / 6.0f) * (k1 + 2 * k2 + 2 * k3 + k4);
                
                
                stocks.Add(stock);
                t = t + h;
               
                   
               
            }

            return stocks;
        }
    }
}
