using GymManagementProject___MVC.Contexts;
using GymManagementProject___MVC.Entities;
using GymManagementProject___MVC.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementProject___MVC.Repositories.Classes
{
    public class TrainerRepository : ITrainerRepository
    {
        private readonly GymDbContext _dbContext;

        public TrainerRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Trainer>> GetAllAsync(CancellationToken ct = default)
            => await _dbContext.Trainers.AsNoTracking().ToListAsync(ct);

        public async Task<Trainer?> GetByIdAsync(int id, CancellationToken ct = default)
            => await _dbContext.Trainers
                .Include(t => t.Sessions)
                .FirstOrDefaultAsync(t => t.Id == id, ct);

        public async Task AddAsync(Trainer trainer, CancellationToken ct = default)
            => await _dbContext.Trainers.AddAsync(trainer, ct);

        public void Delete(Trainer trainer)
            => _dbContext.Trainers.Remove(trainer);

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

        public async Task<bool> AnyAsync(Expression<Func<Trainer, bool>> predicate, CancellationToken ct = default)
            => await _dbContext.Trainers.AnyAsync(predicate, ct);
    }
}