using GymMangmentSystem.Services.Interface;
using GymMangmentSystem.ViewModels.Plans;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GymMngementSystem.Contexts;

namespace GymMangmentSystem.Controllers
{
    public class PlansController : Controller
    {

        private readonly IPlanService _planService;

        public PlansController(IPlanService planService)
        {
            _planService = planService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
           var planViewModels= await _planService.GetAllPlansAsync(ct);

            return View(planViewModels);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var viewModel = await _planService.GetPlanToUpdateAsync(id, ct);

            if (viewModel == null)
            {
                TempData["ErrorMessage"] = "This Plan Can't Be Updated";
                return RedirectToAction(nameof(Index));
            }

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, UpdatePlanViewModel updateplan, CancellationToken ct = default)
        {
            // Check Data
            if (!ModelState.IsValid)
            {
                return View(updateplan);
            }

            var result = _planService.UpdatePlanAsync(id, updateplan, ct);
            if (await result)
            {
                TempData["SuccessMessage"] = "Plan Updated Successfully";
                return RedirectToAction("Index");
            }

            else
            {
                ModelState.AddModelError(string.Empty, "Plan Failed To Updated!");
                return View(updateplan);
            }
        }

        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct = default)
        {
            var result = await _planService.ToggleActivationAsync(id, ct);
            if (result)
                TempData["SuccessMessage"] = "Plan Status Changed";
            else
                TempData["ErrorMessage"] = "ailed To Changed Plan Status";
            return RedirectToAction("Index");
        }

    }
}
