using Gym01.ViewModels.Sessions;
using Gym01.ViewModels.Trainers;

namespace Gym01.Services.Interfaces
{
    public interface ISessionService
    {
        Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default);
        Task<SessionDetailsViewModel?> GetSessionDetailsAsync(int id, CancellationToken ct = default);
        Task<IEnumerable<TrainerViewModel>> GetTrainersForSelectAsync(CancellationToken ct = default);
        Task<(bool Success, string Message)> CreateSessionAsync(CreateSessionViewModel model, CancellationToken ct = default);
        Task<UpdateSessionViewModel?> GetSessionToUpdateAsync(int id, CancellationToken ct = default); //null if not found or not upcoming
        Task<(bool Success, string Message)> UpdateSessionAsync(int id, UpdateSessionViewModel model, CancellationToken ct = default);
        Task<(bool Success, string Message)> DeleteSessionAsync(int id, CancellationToken ct = default);
    }
}