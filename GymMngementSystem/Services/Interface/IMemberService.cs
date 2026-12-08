using GymMangmentSystem.ViewModels.Members;

namespace GymMangmentSystem.Services.Interface
{
    public interface IMemberService
    {
        Task<string> CreateMemberAsync(
            CreateMemberViewModel createMember,
            CancellationToken ct = default);

        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(
            CancellationToken ct = default);

        Task<MemberDetailsViewModel?> GetMemberDetailsAsync(
            int id,
            CancellationToken ct = default);

        Task<bool> DeleteMemberAsync(
            int id,
            CancellationToken ct = default);

        Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(
            int id,
            CancellationToken ct = default);

        Task<bool> UpdateMemberAsync(
            int id,
            UpdateMemberViewModel updateMember,
            CancellationToken ct = default);

        Task<string?> GetMemberPhotoAsync(int memberId, CancellationToken ct = default);
    }
}
