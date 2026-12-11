using GymMangmentSystem.ViewModels.Sessions;

namespace GymMangmentSystem.Services.Interface
{
    public interface ISessionService
    {
        Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default);

        Task<SessionViewModel?> GetSessionDetailsAsync(int id, CancellationToken ct = default);

        // Returns null on success, otherwise an error message to show the user
        Task<string?> CreateSessionAsync(CreateSessionViewModel createSession, CancellationToken ct = default);

        // Returns null when the session is not found or is not upcoming
        Task<UpdateSessionViewModel?> GetSessionToUpdateAsync(int id, CancellationToken ct = default);

        // Returns null on success, otherwise an error message to show the user
        Task<string?> UpdateSessionAsync(int id, UpdateSessionViewModel updateSession, CancellationToken ct = default);

        Task<bool> DeleteSessionAsync(int id, CancellationToken ct = default);

        Task<IEnumerable<TrainerSelectListViewModel>> GetTrainersForDropDownAsync(CancellationToken ct = default);
    }
}
