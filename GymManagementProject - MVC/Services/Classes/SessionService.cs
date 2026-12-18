using GymManagementProject___MVC.Entities;
using GymManagementProject___MVC.Repositories.Interfaces;
using GymManagementProject___MVC.Services.Interfaces;
using GymManagementProject___MVC.ViewModels.Sessions;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagementProject___MVC.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly ISessionRepository _sessionRepository;
        private readonly ITrainerRepository _trainerRepository;

        public SessionService(ISessionRepository sessionRepository, ITrainerRepository trainerRepository)
        {
            _sessionRepository = sessionRepository;
            _trainerRepository = trainerRepository;
        }

        public async Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default)
        {
            var sessions = await _sessionRepository.GetAllAsync(ct);
            return sessions.Select(MapToViewModel);
        }

        public async Task<SessionViewModel?> GetSessionDetailsAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepository.GetByIdAsync(id, ct);
            return session is null ? null : MapToViewModel(session);
        }

        public async Task<SelectList> GetTrainersSelectListAsync(int? selectedTrainerId = null, CancellationToken ct = default)
        {
            var trainers = await _trainerRepository.GetAllAsync(ct);
            return new SelectList(trainers.OrderBy(t => t.Name), "Id", "Name", selectedTrainerId);
        }

        public async Task<bool> CreateSessionAsync(CreateSessionViewModel model, CancellationToken ct = default)
        {
            if (model.StartDate <= DateTime.Now || model.EndDate <= model.StartDate)
                return false;

            var trainer = await _trainerRepository.GetByIdAsync(model.TrainerId, ct);
            if (trainer is null)
                return false;

            var hasOverlap = await _sessionRepository.AnyAsync(
                s => s.TrainerId == model.TrainerId &&
                     s.StartDate < model.EndDate &&
                     model.StartDate < s.EndDate, ct);
            if (hasOverlap)
                return false;

            var session = new Session
            {
                Description = model.Description,
                Capacity = model.Capacity,
                StartDate = model.StartDate,
                EndDate = model.EndDate,
                TrainerId = model.TrainerId
            };

            await _sessionRepository.AddAsync(session, ct);
            return await _sessionRepository.SaveChangesAsync(ct) > 0;
        }

        public async Task<UpdateSessionViewModel?> GetSessionToUpdateAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepository.GetByIdAsync(id, ct);
            if (session is null || session.StartDate <= DateTime.Now)
                return null;

            return new UpdateSessionViewModel
            {
                Description = session.Description,
                StartDate = session.StartDate,
                EndDate = session.EndDate,
                TrainerId = session.TrainerId
            };
        }

        public async Task<bool> UpdateSessionAsync(int id, UpdateSessionViewModel model, CancellationToken ct = default)
        {
            var session = await _sessionRepository.GetByIdAsync(id, ct);
            if (session is null || session.StartDate <= DateTime.Now)
                return false;

            if (model.StartDate <= DateTime.Now || model.EndDate <= model.StartDate)
                return false;

            var trainer = await _trainerRepository.GetByIdAsync(model.TrainerId, ct);
            if (trainer is null)
                return false;

            var hasOverlap = await _sessionRepository.AnyAsync(
                s => s.Id != id &&
                     s.TrainerId == model.TrainerId &&
                     s.StartDate < model.EndDate &&
                     model.StartDate < s.EndDate, ct);
            if (hasOverlap)
                return false;

            session.Description = model.Description;
            session.StartDate = model.StartDate;
            session.EndDate = model.EndDate;
            session.TrainerId = model.TrainerId;
            session.UpdatedAt = DateTime.Now;

            return await _sessionRepository.SaveChangesAsync(ct) > 0;
        }

        public async Task<bool> DeleteSessionAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepository.GetByIdAsync(id, ct);
            if (session is null || session.StartDate <= DateTime.Now)
                return false;

            _sessionRepository.Delete(session);
            return await _sessionRepository.SaveChangesAsync(ct) > 0;
        }

        private static SessionViewModel MapToViewModel(Session session) => new()
        {
            Id = session.Id,
            Description = session.Description,
            Capacity = session.Capacity,
            StartDate = session.StartDate,
            EndDate = session.EndDate,
            TrainerName = session.Trainer.Name
        };
    }
}