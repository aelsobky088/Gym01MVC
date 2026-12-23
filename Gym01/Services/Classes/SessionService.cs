using AutoMapper;
using Gym01.Repositories.Interfaces;
using Gym01.Services.Interfaces;
using Gym01.ViewModels.Sessions;
using Gym01.ViewModels.Trainers;

namespace Gym01.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly ISessionRepository _sessionRepo;
        private readonly ITrainerRepository _trainerRepo;
        private readonly IMapper _mapper;

        public SessionService(ISessionRepository sessionRepo,
                              ITrainerRepository trainerRepo,
                              IMapper mapper)
        {
            _sessionRepo = sessionRepo;
            _trainerRepo = trainerRepo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default)
        {
            var sessions = await _sessionRepo.GetAllWithTrainerAsync(ct);

            return _mapper.Map<IEnumerable<Session>, IEnumerable<SessionViewModel>>(sessions);
        }

        public async Task<SessionDetailsViewModel?> GetSessionDetailsAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepo.GetSessionWithTrainerAsync(id, ct);
            if (session is null)
                return null;

            return _mapper.Map<SessionDetailsViewModel>(session);
        }

        public async Task<IEnumerable<TrainerViewModel>> GetTrainersForSelectAsync(CancellationToken ct = default)
        {
            var trainers = await _trainerRepo.GetAllAsync(ct);

            return _mapper.Map<IEnumerable<Trainer>, IEnumerable<TrainerViewModel>>(trainers);
        }

        public async Task<(bool Success, string Message)> CreateSessionAsync(CreateSessionViewModel model, CancellationToken ct = default)
        {
            var error = await ValidateSessionAsync(null, model.TrainerId, model.StartDate, model.EndDate, ct);
            if (error is not null)
                return (false, error);

            var session = _mapper.Map<Session>(model);

            var result = await _sessionRepo.AddAsync(session, ct);
            return result > 0 ? (true, string.Empty) : (false, "Failed to save the session, please try again");
        }

        public async Task<UpdateSessionViewModel?> GetSessionToUpdateAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepo.FirstOrDefaultAsync(S => S.Id == id, false, ct);
            if (session is null)
                return null;

            // only upcoming sessions can be edited
            var isUpcoming = session.StartDate > DateTime.Now;
            if (!isUpcoming)
                return null;

            return _mapper.Map<UpdateSessionViewModel>(session);
        }

        public async Task<(bool Success, string Message)> UpdateSessionAsync(int id, UpdateSessionViewModel model, CancellationToken ct = default)
        {
            var session = await _sessionRepo.FirstOrDefaultAsync(S => S.Id == id, true, ct);
            if (session is null)
                return (false, "Session not found");

            var isUpcoming = session.StartDate > DateTime.Now;
            if (!isUpcoming)
                return (false, "Only upcoming sessions can be edited");

            var error = await ValidateSessionAsync(id, model.TrainerId, model.StartDate, model.EndDate, ct);
            if (error is not null)
                return (false, error);

            _mapper.Map<UpdateSessionViewModel, Session>(model, session);
            var result = await _sessionRepo.UpdateAsync(ct);
            return result > 0 ? (true, string.Empty) : (false, "No changes were saved");
        }

        public async Task<(bool Success, string Message)> DeleteSessionAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepo.FirstOrDefaultAsync(S => S.Id == id, true, ct);
            if (session is null)
                return (false, "Session not found");

            // only sessions that are not ongoing can be deleted
            var isOngoing = session.StartDate <= DateTime.Now && session.EndDate > DateTime.Now;
            if (isOngoing)
                return (false, "An ongoing session can't be deleted");

            var result = await _sessionRepo.DeleteAsync(session, ct);
            return result > 0 ? (true, string.Empty) : (false, "Failed to delete the session");
        }

        // returns the error message of the first rule that fails, or null if everything is valid
        private async Task<string?> ValidateSessionAsync(int? sessionId, int trainerId, DateTime startDate, DateTime endDate, CancellationToken ct)
        {
            if (startDate <= DateTime.Now)
                return "Start date must be in the future";

            if (endDate <= startDate)
                return "End date must be after the start date";

            var isTrainerExists = await _trainerRepo.AnyAsync(T => T.Id == trainerId, ct);
            if (!isTrainerExists)
                return "The selected trainer doesn't exist";

            // a trainer can't run two sessions at the same time
            var hasConflict = await _sessionRepo.AnyAsync(S => S.Id != sessionId
                                                            && S.TrainerId == trainerId
                                                            && S.StartDate < endDate
                                                            && startDate < S.EndDate, ct);
            if (hasConflict)
                return "This trainer already has a session at that time";

            return null;
        }
    }
}