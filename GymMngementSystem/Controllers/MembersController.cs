
using GymMangmentSystem.Services.Classes;
using GymMangmentSystem.Services.Interface;
using GymMangmentSystem.ViewModels.Members;
using Microsoft.AspNetCore.Mvc;

namespace GymMangmentSystem.Controllers
{
    public class MembersController : Controller
    {
        private readonly IMemberService _memberService;
        private readonly IAttatchmentService _attachmentService;
        public MembersController(IMemberService memberService, IAttatchmentService attachmentService)
        {
            _memberService = memberService;
            _attachmentService = attachmentService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var result = await _memberService.GetAllMembersAsync(ct);
            return View(result);
        }

        [HttpGet]
        public async Task<IActionResult> Details(
            int id, CancellationToken ct = default)
        {
            var result = await _memberService.GetMemberDetailsAsync(id, ct);

            if (result == null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }

            return View(result);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            CreateMemberViewModel createMember,
            CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
                return View(createMember);

            var result = await _memberService.CreateMemberAsync(
                createMember, ct);

            switch (result)
            {
                case "DuplicateEmail":
                    ModelState.AddModelError(
                        nameof(createMember.Email),
                        "This email already exists.");
                    return View(createMember);

                case "DuplicatePhone":
                    ModelState.AddModelError(
                        nameof(createMember.Phone),
                        "This phone number already exists.");
                    return View(createMember);

                case "SaveFailed":
                    ModelState.AddModelError(
                        string.Empty,
                        "Failed to save member. Please try again.");
                    return View(createMember);

                case "Success":
                    TempData["SuccessMessage"] =
                        "Member Created Successfully";

                    return RedirectToAction(nameof(Index));

                default:
                    ModelState.AddModelError(
                        string.Empty,
                        "An unexpected error occurred.");

                    return View(createMember);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Delete(
            int id, CancellationToken ct = default)
        {
            var member = await _memberService.GetMemberDetailsAsync(id, ct);

            if (member == null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }

            return View(member);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(
            int id, CancellationToken ct = default)
        {
            var result = await _memberService.DeleteMemberAsync(id, ct);

            if (!result)
            {
                TempData["ErrorMessage"] =
                    "Member could not be deleted.";

                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = "Member deleted successfully.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(
            int id, CancellationToken ct = default)
        {
            var member = await _memberService.GetMemberToUpdateAsync(id, ct);

            if (member == null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }

            return View(member);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            UpdateMemberViewModel updateMember,
            CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
                return View(updateMember);

            var result = await _memberService.UpdateMemberAsync(
                id, updateMember, ct);

            if (!result)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Failed to update member. Email or phone may already exist.");

                return View(updateMember);
            }

            TempData["SuccessMessage"] = "Member updated successfully.";

            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpGet]
        public async Task<IActionResult> Picture(
            int id,
            CancellationToken ct = default)
        {
            var photo = await _memberService.GetMemberPhotoAsync(id, ct);

            if (string.IsNullOrEmpty(photo))
                return NotFound();

            var file = _attachmentService.GetFile(photo, "Memberfile");

            if (file is null)
                return NotFound();

            return File(file.Value.Stream, file.Value.ContentType);
        }


    }
}