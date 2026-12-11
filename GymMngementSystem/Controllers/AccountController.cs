using GymMangmentSystem.Entities;
using GymMangmentSystem.Helpers;
using GymMangmentSystem.Services.Interface;
using GymMangmentSystem.ViewModels.Account;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GymMangmentSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IMailService _mailService;
        private readonly ILogger<AccountController> _logger;
        private readonly IWebHostEnvironment _env;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IMailService mailService,
            ILogger<AccountController> logger,
            IWebHostEnvironment env)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _mailService = mailService;
            _logger = logger;
            _env = env;
        }

        #region Login

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");

            // Keep the ReturnUrl until the form is posted
            if (!string.IsNullOrEmpty(returnUrl))
                TempData["ReturnUrl"] = returnUrl;

            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            returnUrl ??= TempData.Peek("ReturnUrl") as string;

            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);

            if (user is not null)
            {
                var result = await _signInManager.PasswordSignInAsync(
                    user, model.Password, model.RememberMe, lockoutOnFailure: true);

                if (result.Succeeded)
                {
                    TempData.Remove("ReturnUrl");

                    if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                        return LocalRedirect(returnUrl);

                    return RedirectToAction("Index", "Home");
                }

                if (result.IsLockedOut)
                {
                    ModelState.AddModelError(string.Empty,
                        "Too many failed attempts. Your account is locked for 5 minutes.");
                    return View(model);
                }
            }

            // One generic message — don't reveal whether the email exists
            ModelState.AddModelError(string.Empty, "Invalid email or password.");
            return View(model);
        }

        #endregion

        #region Logout

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction(nameof(Login));
        }

        #endregion

        #region Forget Password

        [HttpGet]
        [AllowAnonymous]
        public IActionResult ForgetPassword()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgetPassword(ForgetPassworViewModel model, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
                return View(model);

            // 1. Find the user
            var user = await _userManager.FindByEmailAsync(model.Email);

            if (user is not null)
            {
                // 2. Generate the one-time reset token
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);

                // 3. Build the full link (with scheme + host)
                var resetLink = Url.Action(
                    nameof(ResetPassword),
                    "Account",
                    new { email = user.Email, token },
                    Request.Scheme)!;

                // 4. HTML body from the template
                var email = new Email
                {
                    To = user.Email!,
                    Subject = "Reset your password",
                    Body = EmailTemplates.ResetPassword(user.FirstName ?? user.UserName!, resetLink)
                };

                // 5. Send it
                var sent = await _mailService.SendEmailAsync(email, ct);

                // Handy while MailSettings aren't configured yet: the link shows in the console
                if (!sent && _env.IsDevelopment())
                    _logger.LogWarning("Reset link for {Email} (email not sent): {Link}", user.Email, resetLink);
            }

            // 6. Same page for every email — nobody can test which emails are registered
            return RedirectToAction(nameof(CheckYourInbox));
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult CheckYourInbox()
        {
            return View();
        }

        #endregion

        #region Reset Password

        [HttpGet]
        [AllowAnonymous]
        public IActionResult ResetPassword(string? email, string? token)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(token))
            {
                TempData["ErrorMessage"] = "The reset link is invalid.";
                return RedirectToAction(nameof(Login));
            }

            return View(new ResetPasswordViewModel { Email = email, Token = token });
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);

            if (user is null)
            {
                // Don't reveal that the user doesn't exist
                TempData["SuccessMessage"] = "Your password has been reset. Please log in.";
                return RedirectToAction(nameof(Login));
            }

            var result = await _userManager.ResetPasswordAsync(user, model.Token, model.NewPassword);

            if (result.Succeeded)
            {
                // A reset also ends any lockout
                await _userManager.SetLockoutEndDateAsync(user, null);
                await _userManager.ResetAccessFailedCountAsync(user);

                TempData["SuccessMessage"] = "Your password has been reset. Please log in.";
                return RedirectToAction(nameof(Login));
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);

            return View(model);
        }

        #endregion

        #region Access Denied

        [HttpGet]
        [AllowAnonymous]
        public IActionResult AccessDenied()
        {
            return View();
        }

        #endregion
    }
}
