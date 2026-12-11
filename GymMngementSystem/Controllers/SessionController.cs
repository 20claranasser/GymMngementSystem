using GymMangmentSystem.Services.Interface;
using GymMangmentSystem.ViewModels.Sessions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymMangmentSystem.Controllers
{
    public class SessionController : Controller
    {
        private readonly ISessionService _sessionService;

        public SessionController(ISessionService sessionService)
        {
            _sessionService = sessionService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var sessions = await _sessionService.GetAllSessionsAsync(ct);
            return View(sessions);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            var session = await _sessionService.GetSessionDetailsAsync(id, ct);

            if (session is null)
            {
                TempData["ErrorMessage"] = "Session Not Found";
                return RedirectToAction(nameof(Index));
            }

            return View(session);
        }

        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct = default)
        {
            await LoadTrainers(ct);

            // Sensible defaults: next full hour, one hour long, 10 spots
            var start = DateTime.Today.AddHours(DateTime.Now.Hour + 1);

            return View(new CreateSessionViewModel
            {
                StartDate = start,
                EndDate = start.AddHours(1),
                Capacity = 10
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateSessionViewModel createSession, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                await LoadTrainers(ct);
                return View(createSession);
            }

            var error = await _sessionService.CreateSessionAsync(createSession, ct);

            if (error is not null)
            {
                ModelState.AddModelError(string.Empty, error);
                await LoadTrainers(ct);
                return View(createSession);
            }

            TempData["SuccessMessage"] = "Session Scheduled Successfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var session = await _sessionService.GetSessionToUpdateAsync(id, ct);

            if (session is null)
            {
                TempData["ErrorMessage"] = "Only upcoming sessions can be edited";
                return RedirectToAction(nameof(Index));
            }

            await LoadTrainers(ct);
            return View(session);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateSessionViewModel updateSession, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                await LoadTrainers(ct);
                return View(updateSession);
            }

            var error = await _sessionService.UpdateSessionAsync(id, updateSession, ct);

            if (error is not null)
            {
                ModelState.AddModelError(string.Empty, error);
                await LoadTrainers(ct);
                return View(updateSession);
            }

            TempData["SuccessMessage"] = "Session Updated Successfully";
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var session = await _sessionService.GetSessionDetailsAsync(id, ct);

            if (session is null)
            {
                TempData["ErrorMessage"] = "Session Not Found";
                return RedirectToAction(nameof(Index));
            }

            if (session.Status == "Ongoing")
            {
                TempData["ErrorMessage"] = "An ongoing session can't be deleted";
                return RedirectToAction(nameof(Details), new { id });
            }

            return View(session);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct = default)
        {
            var result = await _sessionService.DeleteSessionAsync(id, ct);

            if (!result)
            {
                TempData["ErrorMessage"] = "Session could not be deleted. Ongoing sessions can't be deleted.";
                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = "Session deleted successfully.";
            return RedirectToAction(nameof(Index));
        }

        private async Task LoadTrainers(CancellationToken ct)
        {
            var trainers = await _sessionService.GetTrainersForDropDownAsync(ct);
            ViewBag.Trainers = new SelectList(trainers, "Id", "Name");
        }
    }
}
