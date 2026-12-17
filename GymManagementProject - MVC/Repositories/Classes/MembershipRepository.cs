using GymManagementProject___MVC.Contexts;
using GymManagementProject___MVC.Entities;
using GymManagementProject___MVC.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementProject___MVC.Repositories.Classes
{
    public class MembershipRepository : IMembershipRepository
    {
        private readonly GymDbContext _dbContext;

        public MembershipRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate, CancellationToken ct = default)
        {
            return await _dbContext.Memberships.AnyAsync(predicate, ct);
        }
    }
}