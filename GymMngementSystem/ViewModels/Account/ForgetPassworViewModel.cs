using System.ComponentModel.DataAnnotations;

namespace GymMangmentSystem.ViewModels.Account
{
    // Name matches the @model used in Views/Account/ForgetPassword.cshtml
    public class ForgetPassworViewModel
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid Email format")]
        public string Email { get; set; } = default!;
    }
}
