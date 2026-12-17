using GymManagementProject___MVC.Contexts;
using GymManagementProject___MVC.Entities;
using GymManagementProject___MVC.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagementProject___MVC.Repositories.Classes
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext _dbContext;

        public PlanRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default)
        {
            return await _dbContext.Plans.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct = default)
        {
            //return await _dbContext.Plans.FindAsync(new object[] { id }, cancellationToken: ct);
            return await _dbContext.Plans.FindAsync(new object[] { id }, cancellationToken: ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            //_dbContext.Plans.Update(plan);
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