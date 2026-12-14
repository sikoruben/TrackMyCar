using System.Windows;

namespace TrackMyCar.App.Services;

public static class ThemeService
{
    private const string LightThemePath =
        "Resources/Themes/LightTheme.xaml";

    private const string DarkThemePath =
        "Resources/Themes/DarkTheme.xaml";

    public static void ApplyTheme(string theme)
    {
        string normalizedTheme =
            string.Equals(
                theme,
                "Dark",
                StringComparison.OrdinalIgnoreCase)
                ? "Dark"
                : "Light";

        string selectedThemePath =
            normalizedTheme == "Dark"
                ? DarkThemePath
                : LightThemePath;

        ResourceDictionary applicationResources =
            Application.Current.Resources;

        ResourceDictionary? existingTheme =
            applicationResources.MergedDictionaries
                .FirstOrDefault(IsThemeDictionary);

        if (existingTheme is not null)
        {
            applicationResources.MergedDictionaries.Remove(
                existingTheme);
        }

        var newTheme = new ResourceDictionary
        {
            Source = new Uri(
                selectedThemePath,
                UriKind.Relative)
        };

        applicationResources.MergedDictionaries.Insert(
            0,
            newTheme);
    }

    private static bool IsThemeDictionary(
        ResourceDictionary dictionary)
    {
        string? source =
            dictionary.Source?.OriginalString;

        return source is not null &&
               (source.EndsWith(
                    "LightTheme.xaml",
                    StringComparison.OrdinalIgnoreCase) ||
                source.EndsWith(
                    "DarkTheme.xaml",
                    StringComparison.OrdinalIgnoreCase));
    }
}