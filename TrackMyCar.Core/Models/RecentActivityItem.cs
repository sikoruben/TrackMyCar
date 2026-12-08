namespace TrackMyCar.Core.Models;

public class RecentActivityItem
{
    public string ActivityType { get; set; } = string.Empty;

    public string VehicleName { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public DateTime Date { get; set; }

    public decimal Cost { get; set; }
}