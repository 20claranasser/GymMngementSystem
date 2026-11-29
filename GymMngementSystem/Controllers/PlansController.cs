using GymManagement.Repositories.Classes;
using GymMangmentSystem.Entities;
using GymMangmentSystem.Reprositories.Classes;
using GymMangmentSystem.Reprositories.Interfaces;
using GymMangmentSystem.ViewModels;
using GymMngementSystem.Contexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Numerics;

namespace GymMangmentSystem.Controllers
{
    public class PlansController : Controller
    {

        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;
        public PlansController(IPlanRepository planRepository,
            IMembershipRepository membershipRepository)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetALLAsync(ct);

            var planViewModels = plans.Select(P => new PlanViewModel()
            {

                Id = P.ID,
                Name = P.Name,
                Description = P.Description,
                DurationDays = P.DurationDays,
                IsActive = P.isActive,
                Price = P.price,
            });

            return View(planViewModels);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {

            var plan = await _planRepository.GetByIdAsync(id, ct);

            if (plan is null || !plan.isActive)
            {
                return RedirectToAction(nameof(Index));
            }

            var flag = await _membershipRepository.AnyAsync(
                m => m.PlanId == id && m.EndDate > DateTime.Now, ct);

            if (flag)
            {
                return RedirectToAction(nameof(Index));
            }

            var planViewModel = new EditPlanViewModel()
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.price
            };

            return View(planViewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id,EditPlanViewModel plan, CancellationToken ct = default)
        {
            // Check Data
            if (!ModelState.IsValid)
            {
                return View(plan);
            }

            var planFromDb = await _planRepository.GetByIdAsync(id, ct);

            if (planFromDb is null || !planFromDb.isActive)
            {
                // TODO: Show Error Message
                return RedirectToAction(nameof(Index));
            }

            var flag = await _membershipRepository.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now,ct);

            if (flag)
            {
                // TODO: Show Error Message
                return RedirectToAction(nameof(Index));
            }

            // Apply Update
            planFromDb.price = plan.Price;
            planFromDb.Description = plan.Description;
            planFromDb.DurationDays = plan.DurationDays;
            planFromDb.UpdateAt = DateTime.Now;

            // Save Changes
            var result = await _planRepository.UpdateAsync(ct);
            if (result > 0)
            {
                // Success Message
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError(string.Empty, "Failed To Edit Plan !");
            return View(plan);
        }
    }
}
