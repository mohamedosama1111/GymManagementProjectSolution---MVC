using GymManagementProject___MVC.Entities;
using System.Linq.Expressions;

namespace GymManagementProject___MVC.Repositories.Interfaces
{
    public interface ISessionRepository
    {
        Task<IEnumerable<Session>> GetAllAsync(CancellationToken ct = default);
        Task<Session?> GetByIdAsync(int id, CancellationToken ct = default);
        Task AddAsync(Session session, CancellationToken ct = default);
        void Delete(Session session);
        Task<int> SaveChangesAsync(CancellationToken ct = default);
        Task<bool> AnyAsync(Expression<Func<Session, bool>> predicate, CancellationToken ct = default);
    }
}