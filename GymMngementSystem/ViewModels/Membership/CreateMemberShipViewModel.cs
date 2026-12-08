using System.ComponentModel.DataAnnotations;

namespace GymMangmentSystem.ViewModels.Membership
{
    public class CreateMemberShipViewModel
    {
        [Range(1, int.MaxValue, ErrorMessage = "Please select a member.")]
        [Display(Name = "Member")]
        public int MemberId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please select a plan.")]
        [Display(Name = "Plan")]
        public int PlanId { get; set; }

        [Required(ErrorMessage = "Please select a start date.")]
        [DataType(DataType.Date)]
        [Display(Name = "Start Date")]
        public DateTime? StartDate { get; set; }
    }
}