using PharmaStock_1._0.ViewModels;
using System.Windows.Controls;

namespace PharmaStock_1._0.Views
{
    /// <summary>Logique d'interaction pour Ventes.xaml</summary>
    public partial class Ventes : Page
    {
        public Ventes()
        {
            InitializeComponent();
            DataContext = new VentesViewModel();
        }
    }
}
