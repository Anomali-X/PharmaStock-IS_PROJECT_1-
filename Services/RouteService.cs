using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace PharmaStock_1._0.Services
{
    public class RouteService
    {
        public static Frame MainFrame { get; set; }

        public static void Navigate(object page, Action<object> initAction = null)
         {
            if (page is Page p)
            {
                initAction?.Invoke(p.DataContext);
                MainFrame?.Navigate(p);
            }
        }
    }
}
