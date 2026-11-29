using GymMangmentSystem.Entities;
using System.Linq.Expressions;
using GymMangmentSystem.Entities;

namespace GymMangmentSystem.Reprositories.Interfaces
{
    public interface IMembershipRepository
    {
       Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> predicate, CancellationToken ct = default);
    }
}
