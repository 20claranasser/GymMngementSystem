using GymMangmentSystem.Entities;
using GymMangmentSystem.Reprositories.Classes;
using GymMangmentSystem.Reprositories.Interfaces;
using GymMngementSystem.Contexts;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagement.Repositories.Classes
{
    public class MembershipRepository
        : GenericRepository<MemberShip>, IMembershipRepository
    {
        private readonly GymDbContext _dbContext;

        public MembershipRepository(GymDbContext dbContext)
            : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public Task<bool> FirstOrDefaultAsync(Func<MemberShip, bool> value, CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<MemberShip>>
            GetAl1MembershipsWithMemberAndPlanAsync(
                Expression<Func<MemberShip, bool>>? predciate = null,
                CancellationToken ct = default)
        {
            IQueryable<MemberShip> query = _dbContext.MemberShip
                .AsNoTracking()
                .Include(m => m.Member)
                .Include(m => m.Plan);

            if (predciate != null)
            {
                query = query.Where(predciate);
            }

            return await query.ToListAsync(ct);
        }

        public async Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime now, CancellationToken ct = default)
        {
            return await _dbContext.MemberShip.Where(M => M.MemberId == memberId && M.EndDate > now).MaxAsync(M => (DateTime?)M.EndDate, ct);
        }
    }
}