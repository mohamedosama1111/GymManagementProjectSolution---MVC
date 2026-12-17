using GymManagementProject___MVC.Entities;
using GymManagementProject___MVC.Repositories.Interfaces;
using GymManagementProject___MVC.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementProject___MVC.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;

        public PlanController(IPlanRepository planRepository, IMembershipRepository membershipRepository)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }

        #region Index & IndexTest
        public IActionResult IndexTest()
        {
            return View(); //return view with same action name [Views/Plan/IndexTest.cshtml]
            //return View("ViewTEST");
            //return View(new Member { });
            //return View("ViewTEST", new Member { });
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await _planRepository.GetAllAsync(ct);
            var plansViewModels = plans.Select(p => new PlanViewModel()
            {
                Id = p.Id,
                Description = p.Description,
                DurationDays = p.DurationDays,
                Name = p.Name,
                IsActive = p.IsActive,
                Price = p.Price
            });
            return View(plansViewModels);
        }
        #endregion

        #region Edit [GET & POST]
        #region ViewData Vs ViewBag Vs TempData
        /*
            Send extra data from Controller to View
            ViewData and ViewBag are the same storage
            Available in the current HTTP request only
            Pass data Controller --> View / View --> Layout / View --> Partial view
            ViewData --> object --> explicit casting
            ViewBag --> dynamic --> no explicit casting
            TempData --> survives one redirect
            TempData["Message"] = "Plan edited successfully";
            TempData.Peek("Key"): Read data without deleting it
            TempData.Keep("Key"): Keep data for another request
        */
        #endregion

        [HttpGet]
        //Plan/Edit/100
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var plan = await _planRepository.GetPlanByIdAsync(id, ct);
            if (plan is null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "This plan can not be edited";
                return RedirectToAction(nameof(Index));
            }
            var hasCurrentMembershipAsync = await _membershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
            if (hasCurrentMembershipAsync)
            {
                TempData["ErrorMessage"] = "This plan can not be edited";
                return RedirectToAction(nameof(Index));
            }

            var planViewModel = new UpdatePlanViewModel()
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price
            };

            return View(planViewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken] //Action filter
        public async Task<IActionResult> Edit([FromRoute] int id, UpdatePlanViewModel updatedPlan, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(updatedPlan);
            }

            var plan = await _planRepository.GetPlanByIdAsync(id, ct);
            if (plan is null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "This plan can not be edited";
                return RedirectToAction(nameof(Index));
            }
            var hasCurrentMembershipAsync = await _membershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
            if (hasCurrentMembershipAsync)
            {
                TempData["ErrorMessage"] = "This plan can not be edited";
                return RedirectToAction(nameof(Index));
            }

            plan.Description = updatedPlan.Description;
            plan.Price = updatedPlan.Price;
            plan.DurationDays = updatedPlan.DurationDays;
            plan.UpdatedAt = DateTime.Now;

            var result = await _planRepository.UpdateAsync(ct) > 0;
            if (result)
            {
                TempData["SuccessMessage"] = "Plan updated successfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Plan failed to update");
                return View(updatedPlan);
            }
        }
        #endregion
    }
}