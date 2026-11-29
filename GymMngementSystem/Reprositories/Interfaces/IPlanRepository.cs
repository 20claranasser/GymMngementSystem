using GymMangmentSystem.Entities;

namespace GymMangmentSystem.Reprositories.Interfaces
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetALLAsync(CancellationToken ct = default);

        Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default);

        Task<int> UpdateAsync(CancellationToken ct = default);
    }
}
