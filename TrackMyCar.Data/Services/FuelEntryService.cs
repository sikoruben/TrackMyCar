using Microsoft.EntityFrameworkCore;
using TrackMyCar.Core.Interfaces;
using TrackMyCar.Core.Models;
using TrackMyCar.Data.Context;

namespace TrackMyCar.Data.Services;

public class FuelEntryService : IFuelEntryService
{
    private readonly DbContextOptions<TrackMyCarDbContext> _options;

    public FuelEntryService(
        DbContextOptions<TrackMyCarDbContext> options)
    {
        _options = options;
    }

    public async Task<IReadOnlyList<FuelEntry>> GetByCarIdAsync(
        int carId)
    {
        await using var context =
            new TrackMyCarDbContext(_options);

        return await context.FuelEntries
            .AsNoTracking()
            .Where(entry => entry.CarId == carId)
            .OrderByDescending(entry => entry.Date)
            .ThenByDescending(entry => entry.Mileage)
            .ToListAsync();
    }

    public async Task<FuelEntry> AddAsync(
        FuelEntry fuelEntry)
    {
        await using var context =
            new TrackMyCarDbContext(_options);

        context.FuelEntries.Add(fuelEntry);

        await context.SaveChangesAsync();

        return fuelEntry;
    }

    public async Task UpdateAsync(
        FuelEntry fuelEntry)
    {
        await using var context =
            new TrackMyCarDbContext(_options);

        FuelEntry? storedEntry =
            await context.FuelEntries
                .FirstOrDefaultAsync(
                    entry => entry.Id == fuelEntry.Id);

        if (storedEntry is null)
        {
            throw new InvalidOperationException(
                "The selected fuel entry could not be found.");
        }

        storedEntry.CarId = fuelEntry.CarId;
        storedEntry.Date = fuelEntry.Date;
        storedEntry.Mileage = fuelEntry.Mileage;
        storedEntry.Liters = fuelEntry.Liters;
        storedEntry.TotalPrice = fuelEntry.TotalPrice;

        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        await using var context =
            new TrackMyCarDbContext(_options);

        FuelEntry? storedEntry =
            await context.FuelEntries
                .FirstOrDefaultAsync(
                    entry => entry.Id == id);

        if (storedEntry is null)
        {
            return;
        }

        context.FuelEntries.Remove(storedEntry);

        await context.SaveChangesAsync();
    }
}