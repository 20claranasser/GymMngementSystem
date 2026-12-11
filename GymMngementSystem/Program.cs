using AutoMapper;
using GymManagement.Repositories.Classes;
using GymMangmentSystem.Entities;
using GymMangmentSystem.Settings;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Authorization;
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

            // Every page needs a signed-in staff member unless it says [AllowAnonymous]
            builder.Services.AddControllersWithViews(options =>
            {
                options.Filters.Add(new AuthorizeFilter());
            });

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

            // Session module
            builder.Services.AddScoped<ISessionRepository, SessionRepository>();
            builder.Services.AddScoped<ISessionService, SessionService>();

            // Analytics (dashboard)
            builder.Services.AddScoped<IAnalyticsService, AnalyticsService>();

            // Email (Options pattern) — Password comes from user-secrets, not appsettings.json
            builder.Services.Configure<MailSettings>(builder.Configuration.GetSection("MailSettings"));
            builder.Services.AddScoped<IMailService, MailService>();

            // Identity
            builder.Services.AddDbContext<GymIdentityDbContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("DefaultConnection")
                )
            );

            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.User.RequireUniqueEmail = true;

                // 5 wrong tries -> locked for 5 minutes
                options.Lockout.AllowedForNewUsers = true;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
            })
            .AddEntityFrameworkStores<GymIdentityDbContext>()
            .AddDefaultTokenProviders();

            // Reset-password link lifetime (the CheckYourInbox page says 2 hours)
            builder.Services.Configure<DataProtectionTokenProviderOptions>(options =>
                options.TokenLifespan = TimeSpan.FromHours(2));

            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = "/Account/Login";
                options.LogoutPath = "/Account/Logout";
                options.AccessDeniedPath = "/Account/AccessDenied";
                options.ExpireTimeSpan = TimeSpan.FromDays(7);
                options.SlidingExpiration = true;
            });

            builder.Services.AddAutoMapper(options =>
            {
                options.AddProfile(new MappigProfile());
            });

            var app = builder.Build();

            await app.MigrationAndSeedData();

            // Identity tables + roles + the two staff accounts (GymAdmin, FrontDesk)
            await app.SeedIdentityAsync();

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

            // Who are you? must come before What can you do?
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}