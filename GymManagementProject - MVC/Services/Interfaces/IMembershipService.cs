using GymManagementProject___MVC.ViewModels.Memberships;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagementProject___MVC.Services.Interfaces
{
    public interface IMembershipService
    {
        Task<IEnumerable<MembershipViewModel>> GetCurrentMembershipsAsync(CancellationToken ct = default);
        Task<SelectList> GetMembersSelectListAsync(int? selectedMemberId = null, CancellationToken ct = default);
        Task<SelectList> GetActivePlansSelectListAsync(CancellationToken ct = default);
        Task<bool> CreateMembershipAsync(CreateMemberShipViewModel model, CancellationToken ct = default);
        Task<bool> CancelMembershipAsync(int memberId, CancellationToken ct = default);
    }
}