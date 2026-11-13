using Microsoft.AspNetCore.Mvc;
using GymManegementBLL.Services.Interfaces;
using GymManegementBLL.ViewModels.MemberViewModels;
using GymManegementBLL.Services.Classes;
namespace GymManagementPL.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanService _planService;

        public PlanController(IPlanService planService)
        {
            _planService = planService;
        }
        #region Get All Plans
        public IActionResult Index()
        {
            var plans = _planService.GetAllPlans();
            return View(plans);
        }

        #endregion
        #region Det Plan Details
        public IActionResult Details(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid plan ID.";
                return RedirectToAction("Index");
            }
            var plan = _planService.GetPlanById(id);
            if (plan is null)
            {
                TempData["ErrorMessage"] = "Plan not found.";
                return RedirectToAction("Index");
            }
            return View(plan);
        }
        #endregion
    }
}
