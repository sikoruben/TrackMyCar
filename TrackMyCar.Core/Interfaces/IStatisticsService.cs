using TrackMyCar.Core.Models;

namespace TrackMyCar.Core.Interfaces;

public interface IStatisticsService
{
    Task<StatisticsSummary> GetStatisticsAsync(
        int? carId = null);
}