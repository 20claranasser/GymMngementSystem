using GymMangmentSystem.Data_Seeding;
using GymMngementSystem.Contexts;
using Microsoft.EntityFrameworkCore;

namespace GymMangmentSystem
{
    public static class ProgramExtensions
    {
        public static async Task<WebApplication> MigrationAndSeedData(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();

            var dbContext = scope.ServiceProvider.GetRequiredService<GymDbContext>();

            if ((await dbContext.Database.GetPendingMigrationsAsync()).Any()) {
                await dbContext.Database.MigrateAsync(); // Update-Database
            }
            var folderPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "Files");

            await GymDataSeeding.SeedAsync(dbContext, folderPath);

            return app;
        }
    }
}
