using GymMangmentSystem.ViewModels.Analytics;

namespace GymMangmentSystem.Services.Interface
{
    public interface IAnalyticsService
    {
        Task<AnalyticsViewModel> GetAnalyticsAsync(CancellationToken ct = default);
    }
}
