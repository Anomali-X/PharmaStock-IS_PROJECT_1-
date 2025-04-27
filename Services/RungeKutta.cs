using PharmaStock_1._0.Views;
using System;
using System.Collections.Generic;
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
            Console.WriteLine(a);
            return a;
        }

        public static int[] Predire(int nbrJour, int stockI, int demande, int dateAppro, int QuantAppro)
        {
            List<int> tableau = new List<int>();
            int h = 1;
            int t = 0;
            double w = stockI;

            double k1, k2, k3, k4;

            for (int i = 1; i <= nbrJour + 1; i++)
            {
                k1 = h * Fonction(demande, i, dateAppro, QuantAppro, w);
                k2 = h * Fonction(demande, i + (h / 2), dateAppro, QuantAppro, w + k1/2.0);
                k3 = h * Fonction(demande, i + (h / 2), dateAppro, QuantAppro, w+k2/2.0);
                k4 = h * Fonction(demande, i + h, dateAppro, QuantAppro,w + k3);

                Console.WriteLine("t = " + t + ",        w = " + w);

                w = w + (1.0f / 6.0f) * (k1 + 2 * k2 + 2 * k3 + k4);
                tableau.Add(Convert.ToInt16(w));
                t = t + h;
            }

            return tableau.ToArray();
        }
    }
}
