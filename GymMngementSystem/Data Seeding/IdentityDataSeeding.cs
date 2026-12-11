using GymMangmentSystem.Entities;
using Microsoft.AspNetCore.Identity;

namespace GymMangmentSystem.Data_Seeding
{
    // There is no Register page — staff accounts are created by the system at startup.
    public static class IdentityDataSeeding
    {
        public const string SuperAdminRole = "SuperAdmin";
        public const string AdminRole = "Admin";

        // First-login password for both seeded accounts — change it after the first login
        // (or use Forgot password once MailSettings are configured).
        public const string DefaultPassword = "P@ssw0rd";

        public static async Task SeedAsync(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            ILogger logger)
        {
            // 1. Roles
            foreach (var role in new[] { SuperAdminRole, AdminRole })
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            // 2. Gym Admin — the SuperAdmin
            await CreateUserAsync(userManager, logger, new ApplicationUser
            {
                FirstName = "Gym",
                LastName = "Admin",
                UserName = "GymAdmin",
                Email = "Admin@gym.com",
                PhoneNumber = "01000000000",
                EmailConfirmed = true
            }, SuperAdminRole);

            // 3. Front Desk — the Admin
            await CreateUserAsync(userManager, logger, new ApplicationUser
            {
                FirstName = "Front",
                LastName = "Desk",
                UserName = "FrontDesk",
                Email = "desk@gym.com",
                PhoneNumber = "01100000000",
                EmailConfirmed = true
            }, AdminRole);
        }

        private static async Task CreateUserAsync(
            UserManager<ApplicationUser> userManager,
            ILogger logger,
            ApplicationUser user,
            string role)
        {
            if (await userManager.FindByNameAsync(user.UserName!) is not null)
                return;

            var result = await userManager.CreateAsync(user, DefaultPassword);

            if (!result.Succeeded)
            {
                logger.LogError("Could not seed user {User}: {Errors}",
                    user.UserName, string.Join(", ", result.Errors.Select(e => e.Description)));
                return;
            }

            await userManager.AddToRoleAsync(user, role);
        }
    }
}
