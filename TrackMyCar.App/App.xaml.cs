using System.IO;
using System.Windows;
using Microsoft.EntityFrameworkCore;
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
                        Environment.SpecialFolder
                            .LocalApplicationData),
                    "TrackMyCar");

            Directory.CreateDirectory(
                applicationDataDirectory);

            string databasePath =
                Path.Combine(
                    applicationDataDirectory,
                    "trackmycar.db");

            var options =
                new DbContextOptionsBuilder
                    <TrackMyCarDbContext>()
                    .UseSqlite(
                        $"Data Source={databasePath}")
                    .Options;

            await using (
                var context =
                    new TrackMyCarDbContext(options))
            {
                await context.Database
                    .EnsureCreatedAsync();
            }

            ICarService carService =
                new CarService(options);

            IFuelEntryService fuelEntryService =
                new FuelEntryService(options);

            IServiceEntryService serviceEntryService =
                new ServiceEntryService(options);

            IDashboardService dashboardService =
                new DashboardService(options);

            IStatisticsService statisticsService =
                new StatisticsService(options);

            var mainViewModel =
                new MainViewModel(
                    carService,
                    fuelEntryService,
                    serviceEntryService,
                    dashboardService,
                    statisticsService);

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
                $"{Environment.NewLine}" +
                $"{Environment.NewLine}" +
                $"{exception.Message}",
                "TrackMyCar startup error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);

            Shutdown();
        }
    }
}