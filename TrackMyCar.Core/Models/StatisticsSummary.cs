namespace TrackMyCar.Core.Models;

public class StatisticsSummary
{
    public decimal TotalFuelCost { get; set; }

    public decimal TotalServiceCost { get; set; }

    public decimal TotalCost =>
        TotalFuelCost + TotalServiceCost;

    public double TotalFuelLiters { get; set; }

    public int FuelEntryCount { get; set; }

    public int ServiceEntryCount { get; set; }

    public decimal AverageMonthlyCost { get; set; }

    public string MostExpensiveMonth { get; set; } = "No data";

    public decimal MostExpensiveMonthCost { get; set; }

    public List<MonthlyStatisticsItem> MonthlyItems { get; set; } = [];
}