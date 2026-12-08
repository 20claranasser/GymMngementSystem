using AutoMapper;
using GymManagement.Repositories.Classes;
using GymMangmentSystem.Entities;
using GymMangmentSystem.Reprositories.Interfaces;
using GymMangmentSystem.Services.Interface;
using GymMangmentSystem.ViewModels.Membership;

namespace GymMangmentSystem.Services.Classes
{
    public class MembershipService : IMembershipService
    {
        private readonly IMembershipRepository _membershipRepository;
        private readonly IMapper _mapper;
        private readonly IMemberRepository _memberRepository;
        private readonly IPlanRepository _planRepository;

        public MembershipService(
            IMembershipRepository membershipRepository,
            IMapper mapper,
            IMemberRepository memberRepository,
            IPlanRepository planRepository)
        {
            _membershipRepository = membershipRepository;
            _mapper = mapper;
            _memberRepository = memberRepository;
            _planRepository = planRepository;
        }

        public async Task<bool> CancelMembershipAsync(
            int memberId,
            CancellationToken ct = default)
        {
            if (memberId <= 0)
                return false;

            var now = DateTime.Now;

            // Find active or upcoming membership
            // Tracking must be true because we will update it
            var membership = await _membershipRepository.FirstOrDefaultAsync(
                m => m.MemberId == memberId && m.EndDate > now,
                tracking: true,
                ct: ct
            );

            if (membership == null)
                return false;

            if (membership.StartDate <= now)
            {
                // ACTIVE MEMBERSHIP
                // End the membership immediately

                membership.EndDate = now;
                membership.UpdateAt = now;

                return await _membershipRepository.UpdateAsync(
                    membership, ct
                ) > 0;
            }
            else
            {
                // UPCOMING MEMBERSHIP
                // Delete the future membership

                return await _membershipRepository.DeleteAsync(
                    membership, ct
                ) > 0;
            }
        }
        public async Task<bool> CreateMembershipAsync(CreateMemberShipViewModel createMembership, CancellationToken ct = default)
        {
            if (!await _memberRepository.AnyAsync(M => M.ID == createMembership.MemberId, ct))
                return false;

            var plan = await _planRepository.GetByIdAsync(createMembership.PlanId, ct);
            if (plan is null || !plan.isActive) return false;

            var startDate = createMembership.StartDate ?? DateTime.Now;
            if (startDate.Date < DateTime.Now.Date)
                return false;

            //logic

            var latestEndDate = await _membershipRepository.GetLatestEndDateAsync(createMembership.MemberId, DateTime.Now, ct);
            if (latestEndDate.HasValue && startDate < latestEndDate.Value)
                startDate = latestEndDate.Value;

            // Add Membership
            var memership = new MemberShip() {
                MemberId = createMembership.MemberId,
                PlanId = createMembership.PlanId,
                StartDate = startDate,
                EndDate = startDate.AddDays(plan.DurationDays)
            };
            return await _membershipRepository.AddAsync(memership, ct) > 0;            
        }

        // Get all memberships
        public async Task<IEnumerable<MembershipViewModel>>
            GetAllMembershipsAsync(CancellationToken ct = default)
        {
            var memberships = await _membershipRepository
                .GetAl1MembershipsWithMemberAndPlanAsync(ct: ct);

            return _mapper.Map<IEnumerable<MembershipViewModel>>(memberships);
        }

        public Task<IEnumerable<MembershipViewModel>> GetAllMembershipsWithPlanAndMemberAsync( CancellationToken ct = default)
        {
            return GetAllMembershipsAsync(ct);
        }


        // Get all plans
        public async Task<IEnumerable<PlantSelectListViewModel>>GetAllPlansAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync(ct);

            return _mapper.Map<IEnumerable<PlantSelectListViewModel>>(plans);
        }

        // Get all members for dropdown
        public async Task<IEnumerable<MemberSelectListViewModel>>GetMembersForDropDownAsync(CancellationToken cancellationToken = default)
        {
            var members = await _memberRepository.GetAllAsync(cancellationToken);

            return _mapper.Map<IEnumerable<MemberSelectListViewModel>>(members);
        }

        // Get plans for dropdown
        public async Task<IEnumerable<PlantSelectListViewModel>> GetPlansForDropDownAsync(CancellationToken cancellationToken = default)
        {
            var plans = await _planRepository.GetAllAsync(cancellationToken);

            var activePlans = plans.Where(p => p.isActive);

            return _mapper.Map<IEnumerable<PlantSelectListViewModel>>(activePlans);
        }
    }
}