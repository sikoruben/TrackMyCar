namespace TrackMyCar.Core.Models;

public class DashboardSummary
{
    public int VehicleCount { get; set; }

    public int FuelEntryCount { get; set; }

    public int ServiceEntryCount { get; set; }

    public double TotalFuelLiters { get; set; }

    public decimal TotalFuelCost { get; set; }

    public decimal TotalServiceCost { get; set; }

    public decimal TotalCost =>
        TotalFuelCost + TotalServiceCost;

    public int UpcomingServiceCount { get; set; }

    public List<RecentActivityItem> RecentActivities { get; set; } = [];
}