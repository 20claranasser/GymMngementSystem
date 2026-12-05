using AutoMapper;
using GymManagement.Repositories.Classes;
using GymMangmentSystem.Reprositories.Interfaces;
using GymMangmentSystem.Services.Interface;
using GymMangmentSystem.ViewModels.Membership;

namespace GymMangmentSystem.Services.Classes
{
    public class MembershipService : IMembershipService
    {
        private readonly IMembershipRepository _membershipRepository;
        private readonly IMapper _mapper;

        public MembershipService(
        IMembershipRepository membershipRepository,
        IMapper mapper)
            { 
            _membershipRepository = membershipRepository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default)
        {
            var memberships = await _membershipRepository.GetAl1MembershipsWithMemberAndPlanAsync(ct: ct);

            // Mapping
            var membershipViewModels = _mapper.Map<IEnumerable<MembershipViewModel>>(memberships);

            return membershipViewModels;
        }
    }
}
