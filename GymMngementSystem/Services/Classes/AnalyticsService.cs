using GymMangmentSystem.Reprositories.Interfaces;
using GymMangmentSystem.Services.Interface;
using GymMangmentSystem.ViewModels.Analytics;

namespace GymMangmentSystem.Services.Classes
{
    public class AnalyticsService : IAnalyticsService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly ITrainerRepository _trainerRepository;
        private readonly ISessionRepository _sessionRepository;
        private readonly IPlanRepository _planRepository;

        public AnalyticsService(
            IMemberRepository memberRepository,
            ITrainerRepository trainerRepository,
            ISessionRepository sessionRepository,
            IPlanRepository planRepository)
        {
            _memberRepository = memberRepository;
            _trainerRepository = trainerRepository;
            _sessionRepository = sessionRepository;
            _planRepository = planRepository;
        }

        // Every number is counted in the database (COUNT) — we never load the rows.
        // The calls run one after another because a DbContext can't run two queries at once.
        public async Task<AnalyticsViewModel> GetAnalyticsAsync(CancellationToken ct = default)
        {
            var now = DateTime.Now;

            return new AnalyticsViewModel
            {
                TotalMembers = await _memberRepository.CountAsync(ct: ct),

                // Active = has a membership running today
                ActiveMembers = await _memberRepository.CountAsync(
                    m => m.Plans.Any(ms => ms.StartDate <= now && ms.EndDate > now), ct),

                Trainers = await _trainerRepository.CountAsync(ct: ct),

                UpcomingSessions = await _sessionRepository.CountAsync(s => s.startDate > now, ct),
                OngoingSessions = await _sessionRepository.CountAsync(s => s.startDate <= now && s.endDate > now, ct),
                CompletedSessions = await _sessionRepository.CountAsync(s => s.endDate <= now, ct),

                ActivePlans = await _planRepository.CountAsync(p => p.isActive, ct)
            };
        }
    }
}
