using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers
{
    [Authorize]
    public class PlanController : Controller
    {
        private readonly IPlanService _planService;

        public PlanController(IPlanService planService)
        {
            _planService = planService;
        }

        public async Task<IActionResult> Index()
        {
            var result = await _planService.GetAllPlansAsync();

            if (!result.IsSuccess)
            {
                TempData["Error"] = "Failed to load plans.";
                return View(Enumerable.Empty<PlanViewModel>());
            }

            return View(result.Data);
        }

        public async Task<IActionResult> Details(int id)
        {
            var result = await _planService.GetPlanByIdAsync(id);

            if (!result.IsSuccess)
                return NotFound();

            return View(result.Data);
        }

        public IActionResult Create()
        {
            return View(new PlanViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PlanViewModel planViewModel)
        {
            if (!ModelState.IsValid)
                return View(planViewModel);

            var result = await _planService.CreatePlanAsync(planViewModel);

            if (!result.IsSuccess)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error);

                return View(planViewModel);
            }

            TempData["Success"] = result.Message ?? "Plan created successfully.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var result = await _planService.GetPlanByIdAsync(id);

            if (!result.IsSuccess)
                return NotFound();

            return View(result.Data);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, PlanViewModel planViewModel)
        {
            if (id != planViewModel.Id)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(planViewModel);

            var result = await _planService.UpdatePlanAsync(planViewModel);

            if (!result.IsSuccess)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error);

                return View(planViewModel);
            }

            TempData["Success"] = result.Message ?? "Plan updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Activate(int id)
        {
            var result = await _planService.ActivatePlanAsync(id);

            if (!result.IsSuccess)
                TempData["Error"] = result.Errors.FirstOrDefault() ?? "Failed to activate plan.";
            else
                TempData["Success"] = result.Message ?? "Plan activated successfully.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Deactivate(int id)
        {
            var result = await _planService.DeactivatePlanAsync(id);

            if (!result.IsSuccess)
                TempData["Error"] = result.Errors.FirstOrDefault() ?? "Failed to deactivate plan.";
            else
                TempData["Success"] = result.Message ?? "Plan deactivated successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}