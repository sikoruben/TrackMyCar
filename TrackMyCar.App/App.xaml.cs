using System.IO;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using TrackMyCar.App.Services;
using TrackMyCar.App.ViewModels;
using TrackMyCar.Core.Interfaces;
using TrackMyCar.Data.Context;
using TrackMyCar.Data.Services;

namespace TrackMyCar.App;

public partial class App : Application
{
    protected override async void OnStartup(
        StartupEventArgs e)
    {
        base.OnStartup(e);

        try
        {
            string applicationDataDirectory =
                Path.Combine(
                    Environment.GetFolderPath(
                        Environment.SpecialFolder.LocalApplicationData),
                    "TrackMyCar");

            Directory.CreateDirectory(applicationDataDirectory);

            string databasePath =
                Path.Combine(
                    applicationDataDirectory,
                    "trackmycar.db");

            string settingsPath =
                Path.Combine(
                    applicationDataDirectory,
                    "settings.json");

            var databaseOptions =
                new DbContextOptionsBuilder<TrackMyCarDbContext>()
                    .UseSqlite($"Data Source={databasePath}")
                    .Options;

            await using (
                var context =
                    new TrackMyCarDbContext(databaseOptions))
            {
                await context.Database.EnsureCreatedAsync();
            }

            ISettingsService settingsService =
                new SettingsService(settingsPath);

            IConfirmationService confirmationService =
                new ConfirmationService();

            ICarService carService =
                new CarService(databaseOptions);

            IFuelEntryService fuelEntryService =
                new FuelEntryService(databaseOptions);

            IServiceEntryService serviceEntryService =
                new ServiceEntryService(databaseOptions);

            IDashboardService dashboardService =
                new DashboardService(
                    databaseOptions,
                    settingsService);

            IStatisticsService statisticsService =
                new StatisticsService(databaseOptions);

            var mainViewModel =
                new MainViewModel(
                    carService,
                    fuelEntryService,
                    serviceEntryService,
                    dashboardService,
                    statisticsService,
                    settingsService,
                    confirmationService);

            await mainViewModel.InitializeAsync();

            var mainWindow =
                new MainWindow(mainViewModel);

            MainWindow = mainWindow;

            mainWindow.Show();
        }
        catch (Exception exception)
        {
            MessageBox.Show(
                $"The application could not start." +
                $"{Environment.NewLine}{Environment.NewLine}" +
                $"{exception.Message}",
                "TrackMyCar startup error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);

            Shutdown();
        }
    }
}