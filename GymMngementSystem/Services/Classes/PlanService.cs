using GymManagement.Repositories.Classes;
using GymMangmentSystem.Reprositories.Interfaces;
using GymMangmentSystem.Services.Interface;
using GymMangmentSystem.ViewModels.Plans;

namespace GymMangmentSystem.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;

        public PlanService(
            IPlanRepository planRepository,
            IMembershipRepository membershipRepository)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetALLAsync(ct);

            var planViewModels = plans.Select(P => new PlanViewModel()
            {

                Id = P.ID,
                Name = P.Name,
                Description = P.Description,
                DurationDays = P.DurationDays,
                IsActive = P.isActive,
                Price = P.price,
            });
            return planViewModels;
        }

        public async Task<UpdatePlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);

            if (plan is null || !plan.isActive)
            {
                return null;
            }

            var HasCurrentMembershipsAsync = await _membershipRepository.AnyAsync(
                m => m.PlanId == id && m.EndDate > DateTime.Now, ct);

            if (HasCurrentMembershipsAsync)
            {
                return null;
            }

            var planViewModel = new UpdatePlanViewModel()
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.price
            };
            return planViewModel;
        }


        public async Task<bool> ToggleActivationAsync(int id, CancellationToken ct = default)
        {
            var plan = await this._planRepository.GetByIdAsync(id, ct);

            if (plan is null )
            {
                return false;
            }

            var HasCurrentMembershipsAsync = await _membershipRepository.AnyAsync(
                m => m.PlanId == id && m.EndDate > DateTime.Now, ct);

            if (HasCurrentMembershipsAsync)
            {
                return false;
            }
            plan.isActive = !plan.isActive;
            plan.UpdateAt = DateTime.Now;
            return await _planRepository.UpdateAsync(ct)>0;
            
        }

       

        public async Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel viewModel, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);

            if (plan is null || !plan.isActive)
            {
                return false;
            }

            var HasCurrentMembershipsAsync = await _membershipRepository.AnyAsync(
                m => m.PlanId == id && m.EndDate > DateTime.Now, ct);

            if (HasCurrentMembershipsAsync)
            {
                return false;
            }
            // Apply Update
           
            plan.Name = viewModel.PlanName;
            plan.price = viewModel.Price;
            plan.Description = viewModel.Description;
            plan.DurationDays = viewModel.DurationDays;
            plan.UpdateAt = DateTime.Now;
            // Save Changes
            var result = await _planRepository.UpdateAsync(ct);
            return result > 0;
        }
    }
}
