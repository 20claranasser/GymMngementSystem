
using GymMangmentSystem.Services.Interface;
using GymMangmentSystem.ViewModels.Membership;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymMangmentSystem.Controllers
{
    public class MembershipController : Controller
    {
        private readonly IMembershipService _membershipService;

        public MembershipController(IMembershipService membershipService)
        {
            _membershipService = membershipService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var memberships =
                await _membershipService.GetAllMembershipsWithPlanAndMemberAsync(ct);

            return View(memberships);
        }

        // Display Create Form
        [HttpGet]
        public async Task<IActionResult> Create(int? memberId, CancellationToken ct = default)
        {
            // List Members
            ViewBag.Members = new SelectList(await _membershipService.GetMembersForDropDownAsync(ct), "Id", "Name");
            // List Plans
            ViewBag.Plans = new SelectList(await _membershipService.GetPlansForDropDownAsync(ct), "Id", "Name'");
            return View(new CreateMemberShipViewModel() { MemberId = memberId ?? 0 , StartDate = DateTime.Today});
        }

        // Save Membership
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMemberShipViewModel model,CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Please complete all required fields before creating the membership."
                );

                await LoadDropdowns(ct);
                return View(model);
            }

            var result = await _membershipService.CreateMembershipAsync(
                model, ct);

            if (!result)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Membership could not be created. Please check the selected member, active plan, start date, and existing memberships."
                );

                await LoadDropdowns(ct);
                return View(model);
            }

            TempData["SuccessMessage"] =
                "Membership created successfully!";

            return RedirectToAction(nameof(Index));
        }

        // Always load dropdowns safely
        private async Task LoadDropdowns(CancellationToken ct)
        {
            var members =
                await _membershipService.GetMembersForDropDownAsync(ct);

            var plans =
                await _membershipService.GetPlansForDropDownAsync(ct);

            ViewBag.Members = new SelectList(
                members ?? Enumerable.Empty<MemberSelectListViewModel>(),
                "Id",
                "Name"
            );

            ViewBag.Plans = new SelectList(
                plans ?? Enumerable.Empty<PlantSelectListViewModel>(),
                "Id",
                "Name"
            );
        }

        // Cancel Membership
        [HttpPost]
        public async Task<IActionResult> Cancel(int memberId, CancellationToken ct = default)
        {
            var result = await _membershipService.CancelMembershipAsync(memberId, ct);
            if (result)
                TempData["SuccessMessage"] = "Membership Cancelled";
            else
                TempData["ErrorMessage"] = "Can't cancel this membership";
            return RedirectToAction("Index");
        }
    }
}