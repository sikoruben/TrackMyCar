using TrackMyCar.Core.Models;

namespace TrackMyCar.Core.Interfaces;

public interface ICarService
{
    Task<IReadOnlyList<Car>> GetAllAsync();

    Task<Car> AddAsync(Car car);

    Task UpdateAsync(Car car);

    Task DeleteAsync(int id);

    Task<bool> LicensePlateExistsAsync(
        string licensePlate,
        int? excludedCarId = null);
}
