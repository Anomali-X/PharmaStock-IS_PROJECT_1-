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
        // Vrai pendant la bascule de déconnexion (évite que la fermeture de
        // l'ancienne fenêtre ne quitte l'application).
        private bool _basculeEnCours;

        private void OnStartup(object sender, StartupEventArgs e)
        {
            // Toute exception non gérée est affichée (et journalisée) au lieu de
            // fermer brutalement l'application.
            DispatcherUnhandledException += OnUnhandledException;

            // L'application ne se ferme que sur fermeture explicite (gérée plus bas),
            // pas quand la fenêtre de login se ferme.
            ShutdownMode = ShutdownMode.OnExplicitShutdown;

            // Applique le thème enregistré avant d'afficher la fenêtre.
            ThemeService.Apply(ThemeService.LoadSaved());

            if (Connexion())
                OuvrirPrincipale();
            else
                Shutdown();
        }

        /// <summary>Affiche l'écran de connexion. Retourne true si l'utilisateur s'est authentifié.</summary>
        private bool Connexion()
        {
            var login = new LoginWindow();
            return login.ShowDialog() == true;
        }

        private void OuvrirPrincipale()
        {
            var fenetre = new MainWindow();
            MainWindow = fenetre;
            fenetre.Closed += (_, _) =>
            {
                // Fermeture via la croix (hors bascule de déconnexion) => on quitte.
                if (!_basculeEnCours)
                    Shutdown();
            };
            fenetre.Show();
        }

        /// <summary>Déconnexion : ferme la session, ré-affiche le login, ou quitte si annulé.</summary>
        public void Relogin()
        {
            var ancienne = MainWindow;
            Session.Deconnecter();

            if (Connexion())
            {
                _basculeEnCours = true;
                OuvrirPrincipale();
                ancienne?.Close();
                _basculeEnCours = false;
            }
            else
            {
                Shutdown();
            }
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
