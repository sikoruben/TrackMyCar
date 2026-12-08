using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TrackMyCar.Core.Interfaces;
using TrackMyCar.Core.Models;

namespace TrackMyCar.App.ViewModels;

public partial class StatisticsViewModel : ObservableObject
{
    private readonly IStatisticsService _statisticsService;

    public ObservableCollection<Car> Cars { get; } = [];

    public ObservableCollection<MonthlyStatisticsItem>
        MonthlyItems { get; } = [];

    [ObservableProperty]
    private Car? selectedCar;

    [ObservableProperty]
    private decimal totalFuelCost;

    [ObservableProperty]
    private decimal totalServiceCost;

    [ObservableProperty]
    private decimal totalCost;

    [ObservableProperty]
    private double totalFuelLiters;

    [ObservableProperty]
    private int fuelEntryCount;

    [ObservableProperty]
    private int serviceEntryCount;

    [ObservableProperty]
    private decimal averageMonthlyCost;

    [ObservableProperty]
    private string mostExpensiveMonth = "No data";

    [ObservableProperty]
    private decimal mostExpensiveMonthCost;

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private string errorMessage = string.Empty;

    public string SelectedVehicleText =>
        SelectedCar is null
            ? "All vehicles"
            : SelectedCar.DisplayName;

    public StatisticsViewModel(
        IStatisticsService statisticsService)
    {
        _statisticsService = statisticsService;
    }

    public async Task InitializeAsync(
        IEnumerable<Car> availableCars)
    {
        int? selectedCarId = SelectedCar?.Id;

        Cars.Clear();

        foreach (Car car in availableCars)
        {
            Cars.Add(car);
        }

        if (selectedCarId.HasValue)
        {
            SelectedCar = Cars.FirstOrDefault(
                car => car.Id == selectedCarId.Value);
        }

        await LoadAsync();
    }

    partial void OnSelectedCarChanged(Car? value)
    {
        OnPropertyChanged(
            nameof(SelectedVehicleText));
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        if (IsBusy)
        {
            return;
        }

        IsBusy = true;
        ErrorMessage = string.Empty;

        try
        {
            StatisticsSummary summary =
                await _statisticsService
                    .GetStatisticsAsync(
                        SelectedCar?.Id);

            TotalFuelCost =
                summary.TotalFuelCost;

            TotalServiceCost =
                summary.TotalServiceCost;

            TotalCost =
                summary.TotalCost;

            TotalFuelLiters =
                summary.TotalFuelLiters;

            FuelEntryCount =
                summary.FuelEntryCount;

            ServiceEntryCount =
                summary.ServiceEntryCount;

            AverageMonthlyCost =
                summary.AverageMonthlyCost;

            MostExpensiveMonth =
                summary.MostExpensiveMonth;

            MostExpensiveMonthCost =
                summary.MostExpensiveMonthCost;

            MonthlyItems.Clear();

            foreach (
                MonthlyStatisticsItem item
                in summary.MonthlyItems)
            {
                MonthlyItems.Add(item);
            }
        }
        catch (Exception exception)
        {
            ErrorMessage =
                $"Statistics could not be loaded: {exception.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task ShowAllVehiclesAsync()
    {
        SelectedCar = null;

        await LoadAsync();
    }

    [RelayCommand]
    private async Task ApplyVehicleFilterAsync()
    {
        await LoadAsync();
    }
}