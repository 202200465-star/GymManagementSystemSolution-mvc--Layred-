using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagementSystem.Controllers
{
    [Authorize]
    public class SessionController : Controller
    {
        private readonly ISessionService _sessionService;
        private readonly ITrainerService _trainerService;
        private readonly ICategoryService _categoryService;

        public SessionController(
            ISessionService sessionService,
            ITrainerService trainerService,
            ICategoryService categoryService)
        {
            _sessionService = sessionService;
            _trainerService = trainerService;
            _categoryService = categoryService;
        }

        public async Task<IActionResult> Index()
        {
            var result = await _sessionService.GetAllSessionsAsync();

            if (!result.IsSuccess)
            {
                TempData["Error"] = "Failed to load sessions.";
                return View(Enumerable.Empty<SessionViewModel>());
            }

            return View(result.Data);
        }

        public async Task<IActionResult> Create()
        {
            await LoadDropdowns();
            return View(new SessionViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SessionViewModel sessionViewModel)
        {
            ModelState.Remove("Trainer");
            ModelState.Remove("Category");
            ModelState.Remove("Bookings");

            if (!ModelState.IsValid)
            {
                await LoadDropdowns(sessionViewModel.TrainerId, sessionViewModel.CategoryId);
                return View(sessionViewModel);
            }

            var result = await _sessionService.CreateSessionAsync(sessionViewModel);

            if (!result.IsSuccess)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error);

                await LoadDropdowns(sessionViewModel.TrainerId, sessionViewModel.CategoryId);
                return View(sessionViewModel);
            }

            TempData["Success"] = result.Message ?? "Session created successfully.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id)
        {
            var result = await _sessionService.GetSessionDetailsAsync(id);

            if (!result.IsSuccess)
                return NotFound();

            return View(result.Data);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var result = await _sessionService.GetSessionByIdAsync(id);

            if (!result.IsSuccess)
                return NotFound();

            await LoadDropdowns(result.Data!.TrainerId, result.Data.CategoryId);
            return View(result.Data);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, SessionViewModel sessionViewModel)
        {
            ModelState.Remove("Trainer");
            ModelState.Remove("Category");
            ModelState.Remove("Bookings");

            if (id != sessionViewModel.Id)
                return BadRequest();

            if (!ModelState.IsValid)
            {
                await LoadDropdowns(sessionViewModel.TrainerId, sessionViewModel.CategoryId);
                return View(sessionViewModel);
            }

            var result = await _sessionService.UpdateSessionAsync(sessionViewModel);

            if (!result.IsSuccess)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error);

                await LoadDropdowns(sessionViewModel.TrainerId, sessionViewModel.CategoryId);
                return View(sessionViewModel);
            }

            TempData["Success"] = result.Message ?? "Session updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var result = await _sessionService.GetSessionDetailsAsync(id);

            if (!result.IsSuccess)
                return NotFound();

            return View(result.Data);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var result = await _sessionService.DeleteSessionAsync(id);

            if (!result.IsSuccess)
            {
                TempData["Error"] = result.Errors.FirstOrDefault() ?? "Failed to delete session.";
                return RedirectToAction(nameof(Index));
            }

            TempData["Success"] = result.Message ?? "Session deleted successfully.";
            return RedirectToAction(nameof(Index));
        }

        private async Task LoadDropdowns(int? selectedTrainerId = null, int? selectedCategoryId = null)
        {
            var trainersResult = await _trainerService.GetAllTrainersAsync();

            var trainers = trainersResult.IsSuccess && trainersResult.Data != null
                ? trainersResult.Data
                : Enumerable.Empty<TrainerViewModel>();

            var categoriesResult = await _categoryService.GetAllCategoriesAsync();

            var categories = categoriesResult.IsSuccess && categoriesResult.Data != null
                ? categoriesResult.Data
                : Enumerable.Empty<CategoryViewModel>();

            ViewBag.Trainers = new SelectList(trainers, "Id", "Name", selectedTrainerId);
            ViewBag.Categories = new SelectList(categories, "Id", "CategoryName", selectedCategoryId);
        }
    }
}