using GymMangmentSystem.Entities;
using GymMangmentSystem.Reprositories.Interfaces;
using GymMangmentSystem.Services.Interface;
using GymMangmentSystem.ViewModels.Sessions;

namespace GymMangmentSystem.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly ISessionRepository _sessionRepository;
        private readonly ITrainerRepository _trainerRepository;

        public SessionService(
            ISessionRepository sessionRepository,
            ITrainerRepository trainerRepository)
        {
            _sessionRepository = sessionRepository;
            _trainerRepository = trainerRepository;
        }

        // Index
        public Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default)
        {
            var sessions = _sessionRepository.GetAllWithTrainer()
                .OrderByDescending(s => s.startDate)
                .Select(MapToViewModel)
                .ToList();

            return Task.FromResult<IEnumerable<SessionViewModel>>(sessions);
        }

        // Details
        public Task<SessionViewModel?> GetSessionDetailsAsync(int id, CancellationToken ct = default)
        {
            var session = _sessionRepository.GetByIdWithTrainer(id);

            return Task.FromResult(session is null ? null : MapToViewModel(session));
        }

        // Create
        public async Task<string?> CreateSessionAsync(CreateSessionViewModel createSession, CancellationToken ct = default)
        {
            // Rules: StartDate in the future, EndDate > StartDate, Capacity 1-25, Trainer must exist
            var ruleError = CheckDates(createSession.StartDate, createSession.EndDate);
            if (ruleError is not null) return ruleError;

            if (createSession.Capacity < 1 || createSession.Capacity > 25)
                return "Capacity must be between 1 and 25.";

            if (!await _trainerRepository.AnyAsync(t => t.ID == createSession.TrainerId, ct))
                return "The selected trainer doesn't exist.";

            if (_sessionRepository.HasTrainerConflict(createSession.TrainerId, createSession.StartDate, createSession.EndDate))
                return "This trainer already has a session at that time.";

            var session = new Session
            {
                Description = createSession.Description.Trim(),
                TrainerId = createSession.TrainerId,
                capacity = createSession.Capacity,
                startDate = createSession.StartDate,
                endDate = createSession.EndDate
            };

            var result = await _sessionRepository.AddAsync(session, ct);

            return result > 0 ? null : "Session could not be saved. Please try again.";
        }

        // Edit (GET)
        public async Task<UpdateSessionViewModel?> GetSessionToUpdateAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepository.FirstOrDefaultAsync(s => s.ID == id, ct: ct);

            // Only upcoming sessions can be edited
            if (session is null || session.startDate <= DateTime.Now)
                return null;

            return new UpdateSessionViewModel
            {
                Description = session.Description,
                TrainerId = session.TrainerId,
                StartDate = session.startDate,
                EndDate = session.endDate
            };
        }

        // Edit (POST)
        public async Task<string?> UpdateSessionAsync(int id, UpdateSessionViewModel updateSession, CancellationToken ct = default)
        {
            var session = await _sessionRepository.FirstOrDefaultAsync(s => s.ID == id, tracking: true, ct: ct);

            if (session is null)
                return "Session not found.";

            if (session.startDate <= DateTime.Now)
                return "Only upcoming sessions can be edited.";

            var ruleError = CheckDates(updateSession.StartDate, updateSession.EndDate);
            if (ruleError is not null) return ruleError;

            if (!await _trainerRepository.AnyAsync(t => t.ID == updateSession.TrainerId, ct))
                return "The selected trainer doesn't exist.";

            if (_sessionRepository.HasTrainerConflict(updateSession.TrainerId, updateSession.StartDate, updateSession.EndDate, id))
                return "This trainer already has a session at that time.";

            session.Description = updateSession.Description.Trim();
            session.TrainerId = updateSession.TrainerId;
            session.startDate = updateSession.StartDate;
            session.endDate = updateSession.EndDate;
            session.UpdateAt = DateTime.Now;

            var result = await _sessionRepository.UpdateAsync(session, ct);

            return result > 0 ? null : "Session could not be updated. Please try again.";
        }

        // Delete — only sessions that are not ongoing
        public async Task<bool> DeleteSessionAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepository.FirstOrDefaultAsync(s => s.ID == id, tracking: true, ct: ct);

            if (session is null)
                return false;

            var now = DateTime.Now;
            bool isOngoing = session.startDate <= now && session.endDate > now;

            if (isOngoing)
                return false;

            return await _sessionRepository.DeleteAsync(session, ct) > 0;
        }

        // Trainer dropdown
        public async Task<IEnumerable<TrainerSelectListViewModel>> GetTrainersForDropDownAsync(CancellationToken ct = default)
        {
            var trainers = await _trainerRepository.GetAllAsync(ct);

            return trainers
                .OrderBy(t => t.Name)
                .Select(t => new TrainerSelectListViewModel { Id = t.ID, Name = t.Name })
                .ToList();
        }

        private static string? CheckDates(DateTime start, DateTime end)
        {
            if (start <= DateTime.Now)
                return "Start date must be in the future.";

            if (end <= start)
                return "End date must be after the start date.";

            return null;
        }

        private static SessionViewModel MapToViewModel(Session session) => new()
        {
            Id = session.ID,
            Description = session.Description,
            TrainerName = session.Trainer?.Name ?? "—",
            Capacity = session.capacity,
            StartDate = session.startDate,
            EndDate = session.endDate
        };
    }
}
