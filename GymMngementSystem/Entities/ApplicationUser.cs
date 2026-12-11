using Microsoft.AspNetCore.Identity;

namespace GymMangmentSystem.Entities
{
    // IdentityUser already has: Id, UserName, Email, PhoneNumber, PasswordHash, SecurityStamp ...
    public class ApplicationUser : IdentityUser
    {
        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;
    }
}
