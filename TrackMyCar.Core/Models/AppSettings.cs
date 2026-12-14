namespace TrackMyCar.Core.Models;

public class AppSettings
{
    public string Theme { get; set; } = "Light";

    public string Currency { get; set; } = "RON";

    public bool ConfirmBeforeDelete { get; set; } = true;

    public int UpcomingServiceThresholdKm { get; set; } = 1000;
}