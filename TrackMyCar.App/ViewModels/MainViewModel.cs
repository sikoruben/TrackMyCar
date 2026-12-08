using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TrackMyCar.Core.Interfaces;

namespace TrackMyCar.App.ViewModels;

public partial class MainViewModel : ObservableObject
{
    [ObservableProperty]
    private string applicationTitle = "TrackMyCar";

    [ObservableProperty]
    private ObservableObject currentViewModel;

    public DashboardViewModel DashboardViewModel { get; }

    public CarsViewModel CarsViewModel { get; }

    public FuelViewModel FuelViewModel { get; }

    public ServicesViewModel ServicesViewModel { get; }

    public StatisticsViewModel StatisticsViewModel { get; }

    public SettingsViewModel SettingsViewModel { get; }

    public MainViewModel(
        ICarService carService,
        IFuelEntryService fuelEntryService)
    {
        DashboardViewModel =
            new DashboardViewModel();

        CarsViewModel =
            new CarsViewModel(carService);

        FuelViewModel =
            new FuelViewModel(fuelEntryService);

        ServicesViewModel =
            new ServicesViewModel();

        StatisticsViewModel =
            new StatisticsViewModel();

        SettingsViewModel =
            new SettingsViewModel();

        currentViewModel = DashboardViewModel;
    }

    public async Task InitializeAsync()
    {
        await CarsViewModel.LoadAsync();

        await FuelViewModel.InitializeAsync(
            CarsViewModel.Cars);
    }

    [RelayCommand]
    private void ShowDashboard()
    {
        CurrentViewModel = DashboardViewModel;
    }

    [RelayCommand]
    private void ShowCars()
    {
        CurrentViewModel = CarsViewModel;
    }

    [RelayCommand]
    private async Task ShowFuelAsync()
    {
        await FuelViewModel.InitializeAsync(
            CarsViewModel.Cars);

        CurrentViewModel = FuelViewModel;
    }

    [RelayCommand]
    private void ShowServices()
    {
        CurrentViewModel = ServicesViewModel;
    }

    [RelayCommand]
    private void ShowStatistics()
    {
        CurrentViewModel = StatisticsViewModel;
    }

    [RelayCommand]
    private void ShowSettings()
    {
        CurrentViewModel = SettingsViewModel;
    }
}