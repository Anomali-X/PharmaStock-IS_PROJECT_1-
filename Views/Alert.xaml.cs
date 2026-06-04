using PharmaStock_1._0.ViewModels;
using System.Windows.Controls;

namespace PharmaStock_1._0.Views
{
    /// <summary>
    /// Logique d'interaction pour Alert.xaml
    /// </summary>
    public partial class Alert : Page
    {
        public Alert()
        {
            InitializeComponent();
            DataContext = new AlertViewModel();
        }
    }
}
