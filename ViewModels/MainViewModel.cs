using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PharmaStock_1._0.Models;
using PharmaStock_1._0.Services;
using PharmaStock_1._0.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MaterialDesignThemes.Wpf;
using System.Windows.Controls;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;



namespace PharmaStock_1._0.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        public ObservableCollection<MenuModel> MenuModels { get; }
        private MenuModel _selectedMenuItem;

        [ObservableProperty]
        private string titre;

        [ObservableProperty]
        private PackIconKind icone ;

        public MainViewModel() {

            Icone = PackIconKind.MonitorDashboard;
            Titre = "Tableau de bord";

            MenuModels = new ObservableCollection<MenuModel>
            {
                new MenuModel(PackIconKind.MonitorDashboard, "Tableau de bord" , typeof(Views.Dashboard)),
                new MenuModel(PackIconKind.Stocking, "Stock", typeof(Views.Stock)),
                new MenuModel(PackIconKind.Resistor, "Prevision Stock", typeof(Views.Prevision)),
                new MenuModel(PackIconKind.Alert, "Alerte" , typeof(Views.Alert)),
                new MenuModel(PackIconKind.Settings, "Paramètre" , typeof(Views.Settings)),
            };
        }
       
        public MenuModel SelectedMenuItem
        {
            get => _selectedMenuItem;
            set
            {
                if (SetProperty(ref _selectedMenuItem, value))
                {
                    if (value != null)
                        NavigateToCommand.Execute(value);
                }
                Icone = _selectedMenuItem.IconKind;
                Titre = _selectedMenuItem.Title;
            }
        }

        [RelayCommand]
        public static void NavigateTo(MenuModel item)
        {
            if (item != null) {
                RouteService.Navigate(Activator.CreateInstance(item.Page));
             }
        }
    }
}

