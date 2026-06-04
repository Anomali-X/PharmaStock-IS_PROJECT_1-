using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PharmaStock_1._0.Models;
using PharmaStock_1._0.Services;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using MaterialDesignThemes.Wpf;

namespace PharmaStock_1._0.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly ServiceMedico _service;
        public ObservableCollection<MenuModel> MenuModels { get; }
        private MenuModel _selectedMenuItem;

        [ObservableProperty]
        private string titre;

        [ObservableProperty]
        private PackIconKind icone;

        // Badge de notifications (alertes de stock + péremptions proches).
        [ObservableProperty]
        private int nbNotifications;

        [ObservableProperty]
        private bool aDesNotifications;

        // Icône du bouton de thème (lune en clair, soleil en sombre).
        [ObservableProperty]
        private PackIconKind themeIcon;

        [ObservableProperty]
        private string themeTooltip;

        // Utilisateur connecté
        public string NomUtilisateur => Session.NomUtilisateur;
        public string RoleUtilisateur => Session.CurrentUser?.Role ?? "";
        public string InitialeUtilisateur =>
            string.IsNullOrEmpty(Session.NomUtilisateur) || Session.NomUtilisateur == "—"
                ? "?" : Session.NomUtilisateur.Substring(0, 1).ToUpper();

        public MainViewModel()
        {
            _service = new ServiceMedico(DatabaseService.Default);

            MenuModels = new ObservableCollection<MenuModel>
            {
                new MenuModel(PackIconKind.MonitorDashboard, "Tableau de bord", typeof(Views.Dashboard)),
                new MenuModel(PackIconKind.Pill, "Stock", typeof(Views.Stock)),
                new MenuModel(PackIconKind.CartOutline, "Ventes", typeof(Views.Ventes)),
                new MenuModel(PackIconKind.ChartBellCurve, "Prévision", typeof(Views.Prevision)),
                new MenuModel(PackIconKind.History, "Historique", typeof(Views.Historique)),
                new MenuModel(PackIconKind.BellAlert, "Alertes", typeof(Views.Alert)),
                new MenuModel(PackIconKind.Cog, "Paramètres", typeof(Views.Settings)),
            };

            SelectedMenuItem = MenuModels.FirstOrDefault();

            RafraichirNotifications();
            MajThemeUi(ThemeService.Current);
            ThemeService.ThemeChanged += MajThemeUi;
        }

        public MenuModel SelectedMenuItem
        {
            get => _selectedMenuItem;
            set
            {
                if (SetProperty(ref _selectedMenuItem, value))
                {
                    if (value != null && RouteService.MainFrame != null)
                        NavigateToCommand.Execute(value);
                }
                if (_selectedMenuItem != null)
                {
                    Icone = _selectedMenuItem.IconKind;
                    Titre = _selectedMenuItem.Title;
                }
                RafraichirNotifications();
            }
        }

        public void RafraichirNotifications()
        {
            try
            {
                NbNotifications = _service.GetLowStockCount() + _service.GetPeremptionProcheCount(30);
                ADesNotifications = NbNotifications > 0;
            }
            catch { /* base indisponible au design-time */ }
        }

        private void MajThemeUi(AppTheme theme)
        {
            ThemeIcon = theme == AppTheme.Dark ? PackIconKind.WeatherSunny : PackIconKind.WeatherNight;
            ThemeTooltip = theme == AppTheme.Dark ? "Passer en thème clair" : "Passer en thème sombre";
        }

        [RelayCommand]
        private void BasculerTheme() => ThemeService.Toggle();

        [RelayCommand]
        private void Deconnexion()
        {
            var res = System.Windows.MessageBox.Show("Voulez-vous vous déconnecter ?", "Déconnexion",
                System.Windows.MessageBoxButton.YesNo, System.Windows.MessageBoxImage.Question);
            if (res == System.Windows.MessageBoxResult.Yes)
                (System.Windows.Application.Current as PharmaStock_1._0.App)?.Relogin();
        }

        [RelayCommand]
        private void OuvrirAlertes()
        {
            var item = MenuModels.FirstOrDefault(m => m.Page == typeof(Views.Alert));
            if (item != null) SelectedMenuItem = item;
        }

        [RelayCommand]
        public static void NavigateTo(MenuModel item)
        {
            if (item != null)
                RouteService.Navigate(Activator.CreateInstance(item.Page));
        }
    }
}
