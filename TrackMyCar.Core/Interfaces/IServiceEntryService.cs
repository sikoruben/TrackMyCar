using TrackMyCar.Core.Models;

namespace TrackMyCar.Core.Interfaces;

public interface IServiceEntryService
{
    Task<IReadOnlyList<ServiceEntry>> GetByCarIdAsync(int carId);

    Task<ServiceEntry> AddAsync(ServiceEntry serviceEntry);

    Task UpdateAsync(ServiceEntry serviceEntry);

    Task DeleteAsync(int id);
}