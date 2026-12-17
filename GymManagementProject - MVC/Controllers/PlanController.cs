using GymManagementProject___MVC.Entities;
using GymManagementProject___MVC.Services.Interfaces;
using GymManagementProject___MVC.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementProject___MVC.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanService _planService;

        public PlanController(IPlanService planService)
        {
            _planService = planService;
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
            var plansViewModels = await _planService.GetAllPlansAsync(ct);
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
            var planViewModel = await _planService.GetPlanToUpdateAsync(id, ct);
            if (planViewModel is null)
            {
                TempData["ErrorMessage"] = "This plan can not be edited";
                return RedirectToAction(nameof(Index));
            }

            return View(planViewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken] //Action filter
        public async Task<IActionResult> Edit([FromRoute] int id, UpdatePlanViewModel updatedPlan, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return View(updatedPlan);

            var result = await _planService.UpdatePlanAsync(id, updatedPlan, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Plan edited successfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError("", "Plan failed to be edited");
                return View(updatedPlan);
            }
        }
        #endregion

        #region Toggle status
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct)
        {
            var result = await _planService.ToggleActivationAsync(id, ct);
            if (result)
                TempData["SuccessMessage"] = "Plan status changed";
            else
                TempData["ErrorMessage"] = "Failed to change plan status";

            return RedirectToAction(nameof(Index));
        }
        #endregion
    }
}