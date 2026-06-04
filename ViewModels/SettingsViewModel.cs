using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PharmaStock_1._0.Services;
using System.IO;

namespace PharmaStock_1._0.ViewModels
{
    public partial class SettingsViewModel : ObservableObject
    {
        private readonly ServiceMedico medicamentService;

        [ObservableProperty]
        private int nbMedicaments;

        [ObservableProperty]
        private int stockTotal;

        [ObservableProperty]
        private int nbCritique;

        [ObservableProperty]
        private int nbPeremption;

        [ObservableProperty]
        private int nbMouvements;

        [ObservableProperty]
        private int ventesTotal;

        public string UtilisateurConnecte => Session.NomUtilisateur;

        [ObservableProperty]
        private string cheminBase = "pharmacie.db";

        [ObservableProperty]
        private string tailleBase = "—";

        [ObservableProperty]
        private bool modeSombre;

        public string Version => "PharmaStock 2.0";

        public SettingsViewModel()
        {
            medicamentService = new ServiceMedico(DatabaseService.Default);

            NbMedicaments = medicamentService.GetMedicamentsCount();
            StockTotal = medicamentService.GetTotalStock();
            NbCritique = medicamentService.GetLowStockCount();
            NbPeremption = medicamentService.GetPeremptionProcheCount(30);
            NbMouvements = medicamentService.GetMouvementsCount();
            VentesTotal = medicamentService.GetVentesTotal();

            var chemin = Path.Combine(Directory.GetCurrentDirectory(), "pharmacie.db");
            CheminBase = chemin;
            if (File.Exists(chemin))
            {
                double ko = new FileInfo(chemin).Length / 1024.0;
                TailleBase = $"{ko:0.0} Ko";
            }

            ModeSombre = ThemeService.Current == AppTheme.Dark;
        }

        // La case à cocher du thème déclenche la bascule.
        partial void OnModeSombreChanged(bool value)
        {
            var cible = value ? AppTheme.Dark : AppTheme.Light;
            if (ThemeService.Current != cible)
                ThemeService.Apply(cible);
        }
    }
}
