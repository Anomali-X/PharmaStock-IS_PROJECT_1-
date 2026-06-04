using PharmaStock_1._0.ViewModels;
using System.Windows.Controls;

namespace PharmaStock_1._0.Views
{
    /// <summary>
    /// Logique d'interaction pour Settings.xaml
    /// </summary>
    public partial class Settings : Page
    {
        public Settings()
        {
            InitializeComponent();
            DataContext = new SettingsViewModel();
        }
    }
}
