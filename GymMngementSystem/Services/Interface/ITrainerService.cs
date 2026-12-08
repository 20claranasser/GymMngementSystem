using GymMangmentSystem.ViewModels.Trainers;

namespace GymMangmentSystem.Services.Interface
{
    public interface ITrainerService
    {
        Task<bool> CreateTrainerAsync(
            CreateTrainerViewModel createTrainer,
            CancellationToken ct = default);

        Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(
            CancellationToken ct = default);

        Task<TrainerDetailsViewModel?> GetTrainerDetailsAsync(
            int id, CancellationToken ct = default);

        Task<bool> UpdateTrainerAsync(
            TrainerDetailsViewModel model,
            CancellationToken ct = default);

        Task<bool> DeleteTrainerAsync(
            int id, CancellationToken ct = default);
    }
}