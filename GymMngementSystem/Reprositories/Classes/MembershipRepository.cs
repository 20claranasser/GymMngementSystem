using GymMangmentSystem.Entities;
using GymMangmentSystem.Reprositories.Classes;
using GymMangmentSystem.Reprositories.Interfaces;
using GymMngementSystem.Contexts;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagement.Repositories.Classes

{
    public class MembershipRepository :GenericRepository<MemberShip> ,IMembershipRepository
    {
        private readonly GymDbContext _dbContext;

        public MembershipRepository(GymDbContext dbContext): base(dbContext)
        {
            this._dbContext = dbContext;
        }

        public async Task<IEnumerable<MemberShip>> GetAl1MembershipsWithMemberAndPlanAsync(Expression<Func<MemberShip, bool>>? predciate = null, CancellationToken ct = default)
        {
            return predciate is null ?
                await _dbContext.MemberShip.Include(M => M.Member).Include(M => M.Plan).ToListAsync(ct)
                : await _dbContext.MemberShip.AsNoTracking().Include(M => M.Member).Include(M => M.Plan).Where(predciate).ToListAsync(ct);
        }
    }
}