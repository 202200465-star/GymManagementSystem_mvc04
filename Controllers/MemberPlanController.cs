using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagementSystem.Controllers
{
    [Authorize]
    public class MemberPlanController : Controller
    {
        private readonly IMembershipService _membershipService;
        private readonly IUnitOfWork _unitOfWork;

        public MemberPlanController(IMembershipService membershipService, IUnitOfWork unitOfWork)
        {
            _membershipService = membershipService;
            _unitOfWork = unitOfWork;
        }

        public async Task<IActionResult> Index()
        {
            var result = await _membershipService.GetAllMembershipsAsync();

            if (!result.IsSuccess)
            {
                TempData["Error"] = "Failed to load memberships.";
                return View(Enumerable.Empty<MembershipViewModel>());
            }

            return View(result.Data);
        }

        public async Task<IActionResult> Create()
        {
            await LoadDropdowns();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int memberId, int planId)
        {
            if (memberId <= 0 || planId <= 0)
            {
                ModelState.AddModelError(string.Empty, "Please select member and plan.");
                await LoadDropdowns(memberId, planId);
                return View();
            }

            var result = await _membershipService.CreateMembershipAsync(memberId, planId);

            if (!result.IsSuccess)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error);

                await LoadDropdowns(memberId, planId);
                return View();
            }

            TempData["Success"] = result.Message ?? "Membership created successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var result = await _membershipService.CancelMembershipAsync(id);

            if (!result.IsSuccess)
                TempData["Error"] = result.Errors.FirstOrDefault() ?? "Failed to cancel membership.";
            else
                TempData["Success"] = result.Message ?? "Membership cancelled successfully.";

            return RedirectToAction(nameof(Index));
        }

        private async Task LoadDropdowns(int? selectedMemberId = null, int? selectedPlanId = null)
        {
            var members = await _unitOfWork.Members.GetAllAsync();
            var plans = await _unitOfWork.Plans.FindAllAsync(p => p.IsActive);

            ViewBag.Members = new SelectList(members, "Id", "Name", selectedMemberId);
            ViewBag.Plans = new SelectList(plans, "Id", "Name", selectedPlanId);
        }
    }
}