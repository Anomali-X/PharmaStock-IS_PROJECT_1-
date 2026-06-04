using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace PharmaStock_1._0.Services
{
    /// <summary>État d'un médicament =&gt; pinceau de couleur (résolu dynamiquement selon le thème).</summary>
    public class EtatToBrushConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var key = (value as string) switch
            {
                "Rupture" => "DangerBrush",
                "Critique" => "WarningBrush",
                "Bon" => "SuccessBrush",
                _ => "TextSecondaryBrush"
            };
            return Application.Current?.TryFindResource(key) as Brush ?? Brushes.Gray;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => Binding.DoNothing;
    }

    /// <summary>État =&gt; pinceau de fond doux (badge).</summary>
    public class EtatToSoftBrushConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var key = (value as string) switch
            {
                "Rupture" => "DangerSoftBrush",
                "Critique" => "WarningSoftBrush",
                "Bon" => "SuccessSoftBrush",
                _ => "SurfaceAltBrush"
            };
            return Application.Current?.TryFindResource(key) as Brush ?? Brushes.Gainsboro;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => Binding.DoNothing;
    }

    /// <summary>true =&gt; valeur "param" passée en paramètre comme couleur, sinon transparent. Sert aux filtres actifs.</summary>
    public class BoolToAccentConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool actif = value is bool b && b;
            var key = actif ? "AccentBrush" : "SurfaceAltBrush";
            return Application.Current?.TryFindResource(key) as Brush ?? Brushes.Transparent;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => Binding.DoNothing;
    }

    /// <summary>Fond d'une puce de filtre : accent si la valeur == paramètre, sinon surface secondaire.</summary>
    public class ChipActiveBgConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool actif = string.Equals(value?.ToString(), parameter?.ToString(), StringComparison.OrdinalIgnoreCase);
            return Application.Current?.TryFindResource(actif ? "AccentBrush" : "SurfaceAltBrush") as Brush ?? Brushes.Transparent;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => Binding.DoNothing;
    }

    /// <summary>Texte d'une puce de filtre : blanc si active, sinon texte secondaire.</summary>
    public class ChipActiveFgConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool actif = string.Equals(value?.ToString(), parameter?.ToString(), StringComparison.OrdinalIgnoreCase);
            if (actif) return Application.Current?.TryFindResource("OnAccentBrush") as Brush ?? Brushes.White;
            return Application.Current?.TryFindResource("TextSecondaryBrush") as Brush ?? Brushes.Gray;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => Binding.DoNothing;
    }

    /// <summary>Chaîne vide/null =&gt; Visible (affiche le texte indicatif), sinon Collapsed.</summary>
    public class EmptyStringToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            => string.IsNullOrEmpty(value as string) ? Visibility.Visible : Visibility.Collapsed;

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => Binding.DoNothing;
    }

    /// <summary>Une clé de ressource (string) =&gt; le pinceau correspondant du thème courant.</summary>
    public class ResourceKeyToBrushConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var key = value as string;
            if (string.IsNullOrEmpty(key)) return Brushes.Gray;
            return Application.Current?.TryFindResource(key) as Brush ?? Brushes.Gray;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => Binding.DoNothing;
    }

    /// <summary>Compare la valeur liée à un paramètre, retourne un booléen (utile pour styliser un filtre sélectionné).</summary>
    public class EqualityToBoolConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            => string.Equals(value?.ToString(), parameter?.ToString(), StringComparison.OrdinalIgnoreCase);

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => (value is bool b && b) ? parameter : Binding.DoNothing;
    }
}
