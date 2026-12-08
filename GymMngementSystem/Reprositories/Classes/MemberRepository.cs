
using GymMangmentSystem.Entities;
using GymMangmentSystem.Reprositories.Interfaces;
using GymMngementSystem.Contexts;
using Microsoft.EntityFrameworkCore;

namespace GymMangmentSystem.Reprositories.Classes
{
    public class MemberRepository
        : GenericRepository<Member>, IMemberRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext)
            : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Member?>
            GetMemberWithCurrentOrUpcomingMembershipAsync(
                int memberId,
                DateTime now,
                CancellationToken ct = default)
        {
            return await _dbContext.Members
                .AsNoTracking()
                .Include(m => m.Plans
                    .Where(mp => mp.EndDate > now)
                    .OrderBy(mp => mp.StartDate)
                    .Take(1))
                .ThenInclude(mp => mp.Plan)
                .FirstOrDefaultAsync(m => m.ID == memberId, ct);
        }

        public Task<string?> GetPhotoAsync(int memberId, CancellationToken ct = default)
        {
            return _dbContext.Members.AsNoTracking().Where(M => M.ID == memberId).Select(M => M.photo).FirstOrDefaultAsync(ct);
        }
    }
}
