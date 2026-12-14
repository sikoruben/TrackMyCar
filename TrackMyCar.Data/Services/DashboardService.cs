using Microsoft.EntityFrameworkCore;
using TrackMyCar.Core.Interfaces;
using TrackMyCar.Core.Models;
using TrackMyCar.Data.Context;

namespace TrackMyCar.Data.Services;

public class DashboardService : IDashboardService
{
    private readonly DbContextOptions<TrackMyCarDbContext> _options;
    private readonly ISettingsService _settingsService;

    public DashboardService(
        DbContextOptions<TrackMyCarDbContext> options,
        ISettingsService settingsService)
    {
        _options = options;
        _settingsService = settingsService;
    }

    public async Task<DashboardSummary> GetSummaryAsync()
    {
        await using var context =
            new TrackMyCarDbContext(_options);

        AppSettings settings =
            await _settingsService.LoadAsync();

        List<Car> cars = await context.Cars
            .AsNoTracking()
            .ToListAsync();

        List<FuelEntry> fuelEntries =
            await context.FuelEntries
                .AsNoTracking()
                .ToListAsync();

        List<ServiceEntry> serviceEntries =
            await context.ServiceEntries
                .AsNoTracking()
                .ToListAsync();

        var carNames = cars.ToDictionary(
            car => car.Id,
            car => car.DisplayName);

        var summary = new DashboardSummary
        {
            VehicleCount = cars.Count,

            FuelEntryCount = fuelEntries.Count,

            ServiceEntryCount = serviceEntries.Count,

            TotalFuelLiters = fuelEntries.Sum(
                entry => entry.Liters),

            TotalFuelCost = fuelEntries.Sum(
                entry => entry.TotalPrice),

            TotalServiceCost = serviceEntries.Sum(
                entry => entry.Cost),

            UpcomingServiceCount =
                CalculateUpcomingServiceCount(
                    cars,
                    serviceEntries,
                    settings.UpcomingServiceThresholdKm)
        };

        IEnumerable<RecentActivityItem> fuelActivities =
            fuelEntries.Select(entry =>
                new RecentActivityItem
                {
                    ActivityType = "Fuel",

                    VehicleName = GetVehicleName(
                        carNames,
                        entry.CarId),

                    Description =
                        $"{entry.Liters:N2} L at {entry.Mileage:N0} km",

                    Date = entry.Date,

                    Cost = entry.TotalPrice
                });

        IEnumerable<RecentActivityItem> serviceActivities =
            serviceEntries.Select(entry =>
                new RecentActivityItem
                {
                    ActivityType = "Service",

                    VehicleName = GetVehicleName(
                        carNames,
                        entry.CarId),

                    Description = entry.Description,

                    Date = entry.Date,

                    Cost = entry.Cost
                });

        summary.RecentActivities =
            fuelActivities
                .Concat(serviceActivities)
                .OrderByDescending(activity => activity.Date)
                .ThenBy(activity => activity.VehicleName)
                .Take(8)
                .ToList();

        return summary;
    }

    private static int CalculateUpcomingServiceCount(
        IReadOnlyCollection<Car> cars,
        IReadOnlyCollection<ServiceEntry> serviceEntries,
        int thresholdKm)
    {
        int validThreshold = Math.Max(0, thresholdKm);

        var latestScheduledServices = serviceEntries
            .Where(entry => entry.NextServiceMileage.HasValue)
            .GroupBy(entry => entry.CarId)
            .Select(group => group
                .OrderByDescending(entry => entry.Date)
                .ThenByDescending(entry => entry.Mileage)
                .First())
            .ToDictionary(entry => entry.CarId);

        return cars.Count(car =>
        {
            if (!latestScheduledServices.TryGetValue(
                    car.Id,
                    out ServiceEntry? service))
            {
                return false;
            }

            if (!service.NextServiceMileage.HasValue)
            {
                return false;
            }

            int remainingDistance =
                service.NextServiceMileage.Value -
                car.CurrentMileage;

            return remainingDistance <= validThreshold;
        });
    }

    private static string GetVehicleName(
        IReadOnlyDictionary<int, string> carNames,
        int carId)
    {
        return carNames.TryGetValue(
            carId,
            out string? vehicleName)
            ? vehicleName
            : "Unknown vehicle";
    }
}