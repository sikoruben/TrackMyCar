using Microsoft.EntityFrameworkCore;
using TrackMyCar.Core.Interfaces;
using TrackMyCar.Core.Models;
using TrackMyCar.Data.Context;

namespace TrackMyCar.Data.Services;

public class StatisticsService : IStatisticsService
{
    private readonly DbContextOptions<TrackMyCarDbContext> _options;

    public StatisticsService(
        DbContextOptions<TrackMyCarDbContext> options)
    {
        _options = options;
    }

    public async Task<StatisticsSummary> GetStatisticsAsync(
        int? carId = null)
    {
        await using var context =
            new TrackMyCarDbContext(_options);

        IQueryable<FuelEntry> fuelQuery =
            context.FuelEntries.AsNoTracking();

        IQueryable<ServiceEntry> serviceQuery =
            context.ServiceEntries.AsNoTracking();

        if (carId.HasValue)
        {
            fuelQuery = fuelQuery.Where(
                entry => entry.CarId == carId.Value);

            serviceQuery = serviceQuery.Where(
                entry => entry.CarId == carId.Value);
        }

        List<FuelEntry> fuelEntries =
            await fuelQuery.ToListAsync();

        List<ServiceEntry> serviceEntries =
            await serviceQuery.ToListAsync();

        List<MonthlyStatisticsItem> monthlyItems =
            CreateMonthlyStatistics(
                fuelEntries,
                serviceEntries);

        var summary = new StatisticsSummary
        {
            TotalFuelCost = fuelEntries.Sum(
                entry => entry.TotalPrice),

            TotalServiceCost = serviceEntries.Sum(
                entry => entry.Cost),

            TotalFuelLiters = fuelEntries.Sum(
                entry => entry.Liters),

            FuelEntryCount = fuelEntries.Count,

            ServiceEntryCount = serviceEntries.Count,

            MonthlyItems = monthlyItems
        };

        if (monthlyItems.Count > 0)
        {
            summary.AverageMonthlyCost =
                monthlyItems.Average(
                    item => item.TotalCost);

            MonthlyStatisticsItem mostExpensiveMonth =
                monthlyItems
                    .OrderByDescending(
                        item => item.TotalCost)
                    .First();

            summary.MostExpensiveMonth =
                mostExpensiveMonth.MonthLabel;

            summary.MostExpensiveMonthCost =
                mostExpensiveMonth.TotalCost;
        }

        return summary;
    }

    private static List<MonthlyStatisticsItem>
        CreateMonthlyStatistics(
            IReadOnlyCollection<FuelEntry> fuelEntries,
            IReadOnlyCollection<ServiceEntry> serviceEntries)
    {
        var fuelByMonth =
            fuelEntries
                .GroupBy(entry =>
                    new DateTime(
                        entry.Date.Year,
                        entry.Date.Month,
                        1))
                .ToDictionary(
                    group => group.Key,
                    group => new
                    {
                        Cost = group.Sum(
                            entry => entry.TotalPrice),

                        Liters = group.Sum(
                            entry => entry.Liters),

                        Count = group.Count()
                    });

        var servicesByMonth =
            serviceEntries
                .GroupBy(entry =>
                    new DateTime(
                        entry.Date.Year,
                        entry.Date.Month,
                        1))
                .ToDictionary(
                    group => group.Key,
                    group => new
                    {
                        Cost = group.Sum(
                            entry => entry.Cost),

                        Count = group.Count()
                    });

        List<DateTime> months =
            fuelByMonth.Keys
                .Concat(servicesByMonth.Keys)
                .Distinct()
                .OrderBy(month => month)
                .ToList();

        var monthlyItems =
            months.Select(month =>
            {
                fuelByMonth.TryGetValue(
                    month,
                    out var fuelData);

                servicesByMonth.TryGetValue(
                    month,
                    out var serviceData);

                return new MonthlyStatisticsItem
                {
                    MonthStart = month,
                    FuelCost = fuelData?.Cost ?? 0,
                    ServiceCost = serviceData?.Cost ?? 0,
                    FuelLiters = fuelData?.Liters ?? 0,
                    FuelEntryCount = fuelData?.Count ?? 0,
                    ServiceEntryCount =
                        serviceData?.Count ?? 0
                };
            })
            .ToList();

        decimal maximumMonthlyCost =
            monthlyItems.Count == 0
                ? 1
                : Math.Max(
                    1,
                    monthlyItems.Max(
                        item => item.TotalCost));

        foreach (
            MonthlyStatisticsItem item
            in monthlyItems)
        {
            item.MaximumMonthlyCost =
                maximumMonthlyCost;
        }

        return monthlyItems;
    }
}