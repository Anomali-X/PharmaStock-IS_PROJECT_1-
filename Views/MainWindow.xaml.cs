using PharmaStock_1._0.Services;
using PharmaStock_1._0.ViewModels;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using System.Windows.Navigation;

namespace PharmaStock_1._0.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            RouteService.MainFrame = frame;

            frame.Navigated += OnFrameNavigated;

            if (DataContext is MainViewModel vm && vm.MenuModels.Count > 0)
            {
                vm.SelectedMenuItem = vm.MenuModels[0];
            }
        }

        // Petite transition de fondu + glissement à chaque changement de page.
        private void OnFrameNavigated(object sender, NavigationEventArgs e)
        {
            if (e.Content is UIElement element)
            {
                var fade = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(220))
                {
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
                };
                element.BeginAnimation(OpacityProperty, fade);
            }

            // Met à jour le badge de notifications après navigation (les données ont pu changer).
            if (DataContext is MainViewModel vm)
                vm.RafraichirNotifications();
        }
    }
}
