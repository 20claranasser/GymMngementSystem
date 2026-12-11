using GymMangmentSystem.Entities;

namespace GymMangmentSystem.Reprositories.Interfaces
{
    public interface ISessionRepository : IGenericRepository<Session>
    {
        IEnumerable<Session> GetAllWithTrainer();
        Session? GetByIdWithTrainer(int id);

        // A trainer can't run two sessions at the same time.
        bool HasTrainerConflict(int trainerId, DateTime start, DateTime end, int? excludeSessionId = null);
    }
}
