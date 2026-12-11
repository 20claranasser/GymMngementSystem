using System.ComponentModel.DataAnnotations;

namespace GymMangmentSystem.ViewModels.Account
{
    public class ResetPasswordViewModel
    {
        // Both come from the link in the email and travel back as hidden inputs
        [Required]
        [EmailAddress]
        public string Email { get; set; } = default!;

        [Required]
        public string Token { get; set; } = default!;

        [Required(ErrorMessage = "New password is required")]
        [DataType(DataType.Password)]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters")]
        [Display(Name = "New password")]
        public string NewPassword { get; set; } = default!;

        [Required(ErrorMessage = "Please confirm the password")]
        [DataType(DataType.Password)]
        [Compare(nameof(NewPassword), ErrorMessage = "Passwords don't match")]
        [Display(Name = "Confirm password")]
        public string ConfirmPassword { get; set; } = default!;
    }
}
