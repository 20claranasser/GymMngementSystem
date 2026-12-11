using GymMangmentSystem.Entities;
using GymMangmentSystem.Reprositories.Interfaces;
using GymMngementSystem.Contexts;
using Microsoft.EntityFrameworkCore;

namespace GymMangmentSystem.Reprositories.Classes
{
    public class SessionRepository : GenericRepository<Session>, ISessionRepository
    {
        private readonly GymDbContext _dbContext;

        public SessionRepository(GymDbContext ctx) : base(ctx) => _dbContext = ctx;

        public IEnumerable<Session> GetAllWithTrainer()
            => _dbContext.Sessions
                         .AsNoTracking()
                         .Include(s => s.Trainer)
                         .OrderBy(s => s.startDate)
                         .ToList();

        public Session? GetByIdWithTrainer(int id)
            => _dbContext.Sessions
                         .AsNoTracking()
                         .Include(s => s.Trainer)
                         .FirstOrDefault(s => s.ID == id);

        public bool HasTrainerConflict(int trainerId, DateTime start, DateTime end, int? excludeSessionId = null)
            => _dbContext.Sessions.Any(s =>
                   s.TrainerId == trainerId
                   && (excludeSessionId == null || s.ID != excludeSessionId)
                   && s.startDate < end && start < s.endDate);   // time ranges overlap
    }
}
