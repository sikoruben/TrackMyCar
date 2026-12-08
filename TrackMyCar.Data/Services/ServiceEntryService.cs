using Microsoft.EntityFrameworkCore;
using TrackMyCar.Core.Interfaces;
using TrackMyCar.Core.Models;
using TrackMyCar.Data.Context;

namespace TrackMyCar.Data.Services;

public class ServiceEntryService : IServiceEntryService
{
    private readonly DbContextOptions<TrackMyCarDbContext> _options;

    public ServiceEntryService(
        DbContextOptions<TrackMyCarDbContext> options)
    {
        _options = options;
    }

    public async Task<IReadOnlyList<ServiceEntry>> GetByCarIdAsync(
        int carId)
    {
        await using var context =
            new TrackMyCarDbContext(_options);

        return await context.ServiceEntries
            .AsNoTracking()
            .Where(entry => entry.CarId == carId)
            .OrderByDescending(entry => entry.Date)
            .ThenByDescending(entry => entry.Mileage)
            .ToListAsync();
    }

    public async Task<ServiceEntry> AddAsync(
        ServiceEntry serviceEntry)
    {
        await using var context =
            new TrackMyCarDbContext(_options);

        context.ServiceEntries.Add(serviceEntry);

        await context.SaveChangesAsync();

        return serviceEntry;
    }

    public async Task UpdateAsync(
        ServiceEntry serviceEntry)
    {
        await using var context =
            new TrackMyCarDbContext(_options);

        ServiceEntry? storedEntry =
            await context.ServiceEntries
                .FirstOrDefaultAsync(
                    entry => entry.Id == serviceEntry.Id);

        if (storedEntry is null)
        {
            throw new InvalidOperationException(
                "The selected service entry could not be found.");
        }

        storedEntry.CarId = serviceEntry.CarId;
        storedEntry.Date = serviceEntry.Date;
        storedEntry.Mileage = serviceEntry.Mileage;
        storedEntry.Description = serviceEntry.Description;
        storedEntry.Cost = serviceEntry.Cost;
        storedEntry.NextServiceMileage =
            serviceEntry.NextServiceMileage;

        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        await using var context =
            new TrackMyCarDbContext(_options);

        ServiceEntry? storedEntry =
            await context.ServiceEntries
                .FirstOrDefaultAsync(entry => entry.Id == id);

        if (storedEntry is null)
        {
            return;
        }

        context.ServiceEntries.Remove(storedEntry);

        await context.SaveChangesAsync();
    }
}