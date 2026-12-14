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
        IFuelEntryService fuelEntryService,
        IServiceEntryService serviceEntryService,
        IDashboardService dashboardService,
        IStatisticsService statisticsService,
        ISettingsService settingsService,
        IConfirmationService confirmationService)
    {
        DashboardViewModel =
            new DashboardViewModel(dashboardService);

        CarsViewModel =
            new CarsViewModel(
                carService,
                settingsService,
                confirmationService);

        FuelViewModel =
            new FuelViewModel(
                fuelEntryService,
                settingsService,
                confirmationService);

        ServicesViewModel =
            new ServicesViewModel(
                serviceEntryService,
                settingsService,
                confirmationService);

        StatisticsViewModel =
            new StatisticsViewModel(statisticsService);

        SettingsViewModel =
            new SettingsViewModel(settingsService);

        currentViewModel = DashboardViewModel;
    }

    public async Task InitializeAsync()
    {
        await SettingsViewModel.LoadAsync();

        await CarsViewModel.LoadAsync();

        await FuelViewModel.InitializeAsync(
            CarsViewModel.Cars);

        await ServicesViewModel.InitializeAsync(
            CarsViewModel.Cars);

        await DashboardViewModel.LoadAsync();

        await StatisticsViewModel.InitializeAsync(
            CarsViewModel.Cars);
    }

    [RelayCommand]
    private async Task ShowDashboardAsync()
    {
        await DashboardViewModel.LoadAsync();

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
    private async Task ShowServicesAsync()
    {
        await ServicesViewModel.InitializeAsync(
            CarsViewModel.Cars);

        CurrentViewModel = ServicesViewModel;
    }

    [RelayCommand]
    private async Task ShowStatisticsAsync()
    {
        await StatisticsViewModel.InitializeAsync(
            CarsViewModel.Cars);

        CurrentViewModel = StatisticsViewModel;
    }

    [RelayCommand]
    private async Task ShowSettingsAsync()
    {
        await SettingsViewModel.LoadAsync();

        CurrentViewModel = SettingsViewModel;
    }
}