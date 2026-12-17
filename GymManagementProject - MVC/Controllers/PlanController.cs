using GymManagementProject___MVC.Contexts;
using GymManagementProject___MVC.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagementProject___MVC.Controllers
{
    public class PlanController : Controller
    {
        private GymDbContext dbContext = new GymDbContext(); //DI

        public async Task<IActionResult> Index()
        {
            var plans = await dbContext.Plans.ToListAsync();
            return View(plans);
        }

        public IActionResult IndexTest()
        {
            return View(); //return view with same action name [Views/Plan/IndexTest.cshtml]
            //return View("ViewTEST");
            //return View(new Member() { });
            //return View("ViewTEST", new Member() { });
        }
    }
}