using GymMangmentSystem.Data_Seeding;
using GymMangmentSystem.Entities;
using GymMngementSystem.Contexts;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;

namespace GymMangmentSystem
{
    public static class IdentityExtensions
    {
        // Creates the Identity tables the first time the app runs, then seeds roles + staff accounts.
        // Call it after MigrationAndSeedData() so the database already exists.
        public static async Task<WebApplication> SeedIdentityAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var services = scope.ServiceProvider;
            var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger("IdentitySeeding");

            try
            {
                var identityContext = services.GetRequiredService<GymIdentityDbContext>();
                var creator = identityContext.Database.GetService<IRelationalDatabaseCreator>();

                if (!await creator.ExistsAsync())
                    await creator.CreateAsync();

                var tableCount = await identityContext.Database
                    .SqlQueryRaw<int>("SELECT COUNT(*) AS [Value] FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'AspNetUsers'")
                    .SingleAsync();

                if (tableCount == 0)
                    await creator.CreateTablesAsync(); // AspNetUsers, AspNetRoles, AspNetUserRoles, ...

                await IdentityDataSeeding.SeedAsync(
                    services.GetRequiredService<UserManager<ApplicationUser>>(),
                    services.GetRequiredService<RoleManager<IdentityRole>>(),
                    logger);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Identity seeding failed");
            }

            return app;
        }
    }
}
