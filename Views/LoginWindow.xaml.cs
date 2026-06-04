using PharmaStock_1._0.ViewModels;
using System.Windows;
using System.Windows.Input;

namespace PharmaStock_1._0.Views
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
            Loaded += (_, _) => NomBox.Focus();
        }

        private void Connexion_Click(object sender, RoutedEventArgs e) => Tenter();

        private void Mdp_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter) Tenter();
        }

        private void Tenter()
        {
            if (DataContext is LoginViewModel vm && vm.TryConnexion(MdpBox.Password))
            {
                DialogResult = true;
                Close();
            }
        }

        private void Fermer_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
