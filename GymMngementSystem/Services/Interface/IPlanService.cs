using GymMangmentSystem.ViewModels.Plans;

namespace GymMangmentSystem.Services.Interface
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default);

        Task<UpdatePlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct = default);
        Task<bool>UpdatePlanAsync(int id, UpdatePlanViewModel viewModel, CancellationToken ct = default);
        Task<bool> ToggleActivationAsync(int id,CancellationToken ct = default);
    }
}
