using GymManagementProject___MVC.Entities;
using System.Linq.Expressions;

namespace GymManagementProject___MVC.Repositories.Interfaces
{
    public interface IMembershipRepository
    {
        Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate, CancellationToken ct = default);
        Task<IEnumerable<Membership>> GetCurrentMembershipsAsync(CancellationToken ct = default);
        Task<Membership?> GetCurrentMembershipByMemberIdAsync(int memberId, CancellationToken ct = default);
        Task AddAsync(Membership membership, CancellationToken ct = default);
        void Delete(Membership membership);
        Task<int> SaveChangesAsync(CancellationToken ct = default);
    }
}