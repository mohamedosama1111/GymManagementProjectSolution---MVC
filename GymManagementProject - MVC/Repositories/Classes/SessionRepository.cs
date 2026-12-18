using GymManagementProject___MVC.Contexts;
using GymManagementProject___MVC.Entities;
using GymManagementProject___MVC.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementProject___MVC.Repositories.Classes
{
    public class SessionRepository : ISessionRepository
    {
        private readonly GymDbContext _dbContext;

        public SessionRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Session>> GetAllAsync(CancellationToken ct = default)
            => await _dbContext.Sessions
                .AsNoTracking()
                .Include(s => s.Trainer)
                .OrderBy(s => s.StartDate)
                .ToListAsync(ct);

        public async Task<Session?> GetByIdAsync(int id, CancellationToken ct = default)
            => await _dbContext.Sessions
                .Include(s => s.Trainer)
                .FirstOrDefaultAsync(s => s.Id == id, ct);

        public async Task AddAsync(Session session, CancellationToken ct = default)
            => await _dbContext.Sessions.AddAsync(session, ct);

        public void Delete(Session session)
            => _dbContext.Sessions.Remove(session);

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

        public async Task<bool> AnyAsync(Expression<Func<Session, bool>> predicate, CancellationToken ct = default)
            => await _dbContext.Sessions.AnyAsync(predicate, ct);
    }
}