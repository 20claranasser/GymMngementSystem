using GymMangmentSystem.ViewModels.Membership;

namespace GymMangmentSystem.Services.Interface
{
    public interface IMembershipService
    {
        Task<IEnumerable<MembershipViewModel>> GetAllMembershipsWithPlanAndMemberAsync(CancellationToken ct = default);
        Task<IEnumerable<PlantSelectListViewModel>> GetPlansForDropDownAsync(CancellationToken ct = default);
        Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropDownAsync(CancellationToken ct = default);
        Task<bool> CreateMembershipAsync(CreateMemberShipViewModel createMembership, CancellationToken ct = default);
        Task<bool> CancelMembershipAsync(int memberId, CancellationToken ct = default);
    }
}