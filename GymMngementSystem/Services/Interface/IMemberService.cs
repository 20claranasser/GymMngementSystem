using GymMangmentSystem.ViewModels.Members;
using GymMangmentSystem.Entities;

namespace GymMangmentSystem.Services.Interface
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);
        Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default);

        Task<bool> CreateMemberAsync(CreateMemberViewModel createMember, CancellationToken ct = default);
    }
}
