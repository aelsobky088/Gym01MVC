using Gym01.Services.Interfaces;
using Gym01.ViewModels.Sessions;
using Gym01.ViewModels.Trainers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Gym01.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    //[Authorize(Roles = "SuperAdmin, @@@@@")] if we want more than role to authorize
    public class SessionController : Controller
    {
        private readonly ISessionService _sessionService;

        public SessionController(ISessionService sessionService)
        {
            _sessionService = sessionService;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var result = await _sessionService.GetAllSessionsAsync(ct);
            return View(result);
        }

        //GET BaseUrl/Session/Details/1
        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var result = await _sessionService.GetSessionDetailsAsync(id, ct);
            if (result is null)
            {
                TempData["ErrorMessage"] = $"Session not found";
                return RedirectToAction(nameof(Index));
            }
            return View(result);
        }

        public async Task<IActionResult> Create(CancellationToken ct)
        {
            await LoadTrainersAsync(ct);
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateSessionViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                await LoadTrainersAsync(ct);
                return View(model);
            }

            var (success, message) = await _sessionService.CreateSessionAsync(model, ct);

            if (!success)
            {
                ModelState.AddModelError("", message);
                await LoadTrainersAsync(ct);
                return View(model);
            }

            TempData["SuccessMessage"] = $"Session Created Successfully";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var session = await _sessionService.GetSessionToUpdateAsync(id, ct);
            if (session is null)
            {
                TempData["ErrorMessage"] = $"Session not found or can't be edited because it has already started";
                return RedirectToAction(nameof(Index));
            }

            await LoadTrainersAsync(ct);
            return View(session);
        }

        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdateSessionViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                await LoadTrainersAsync(ct);
                return View(model);
            }

            var (success, message) = await _sessionService.UpdateSessionAsync(id, model, ct);

            if (!success)
            {
                ModelState.AddModelError("", message);
                await LoadTrainersAsync(ct);
                return View(model);
            }

            TempData["SuccessMessage"] = $"Session Updated Successfully";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var session = await _sessionService.GetSessionDetailsAsync(id, ct);
            if (session is null)
            {
                TempData["ErrorMessage"] = $"Session not found";
                return RedirectToAction(nameof(Index));
            }
            return View(session);
        }

        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var (success, message) = await _sessionService.DeleteSessionAsync(id, ct);
            if (success)
            {
                TempData["SuccessMessage"] = $"Session Deleted Successfully";
                return RedirectToAction(nameof(Index));
            }
            TempData["ErrorMessage"] = message;
            return RedirectToAction(nameof(Index));
        }

        private async Task LoadTrainersAsync(CancellationToken ct)
        {
            var trainers = await _sessionService.GetTrainersForSelectAsync(ct);
            ViewBag.Trainers = new SelectList(trainers, nameof(TrainerViewModel.Id), nameof(TrainerViewModel.Name));
        }
    }
}