using GymManagementProject___MVC.Entities;
using System.Linq.Expressions;

namespace GymManagementProject___MVC.Repositories.Interfaces
{
    public interface ITrainerRepository
    {
        Task<IEnumerable<Trainer>> GetAllAsync(CancellationToken ct = default);
        Task<Trainer?> GetByIdAsync(int id, CancellationToken ct = default);
        Task AddAsync(Trainer trainer, CancellationToken ct = default);
        void Delete(Trainer trainer);
        Task<int> SaveChangesAsync(CancellationToken ct = default);
        Task<bool> AnyAsync(Expression<Func<Trainer, bool>> predicate, CancellationToken ct = default);
    }
}