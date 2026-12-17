using GymManagementProject___MVC.Entities;
using System.Linq.Expressions;

namespace GymManagementProject___MVC.Repositories.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default);
        Task<Member?> GetByIdAsync(int id, CancellationToken ct = default);
        Task AddAsync(Member member, CancellationToken ct = default);
        void Delete(Member member);
        Task<int> SaveChangesAsync(CancellationToken ct = default);
        Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default);
    }
}