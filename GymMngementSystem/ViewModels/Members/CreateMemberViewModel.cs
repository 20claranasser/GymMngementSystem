using GymMangmentSystem.Entities.Enums;
using System.ComponentModel.DataAnnotations;

namespace GymMangmentSystem.ViewModels.Members
{
    public class CreateMemberViewModel
    {
        [Required(ErrorMessage = "Profile Photo is Required")]
        [Display(Name = "Profile Photo")]
        public IFormFile PhotoFile { get; set; }
        
        [Required(ErrorMessage = "Name is Required")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Name Must Be Between 3 and 50 chars")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Name can only contain letters amd spaces")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [StringLength(100, ErrorMessage = "Email can't be longer than 100 chars")]
        [EmailAddress(ErrorMessage = "Invalid Email format")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Phone is required")]
        [DataType(DataType.PhoneNumber)]
        [RegularExpression(@"^(010|011|012|015)\d{8}$" ,ErrorMessage = "Phone Number must be valid as egyptian numbers")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Date Of Birth is Required !")]
        [DataType(DataType.Date)]
        public DateOnly DateOfBirth { get; set; }
        public Gender Gender { get; set; }
        [Required(ErrorMessage = "Building number is required")]
        [Range(1, 9000, ErrorMessage = "Building number must be between 1 and 9000")]
        [Display(Name = "Building No.")]
        public int BuildingNumber { get; set; }

        [Required(ErrorMessage = "City is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "City must be between 2 and 100 characters")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "City can only contain letters and spaces")]

        public string City { get; set; } = default!;

        [Required(ErrorMessage = "Street is required")]
        [StringLength(150, MinimumLength = 2, ErrorMessage = "Street must be between 2 and 150 characters")]
        [RegularExpression(@"^[a-zA-Z0-9\s]+$", ErrorMessage = "Street can only contain letters, numbers, and spaces")]


        public string Street { get; set; } = default!;
    }
}
