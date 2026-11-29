
using System.ComponentModel.DataAnnotations;

namespace GymMangmentSystem.ViewModels
{
    public class EditPlanViewModel
    {
        [Display(Name = "Name")]
        public string PlanName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required!")]
        [StringLength(200, MinimumLength = 5,
            ErrorMessage = "Description Length Must Be Between 5 And 200")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "DurationDays is required!")]
        [Range(1, 365,
            ErrorMessage = "DurationDays Must Be Between 1 And 365")]
        [Display(Name = "Duration (Days)")]
        public int DurationDays { get; set; }

        [Required(ErrorMessage = "Price is required!")]
        [Range(0.01, 10000,ErrorMessage = "Price Must Be Greater Than 0")]
        [Display(Name = "Pric@ (EGP)")]
        public decimal Price { get; set; }
    }
}
