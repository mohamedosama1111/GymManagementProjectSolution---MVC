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
            => await _dbContext.Memberships.AnyAsync(predicate, ct);

        public async Task<IEnumerable<Membership>> GetCurrentMembershipsAsync(CancellationToken ct = default)
            => await _dbContext.Memberships
                .AsNoTracking()
                .Include(m => m.Member)
                .Include(m => m.Plan)
                .Where(m => m.EndDate > DateTime.Now)
                .OrderBy(m => m.StartDate)
                .ToListAsync(ct);

        public async Task<Membership?> GetCurrentMembershipByMemberIdAsync(int memberId, CancellationToken ct = default)
            => await _dbContext.Memberships
                .Where(m => m.MemberId == memberId && m.EndDate > DateTime.Now)
                .OrderBy(m => m.StartDate)
                .FirstOrDefaultAsync(ct);

        public async Task AddAsync(Membership membership, CancellationToken ct = default)
            => await _dbContext.Memberships.AddAsync(membership, ct);

        public void Delete(Membership membership)
            => _dbContext.Memberships.Remove(membership);

        public async Task<int> SaveChangesAsync(CancellationToken ct = default)
        {
            try
            {
                return await _dbContext.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine($"{ex}");
                return 0;
            }
        }
    }
}