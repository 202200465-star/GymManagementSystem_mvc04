using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers
{
    [Authorize]
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        public async Task<IActionResult> Index()
        {
            var result = await _memberService.GetAllMembersAsync();

            if (!result.IsSuccess)
            {
                TempData["Error"] = "Failed to load members.";
                return View(Enumerable.Empty<MemberViewModel>());
            }

            return View(result.Data);
        }

        public IActionResult Create()
        {
            return View(new MemberViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateMember(MemberViewModel memberViewModel)
        {
            ModelState.Remove("HealthRecord.Member");
            ModelState.Remove("Bookings");
            ModelState.Remove("Memberships");

            if (!ModelState.IsValid)
                return View("Create", memberViewModel);

            var result = await _memberService.CreateMemberAsync(memberViewModel);

            if (!result.IsSuccess)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error);

                return View("Create", memberViewModel);
            }

            TempData["Success"] = result.Message ?? "Member created successfully.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> MemberDetails(int id)
        {
            var result = await _memberService.GetMemberDetailsAsync(id);

            if (!result.IsSuccess)
                return NotFound();

            return View(result.Data);
        }

        public async Task<IActionResult> HealthRecordDetails(int id)
        {
            var result = await _memberService.GetMemberDetailsAsync(id);

            if (!result.IsSuccess || result.Data?.HealthRecord == null)
                return NotFound();

            return View(result.Data.HealthRecord);
        }

        public async Task<IActionResult> MemberEdit(int id)
        {
            var result = await _memberService.GetMemberDetailsAsync(id);

            if (!result.IsSuccess)
                return NotFound();

            return View(result.Data);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MemberEdit(int id, MemberViewModel memberViewModel)
        {
            ModelState.Remove("HealthRecord.Member");
            ModelState.Remove("Bookings");
            ModelState.Remove("Memberships");

            if (id != memberViewModel.Id)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(memberViewModel);

            var result = await _memberService.UpdateMemberAsync(memberViewModel);

            if (!result.IsSuccess)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error);

                return View(memberViewModel);
            }

            TempData["Success"] = result.Message ?? "Member updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var result = await _memberService.GetMemberByIdAsync(id);

            if (!result.IsSuccess)
                return NotFound();

            return View(result.Data);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var result = await _memberService.DeleteMemberAsync(id);

            if (!result.IsSuccess)
            {
                TempData["Error"] = result.Errors.FirstOrDefault() ?? "Failed to delete member.";
                return RedirectToAction(nameof(Index));
            }

            TempData["Success"] = result.Message ?? "Member deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}