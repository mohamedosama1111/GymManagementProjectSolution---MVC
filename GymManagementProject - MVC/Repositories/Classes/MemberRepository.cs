using GymManagementProject___MVC.Contexts;
using GymManagementProject___MVC.Entities;
using GymManagementProject___MVC.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementProject___MVC.Repositories.Classes
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default)
            => await _dbContext.Members.AsNoTracking().ToListAsync(ct);

        public async Task<Member?> GetByIdAsync(int id, CancellationToken ct = default)
            => await _dbContext.Members
                .Include(m => m.MemberSubscriptions)
                    .ThenInclude(ms => ms.Plan)
                .FirstOrDefaultAsync(m => m.Id == id, ct);

        public async Task AddAsync(Member member, CancellationToken ct = default)
            => await _dbContext.Members.AddAsync(member, ct);

        public void Delete(Member member)
            => _dbContext.Members.Remove(member);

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

        public async Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default)
            => await _dbContext.Members.AnyAsync(predicate, ct);
    }
}