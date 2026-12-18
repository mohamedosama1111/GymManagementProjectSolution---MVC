using GymManagementProject___MVC.Entities;
using GymManagementProject___MVC.Repositories.Interfaces;
using GymManagementProject___MVC.Services.Interfaces;
using GymManagementProject___MVC.ViewModels.Memberships;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagementProject___MVC.Services.Classes
{
    public class MembershipService : IMembershipService
    {
        private readonly IMembershipRepository _membershipRepository;
        private readonly IMemberRepository _memberRepository;
        private readonly IPlanRepository _planRepository;

        public MembershipService(
            IMembershipRepository membershipRepository,
            IMemberRepository memberRepository,
            IPlanRepository planRepository)
        {
            _membershipRepository = membershipRepository;
            _memberRepository = memberRepository;
            _planRepository = planRepository;
        }

        public async Task<IEnumerable<MembershipViewModel>> GetCurrentMembershipsAsync(CancellationToken ct = default)
        {
            var memberships = await _membershipRepository.GetCurrentMembershipsAsync(ct);

            return memberships.Select(m => new MembershipViewModel
            {
                MemberId = m.MemberId,
                MemberName = m.Member.Name,
                PlanName = m.Plan.Name,
                StartDate = m.StartDate,
                EndDate = m.EndDate,
                RemainingDays = Math.Max(0, (m.EndDate.Date - DateTime.Now.Date).Days),
                Status = m.Status
            });
        }

        public async Task<SelectList> GetMembersSelectListAsync(int? selectedMemberId = null, CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllAsync(ct);
            var currentMemberships = await _membershipRepository.GetCurrentMembershipsAsync(ct);
            var busyMemberIds = currentMemberships.Select(m => m.MemberId).ToHashSet();

            var availableMembers = members
                .Where(m => !busyMemberIds.Contains(m.Id))
                .OrderBy(m => m.Name);

            return new SelectList(availableMembers, "Id", "Name", selectedMemberId);
        }

        public async Task<SelectList> GetActivePlansSelectListAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync(ct);
            var activePlans = plans
                .Where(p => p.IsActive)
                .OrderBy(p => p.DurationDays);

            return new SelectList(activePlans, "Id", "Name");
        }

        public async Task<bool> CreateMembershipAsync(CreateMemberShipViewModel model, CancellationToken ct = default)
        {
            if (model.StartDate.Date < DateTime.Today)
                return false;

            var member = await _memberRepository.GetByIdAsync(model.MemberId, ct);
            if (member is null)
                return false;

            var hasCurrentMembership = await _membershipRepository.AnyAsync(
                m => m.MemberId == model.MemberId && m.EndDate > DateTime.Now, ct);
            if (hasCurrentMembership)
                return false;

            var plans = await _planRepository.GetAllAsync(ct);
            var plan = plans.FirstOrDefault(p => p.Id == model.PlanId);
            if (plan is null || !plan.IsActive)
                return false;

            var membership = new Membership
            {
                MemberId = model.MemberId,
                PlanId = model.PlanId,
                StartDate = model.StartDate.Date,
                EndDate = model.StartDate.Date.AddDays(plan.DurationDays)
            };

            await _membershipRepository.AddAsync(membership, ct);
            return await _membershipRepository.SaveChangesAsync(ct) > 0;
        }

        public async Task<bool> CancelMembershipAsync(int memberId, CancellationToken ct = default)
        {
            var now = DateTime.Now;

            var membership = await _membershipRepository.GetCurrentMembershipByMemberIdAsync(memberId, ct);
            if (membership is null)
                return false;

            if (membership.StartDate > now) //Upcoming
            {
                _membershipRepository.Delete(membership);
            }
            else //active
            {
                membership.EndDate = now;
                membership.UpdatedAt = now;
            }

            return await _membershipRepository.SaveChangesAsync(ct) > 0;
        }
    }
}