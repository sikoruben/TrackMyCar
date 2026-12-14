using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TrackMyCar.App.Services;
using TrackMyCar.Core.Interfaces;
using TrackMyCar.Core.Models;

namespace TrackMyCar.App.ViewModels;

public partial class SettingsViewModel : ObservableObject
{
    private readonly ISettingsService _settingsService;

    public IReadOnlyList<string> AvailableThemes { get; } =
        ["Light", "Dark"];

    public IReadOnlyList<string> AvailableCurrencies { get; } =
        ["RON", "EUR", "USD"];

    [ObservableProperty]
    private string selectedTheme = "Light";

    [ObservableProperty]
    private string selectedCurrency = "RON";

    [ObservableProperty]
    private bool confirmBeforeDelete = true;

    [ObservableProperty]
    private string upcomingServiceThresholdKm = "1000";

    [ObservableProperty]
    private string errorMessage = string.Empty;

    [ObservableProperty]
    private string statusMessage = string.Empty;

    [ObservableProperty]
    private bool isBusy;

    public SettingsViewModel(
        ISettingsService settingsService)
    {
        _settingsService = settingsService;
    }

    public async Task LoadAsync()
    {
        if (IsBusy)
        {
            return;
        }

        IsBusy = true;
        ClearMessages();

        try
        {
            AppSettings settings =
                await _settingsService.LoadAsync();

            SelectedTheme =
                AvailableThemes.Contains(settings.Theme)
                    ? settings.Theme
                    : "Light";

            SelectedCurrency =
                AvailableCurrencies.Contains(settings.Currency)
                    ? settings.Currency
                    : "RON";

            ConfirmBeforeDelete =
                settings.ConfirmBeforeDelete;

            UpcomingServiceThresholdKm =
                settings.UpcomingServiceThresholdKm.ToString();

            ThemeService.ApplyTheme(SelectedTheme);
        }
        catch (Exception exception)
        {
            ErrorMessage =
                $"Settings could not be loaded: {exception.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task SaveSettingsAsync()
    {
        if (IsBusy)
        {
            return;
        }

        ClearMessages();

        if (!int.TryParse(
                UpcomingServiceThresholdKm,
                out int threshold))
        {
            ErrorMessage =
                "Upcoming service threshold must be a whole number.";

            return;
        }

        if (threshold < 100 || threshold > 100000)
        {
            ErrorMessage =
                "Upcoming service threshold must be between 100 and 100000 km.";

            return;
        }

        IsBusy = true;

        try
        {
            var settings = new AppSettings
            {
                Theme = SelectedTheme,
                Currency = SelectedCurrency,
                ConfirmBeforeDelete = ConfirmBeforeDelete,
                UpcomingServiceThresholdKm = threshold
            };

            await _settingsService.SaveAsync(settings);

            ThemeService.ApplyTheme(SelectedTheme);

            StatusMessage =
                "Settings saved successfully.";
        }
        catch (Exception exception)
        {
            ErrorMessage =
                $"Settings could not be saved: {exception.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task ResetSettingsAsync()
    {
        SelectedTheme = "Light";
        SelectedCurrency = "RON";
        ConfirmBeforeDelete = true;
        UpcomingServiceThresholdKm = "1000";

        await SaveSettingsAsync();
    }

    private void ClearMessages()
    {
        ErrorMessage = string.Empty;
        StatusMessage = string.Empty;
    }
}