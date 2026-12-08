using System.Linq.Expressions;
using GymMangmentSystem.Entities;

namespace GymMangmentSystem.Reprositories.Interfaces
{
    public interface IMembershipRepository : IGenericRepository<MemberShip>
    {
        Task<bool> FirstOrDefaultAsync(Func<MemberShip, bool> value, CancellationToken ct);
        Task<IEnumerable<MemberShip>> GetAl1MembershipsWithMemberAndPlanAsync(Expression<Func<MemberShip, bool>>? predciate = null, CancellationToken ct = default);
        Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime now , CancellationToken ct = default); }
}