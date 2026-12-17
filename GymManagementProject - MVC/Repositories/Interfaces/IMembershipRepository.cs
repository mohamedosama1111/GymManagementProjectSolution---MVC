using GymManagementProject___MVC.Entities;
using System.Linq.Expressions;

namespace GymManagementProject___MVC.Repositories.Interfaces
{
    public interface IMembershipRepository
    {
        Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate, CancellationToken ct = default);
    }
}