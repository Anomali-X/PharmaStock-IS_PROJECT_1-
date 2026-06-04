using System;
using System.IO;
using System.Windows;
using System.Windows.Threading;
using PharmaStock_1._0.Services;
using PharmaStock_1._0.Views;

namespace PharmaStock_1._0
{
    /// <summary>
    /// Logique d'interaction pour App.xaml
    /// </summary>
    public partial class App : Application
    {
        private void OnStartup(object sender, StartupEventArgs e)
        {
            // Toute exception non gérée est affichée (et journalisée) au lieu de
            // fermer brutalement l'application.
            DispatcherUnhandledException += OnUnhandledException;

            // Applique le thème enregistré avant d'afficher la fenêtre.
            ThemeService.Apply(ThemeService.LoadSaved());

            var fenetre = new MainWindow();
            fenetre.Show();
        }

        private void OnUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            try
            {
                var log = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "erreurs.log");
                File.AppendAllText(log, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {e.Exception}\n\n");
            }
            catch { /* journalisation impossible : on continue */ }

            MessageBox.Show(
                "Une erreur est survenue :\n\n" + e.Exception.Message,
                "PharmaStock", MessageBoxButton.OK, MessageBoxImage.Error);

            // Empêche la fermeture de l'application.
            e.Handled = true;
        }
    }
}
