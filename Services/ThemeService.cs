using System;
using System.IO;
using System.Linq;
using System.Windows;

namespace PharmaStock_1._0.Services
{
    public enum AppTheme { Light, Dark }

    /// <summary>
    /// Gère le thème clair / sombre en échangeant à chaud le dictionnaire de
    /// ressources de couleurs. Tous les contrôles référencent ces couleurs via
    /// {DynamicResource ...}, la bascule est donc instantanée.
    /// </summary>
    public static class ThemeService
    {
        private const string LightUri = "Themes/LightTheme.xaml";
        private const string DarkUri = "Themes/DarkTheme.xaml";

        public static AppTheme Current { get; private set; } = AppTheme.Light;

        /// <summary>Déclenché après chaque changement de thème.</summary>
        public static event Action<AppTheme>? ThemeChanged;

        public static void Apply(AppTheme theme)
        {
            var app = Application.Current;
            if (app == null) return;

            var newUri = new Uri(theme == AppTheme.Dark ? DarkUri : LightUri, UriKind.Relative);
            var newDict = new ResourceDictionary { Source = newUri };

            // Retire l'ancien dictionnaire de thème (celui qui contient BackgroundColor).
            var ancien = app.Resources.MergedDictionaries
                .FirstOrDefault(d => d.Source != null &&
                    (d.Source.OriginalString.Contains("LightTheme") ||
                     d.Source.OriginalString.Contains("DarkTheme")));

            if (ancien != null)
                app.Resources.MergedDictionaries.Remove(ancien);

            // Insère en première position pour que les styles le voient.
            app.Resources.MergedDictionaries.Insert(0, newDict);

            Current = theme;
            Save(theme);
            ThemeChanged?.Invoke(theme);
        }

        public static AppTheme Toggle()
        {
            Apply(Current == AppTheme.Light ? AppTheme.Dark : AppTheme.Light);
            return Current;
        }

        // -------- Persistance simple (fichier texte à côté de l'exécutable) --------
        private static string PrefPath =>
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "theme.pref");

        public static AppTheme LoadSaved()
        {
            try
            {
                if (File.Exists(PrefPath) &&
                    string.Equals(File.ReadAllText(PrefPath).Trim(), "Dark", StringComparison.OrdinalIgnoreCase))
                    return AppTheme.Dark;
            }
            catch { /* préférence illisible : thème clair par défaut */ }
            return AppTheme.Light;
        }

        private static void Save(AppTheme theme)
        {
            try { File.WriteAllText(PrefPath, theme.ToString()); }
            catch { /* écriture impossible : ignoré */ }
        }
    }
}
