using GymMangmentSystem.ViewModels.Membership;

namespace GymMangmentSystem.Services.Interface
{
    public interface IMembershipService
    {
        Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default);
    }
}
