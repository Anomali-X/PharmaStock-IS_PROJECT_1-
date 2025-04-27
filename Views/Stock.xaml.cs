using PharmaStock_1._0.ViewModels;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace PharmaStock_1._0.Views
{
    public partial class Stock : Page
    {

        public Stock()
        {
            InitializeComponent();
            DataContext = new StockViewModel();

        }
        /* public class Medicaments: INotifyPropertyChanged
         {
             private string nom;
             private int stocks;
             private int seuil;

             public string Nom
             {
                 get => nom;
                 set
                 {
                     if (nom != value)
                     {
                         nom = value;
                         OnPropertyChanged(nameof(Nom));
                     }
                 }
             }
             public int Stocks
             {
                 get => stocks;
                 set
                 {
                     if (stocks != value)
                     {
                         stocks = value;
                         OnPropertyChanged(nameof(Stocks));
                     }
                 }
             }
             public int Seuil
             {
                 get => seuil;
                 set
                 {
                     if (seuil != value)
                     {
                         seuil = value;
                         OnPropertyChanged(nameof(Seuil));
                     }
                 }
             }
             public string Etat
             {
                 get
                 {
                     if (Stocks == 0)
                         return "En rupture";
                     else if (Stocks <= Seuil)
                         return "Critique";
                     else
                         return "Bon";
                 }

             }

             private bool isEditable;
             public bool IsEditable
             {
                 get => isEditable;
                 set
                 {
                     if (isEditable != value)
                     {
                         isEditable = value;
                         OnPropertyChanged(nameof(IsEditable));
                     }
                 }
             }

             public event PropertyChangedEventHandler? PropertyChanged;
             protected void OnPropertyChanged(string name) =>
                 PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
         }

         public ObservableCollection<Medicaments> listeMedicaments { get; set; }
         public Stock()
         {
             InitializeComponent();

             listeMedicaments = new ObservableCollection<Medicaments>()
             {
                 new Medicaments { Nom = "Efferalgent", Stocks = 10, Seuil = 2 },

             };

             DataContext = this;
         }
         private void supBtn_Click(object sender, RoutedEventArgs e)
         {

         }

         private void modBtn_Click(object sender, RoutedEventArgs e)
         {

         }

         private string nomAny;

         public string NomAny
         {
             get { return nomAny; }
             set { nomAny = value; }
         }

     }*/
    }
}
