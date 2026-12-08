using System.ComponentModel.DataAnnotations;
using GymMangmentSystem.Entities.Enums;

namespace GymMangmentSystem.ViewModels.Trainers
{
    public class CreateTrainerViewModel
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, Phone]
        public string Phone { get; set; } = string.Empty;

        [Required]
        public DateOnly DateOfBirth { get; set; }

        [Required]
        public Gender Gender { get; set; }

        [Required]
        public Speciality speciality { get; set; }

        [Required]
        public int BuildingNumber { get; set; }

        [Required]
        public string Street { get; set; } = string.Empty;

        [Required]
        public string City { get; set; } = string.Empty;
    }
}