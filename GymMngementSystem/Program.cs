using AutoMapper;
using GymManagement.Repositories.Classes;
using GymMangmentSystem.Profiles;
using GymMangmentSystem.Reprositories.Classes;
using GymMangmentSystem.Reprositories.Interfaces;
using GymMangmentSystem.Services.Classes;
using GymMangmentSystem.Services.Interface;
using GymMngementSystem.Contexts;
using Microsoft.EntityFrameworkCore;

namespace GymMangmentSystem
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllersWithViews();

            builder.Services.AddScoped<ITrainerRepository, TrainerRepository>();

            builder.Services.AddScoped<IPlanService, PlanService>();
            builder.Services.AddScoped<IMemberService, MemberService>();
            builder.Services.AddScoped<IPlanRepository, PlanRepository>();
            builder.Services.AddScoped<IMembershipRepository, MembershipRepository>();
            builder.Services.AddScoped<IMemberRepository, MemberRepository>();
            builder.Services.AddDbContext<GymDbContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("DefaultConnection")
                )
            );

            builder.Services.AddScoped<ITrainerService, TrainerService>();
            builder.Services.AddScoped<ITrainerRepository, TrainerRepository>();
            builder.Services.AddScoped<IMembershipService, MembershipService>();
            builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            builder.Services.AddScoped<IAttatchmentService, AttatchmentService>();

            builder.Services.AddAutoMapper(options =>
            {
                options.AddProfile(new MappigProfile());
            });

            var app = builder.Build();

            await app.MigrationAndSeedData();

            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider
                    .GetRequiredService<GymDbContext>();

                var connection = db.Database.GetDbConnection();

                Console.WriteLine("========== DATABASE CHECK ==========");

                Console.WriteLine($"Server: {connection.DataSource}");

                Console.WriteLine($"Database: {connection.Database}");

                Console.WriteLine(
                    $"Plans count: {await db.Plans.CountAsync()}"
                );

                Console.WriteLine("====================================");
            }

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.MapControllers();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}