using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers
{
    [Authorize]
    public class TrainerController : Controller
    {
        private readonly ITrainerService _trainerService;

        public TrainerController(ITrainerService trainerService)
        {
            _trainerService = trainerService;
        }

        public async Task<IActionResult> Index()
        {
            var result = await _trainerService.GetAllTrainersAsync();

            if (!result.IsSuccess)
            {
                TempData["Error"] = "Failed to load trainers.";
                return View(Enumerable.Empty<TrainerViewModel>());
            }

            return View(result.Data);
        }

        public IActionResult Create()
        {
            return View(new TrainerViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateTrainer(TrainerViewModel trainerViewModel)
        {
            ModelState.Remove("Sessions");

            if (!ModelState.IsValid)
                return View("Create", trainerViewModel);

            var result = await _trainerService.CreateTrainerAsync(trainerViewModel);

            if (!result.IsSuccess)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error);

                return View("Create", trainerViewModel);
            }

            TempData["Success"] = result.Message ?? "Trainer created successfully.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id)
        {
            var result = await _trainerService.GetTrainerDetailsAsync(id);

            if (!result.IsSuccess)
                return NotFound();

            return View(result.Data);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var result = await _trainerService.GetTrainerByIdAsync(id);

            if (!result.IsSuccess)
                return NotFound();

            return View(result.Data);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TrainerViewModel trainerViewModel)
        {
            ModelState.Remove("Sessions");

            if (id != trainerViewModel.Id)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(trainerViewModel);

            var result = await _trainerService.UpdateTrainerAsync(trainerViewModel);

            if (!result.IsSuccess)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error);

                return View(trainerViewModel);
            }

            TempData["Success"] = result.Message ?? "Trainer updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var result = await _trainerService.GetTrainerByIdAsync(id);

            if (!result.IsSuccess)
                return NotFound();

            return View(result.Data);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var result = await _trainerService.DeleteTrainerAsync(id);

            if (!result.IsSuccess)
            {
                TempData["Error"] = result.Errors.FirstOrDefault() ?? "Failed to delete trainer.";
                return RedirectToAction(nameof(Index));
            }

            TempData["Success"] = result.Message ?? "Trainer deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}