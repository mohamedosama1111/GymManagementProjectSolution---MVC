using GymManagementProject___MVC.ViewModels.Sessions;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagementProject___MVC.Services.Interfaces
{
    public interface ISessionService
    {
        Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default);
        Task<SessionViewModel?> GetSessionDetailsAsync(int id, CancellationToken ct = default);
        Task<SelectList> GetTrainersSelectListAsync(int? selectedTrainerId = null, CancellationToken ct = default);
        Task<bool> CreateSessionAsync(CreateSessionViewModel model, CancellationToken ct = default);
        Task<UpdateSessionViewModel?> GetSessionToUpdateAsync(int id, CancellationToken ct = default);
        Task<bool> UpdateSessionAsync(int id, UpdateSessionViewModel model, CancellationToken ct = default);
        Task<bool> DeleteSessionAsync(int id, CancellationToken ct = default);
    }
}