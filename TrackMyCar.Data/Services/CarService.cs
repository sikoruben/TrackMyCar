using Microsoft.EntityFrameworkCore;
using TrackMyCar.Core.Interfaces;
using TrackMyCar.Core.Models;
using TrackMyCar.Data.Context;

namespace TrackMyCar.Data.Services;

public class CarService : ICarService
{
    private readonly DbContextOptions<TrackMyCarDbContext> _options;

    public CarService(
        DbContextOptions<TrackMyCarDbContext> options)
    {
        _options = options;
    }

    public async Task<IReadOnlyList<Car>> GetAllAsync()
    {
        await using var context =
            new TrackMyCarDbContext(_options);

        return await context.Cars
            .AsNoTracking()
            .OrderBy(car => car.Brand)
            .ThenBy(car => car.Model)
            .ToListAsync();
    }

    public async Task<Car> AddAsync(Car car)
    {
        await using var context =
            new TrackMyCarDbContext(_options);

        context.Cars.Add(car);
        await context.SaveChangesAsync();

        return car;
    }

    public async Task UpdateAsync(Car car)
    {
        await using var context =
            new TrackMyCarDbContext(_options);

        Car? storedCar = await context.Cars
            .FirstOrDefaultAsync(item => item.Id == car.Id);

        if (storedCar is null)
        {
            throw new InvalidOperationException(
                "The selected vehicle could not be found.");
        }

        storedCar.Brand = car.Brand;
        storedCar.Model = car.Model;
        storedCar.LicensePlate = car.LicensePlate;
        storedCar.ProductionYear = car.ProductionYear;
        storedCar.CurrentMileage = car.CurrentMileage;

        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        await using var context =
            new TrackMyCarDbContext(_options);

        Car? storedCar = await context.Cars
            .FirstOrDefaultAsync(car => car.Id == id);

        if (storedCar is null)
        {
            return;
        }

        context.Cars.Remove(storedCar);
        await context.SaveChangesAsync();
    }

    public async Task<bool> LicensePlateExistsAsync(
        string licensePlate,
        int? excludedCarId = null)
    {
        string normalizedLicensePlate =
            licensePlate.Trim().ToUpperInvariant();

        await using var context =
            new TrackMyCarDbContext(_options);

        return await context.Cars.AnyAsync(car =>
            car.LicensePlate == normalizedLicensePlate &&
            (!excludedCarId.HasValue ||
             car.Id != excludedCarId.Value));
    }
}
