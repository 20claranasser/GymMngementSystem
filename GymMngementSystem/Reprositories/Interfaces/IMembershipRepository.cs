using System.Linq.Expressions;
using GymMangmentSystem.Entities;

namespace GymMangmentSystem.Reprositories.Interfaces
{
    public interface IMembershipRepository : IGenericRepository<MemberShip>
    {
        Task<IEnumerable<MemberShip>> GetAl1MembershipsWithMemberAndPlanAsync(Expression<Func<MemberShip, bool>>? predciate = null, CancellationToken ct = default);
    }
}
