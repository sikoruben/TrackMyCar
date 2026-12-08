using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using TrackMyCar.Core.Interfaces;
using TrackMyCar.Core.Models;

namespace TrackMyCar.App.ViewModels;

public partial class DashboardViewModel : ObservableObject
{
    private readonly IDashboardService _dashboardService;

    public ObservableCollection<RecentActivityItem>
        RecentActivities { get; } = [];

    [ObservableProperty]
    private int vehicleCount;

    [ObservableProperty]
    private int fuelEntryCount;

    [ObservableProperty]
    private int serviceEntryCount;

    [ObservableProperty]
    private double totalFuelLiters;

    [ObservableProperty]
    private decimal totalFuelCost;

    [ObservableProperty]
    private decimal totalServiceCost;

    [ObservableProperty]
    private decimal totalCost;

    [ObservableProperty]
    private int upcomingServiceCount;

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private string errorMessage = string.Empty;

    public DashboardViewModel(
        IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    public async Task LoadAsync()
    {
        if (IsBusy)
        {
            return;
        }

        IsBusy = true;
        ErrorMessage = string.Empty;

        try
        {
            DashboardSummary summary =
                await _dashboardService.GetSummaryAsync();

            VehicleCount = summary.VehicleCount;
            FuelEntryCount = summary.FuelEntryCount;
            ServiceEntryCount = summary.ServiceEntryCount;
            TotalFuelLiters = summary.TotalFuelLiters;
            TotalFuelCost = summary.TotalFuelCost;
            TotalServiceCost = summary.TotalServiceCost;
            TotalCost = summary.TotalCost;
            UpcomingServiceCount =
                summary.UpcomingServiceCount;

            RecentActivities.Clear();

            foreach (
                RecentActivityItem activity
                in summary.RecentActivities)
            {
                RecentActivities.Add(activity);
            }
        }
        catch (Exception exception)
        {
            ErrorMessage =
                $"Dashboard data could not be loaded: {exception.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }
}