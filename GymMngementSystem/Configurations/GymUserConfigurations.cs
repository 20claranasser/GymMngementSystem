using GymMangmentSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace GymMangmentSystem.Configurations
{
    public class GymUserConfigurations<TUser> : IEntityTypeConfiguration<TUser> where TUser :GymUser
    {
        public void Configure(EntityTypeBuilder<TUser> builder)
        {
            builder.Property(U => U.Name).HasColumnType("varchar(50)");

            builder.Property(U => U.Email).HasColumnType("varchar(100)");


            builder.Property(U => U.phone).HasColumnType("varchar(11)");

            builder.ComplexProperty(U => U.adress).IsRequired();

            builder.HasIndex(U => U.Email).IsUnique();
            builder.HasIndex(U => U.phone).IsUnique();


            builder.ToTable(X => {
                X.HasCheckConstraint("CK_EmailConstraint", "Email LIKE '%_@_%._%'" );
                X.HasCheckConstraint("CK_phoneConstraint", "Len(phone) =11 AND Phone LIKE '010%' or Phone LIKE '011%' or Phone LIKE '012%'or Phone LIKE '015%'");
            });


        }
    }
}
