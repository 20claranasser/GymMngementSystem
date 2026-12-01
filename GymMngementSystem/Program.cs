
using GymManagement.Repositories.Classes;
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
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Register MVC
            builder.Services.AddControllersWithViews();

            // Register Services
            builder.Services.AddScoped<IPlanService, PlanService>();
            builder.Services.AddScoped<IMemberService, MemberService>();
            // Register Repositories
            builder.Services.AddScoped<IPlanRepository, PlanRepository>();
            builder.Services.AddScoped<IMembershipRepository, MembershipRepository>();
            builder.Services.AddScoped<IMemberRepository, MemberRepository>();
            // Register DbContext
            builder.Services.AddDbContext<GymDbContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("DefaultConnection")
                )
            );

            var app = builder.Build();

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            // Attribute routes, including /Members
            app.MapControllers();

            // Conventional MVC routes
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
