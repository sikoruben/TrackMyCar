using TrackMyCar.Core.Models;

namespace TrackMyCar.Core.Interfaces;

public interface IDashboardService
{
    Task<DashboardSummary> GetSummaryAsync();
}