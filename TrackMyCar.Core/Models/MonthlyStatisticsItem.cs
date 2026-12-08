namespace TrackMyCar.Core.Models;

public class MonthlyStatisticsItem
{
    public DateTime MonthStart { get; set; }

    public string MonthLabel =>
        MonthStart.ToString("yyyy MMM");

    public decimal FuelCost { get; set; }

    public decimal ServiceCost { get; set; }

    public decimal TotalCost =>
        FuelCost + ServiceCost;

    public double FuelLiters { get; set; }

    public int FuelEntryCount { get; set; }

    public int ServiceEntryCount { get; set; }

    public int TotalEntryCount =>
        FuelEntryCount + ServiceEntryCount;

    public decimal MaximumMonthlyCost { get; set; } = 1;
}