using TrackMyCar.Core.Models;

namespace TrackMyCar.Core.Interfaces;

public interface ISettingsService
{
    Task<AppSettings> LoadAsync();

    Task SaveAsync(AppSettings settings);
}