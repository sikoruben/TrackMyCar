using TrackMyCar.Core.Models;

namespace TrackMyCar.Core.Interfaces;

public interface IFuelEntryService
{
    Task<IReadOnlyList<FuelEntry>> GetByCarIdAsync(int carId);

    Task<FuelEntry> AddAsync(FuelEntry fuelEntry);

    Task UpdateAsync(FuelEntry fuelEntry);

    Task DeleteAsync(int id);
}