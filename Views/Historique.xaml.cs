using PharmaStock_1._0.ViewModels;
using System.Windows.Controls;

namespace PharmaStock_1._0.Views
{
    /// <summary>Logique d'interaction pour Historique.xaml</summary>
    public partial class Historique : Page
    {
        public Historique()
        {
            InitializeComponent();
            DataContext = new HistoriqueViewModel();
        }
    }
}
