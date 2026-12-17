using GymManagementProject___MVC.Services.Interfaces;
using GymManagementProject___MVC.ViewModels.Memberships;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementProject___MVC.Controllers
{
    public class MembershipController : Controller
    {
        private readonly IMembershipService _membershipService;

        public MembershipController(IMembershipService membershipService)
        {
            _membershipService = membershipService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var memberships = await _membershipService.GetCurrentMembershipsAsync(ct);
            return View(memberships);
        }

        [HttpGet]
        public async Task<IActionResult> Create(int? memberId, CancellationToken ct)
        {
            ViewBag.Members = await _membershipService.GetMembersSelectListAsync(memberId, ct);
            ViewBag.Plans = await _membershipService.GetActivePlansSelectListAsync(ct);

            var model = new CreateMemberShipViewModel();
            if (memberId.HasValue)
                model.MemberId = memberId.Value;

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMemberShipViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Members = await _membershipService.GetMembersSelectListAsync(model.MemberId, ct);
                ViewBag.Plans = await _membershipService.GetActivePlansSelectListAsync(ct);
                return View(model);
            }

            var result = await _membershipService.CreateMembershipAsync(model, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Membership created successfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError("", "Failed to create membership. The member may already have a current membership, or the plan is not active.");
                ViewBag.Members = await _membershipService.GetMembersSelectListAsync(model.MemberId, ct);
                ViewBag.Plans = await _membershipService.GetActivePlansSelectListAsync(ct);
                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int memberId, CancellationToken ct)
        {
            var result = await _membershipService.CancelMembershipAsync(memberId, ct);
            if (result)
                TempData["SuccessMessage"] = "Membership cancelled successfully";
            else
                TempData["ErrorMessage"] = "Failed to cancel membership";

            return RedirectToAction(nameof(Index));
        }
    }
}