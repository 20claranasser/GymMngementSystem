using GymMangmentSystem.Services.Classes;
using GymMangmentSystem.Services.Interface;
using GymMangmentSystem.ViewModels.Members;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace GymMangmentSystem.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var result = await _memberService.GetAllMembersAsync(ct);
            return View(result);
        }
        [HttpGet]
        public async Task<IActionResult> DetailsAsync(int id, CancellationToken ct = default)
        {
            var result = await _memberService.GetMemberDetailsAsync(id, ct);
            if (result is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction("Index");
            }
            return View(result);

        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(
    CreateMemberViewModel createMember,
    CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
                return View(createMember);

            var result = await _memberService.CreateMemberAsync(createMember, ct);

            if (!result)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Email or Phone already exists");

                return View(createMember);
            }

            TempData["SuccessMessage"] = "Member Created Successfully";

            return RedirectToAction(nameof(Index));
        }
    }
    
}