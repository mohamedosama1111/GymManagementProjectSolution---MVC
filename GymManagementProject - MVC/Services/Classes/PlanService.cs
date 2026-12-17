using GymManagementProject___MVC.Repositories.Interfaces;
using GymManagementProject___MVC.Services.Interfaces;
using GymManagementProject___MVC.ViewModels;

namespace GymManagementProject___MVC.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;

        public PlanService(IPlanRepository planRepository, IMembershipRepository membershipRepository)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }

        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync(ct);
            return plans.Select(p => new PlanViewModel()
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                DurationDays = p.DurationDays,
                Price = p.Price,
                IsActive = p.IsActive
            }).OrderBy(p => p.DurationDays);
        }

        public async Task<UpdatePlanViewModel?> GetPlanToUpdateAsync(int planId, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(planId, ct);
            if (plan is null || !plan.IsActive)
                return null;

            if (await HasCurrentMembershipsAsync(planId, ct))
                return null;

            return new UpdatePlanViewModel()
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price
            };
        }

        public async Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel model, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(id, ct);
            if (plan is null || !plan.IsActive)
                return false;

            if (await HasCurrentMembershipsAsync(id, ct))
                return false;

            plan.Description = model.Description;
            plan.Price = model.Price;
            plan.DurationDays = model.DurationDays;
            plan.UpdatedAt = DateTime.Now;

            return await _planRepository.UpdateAsync(ct) > 0;
        }

        public async Task<bool> ToggleActivationAsync(int planId, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(planId, ct);
            if (plan is null || (plan.IsActive && await HasCurrentMembershipsAsync(planId, ct)))
                return false;

            //Active ==> Inactive , Inactive ==> Active
            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;

            return await _planRepository.UpdateAsync(ct) > 0;
        }

        private async Task<bool> HasCurrentMembershipsAsync(int planId, CancellationToken ct = default)
        {
            return await _membershipRepository.AnyAsync(m => m.PlanId == planId && m.EndDate > DateTime.Now, ct);
        }
    }
}