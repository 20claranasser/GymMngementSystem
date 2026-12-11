using GymMangmentSystem.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GymMngementSystem.Contexts
{
    // Identity tables (AspNetUsers, AspNetRoles, ...) live in the same database as the gym tables,
    // but in their own context so GymDbContext and its migrations stay exactly as they are.
    public class GymIdentityDbContext : IdentityDbContext<ApplicationUser, IdentityRole, string>
    {
        public GymIdentityDbContext(DbContextOptions<GymIdentityDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<ApplicationUser>(user =>
            {
                user.Property(u => u.FirstName).HasColumnType("varchar(50)");
                user.Property(u => u.LastName).HasColumnType("varchar(50)");
            });
        }
    }
}
