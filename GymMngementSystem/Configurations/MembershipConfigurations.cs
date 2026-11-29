namespace GymMangmentSystem.Configurations
{
    using global::GymMangmentSystem.Entities;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    namespace GymMangmentSystem.Configurations
    {
        public class MemberConfigurations : GymUserConfigurations<Member>, IEntityTypeConfiguration<Member>
        {
            public class MembershipConfigurations : IEntityTypeConfiguration<MemberShip>

            {
                public void Configure(EntityTypeBuilder<MemberShip> builder)
                {

                    builder.Property(M => M.CreatedAt) .HasDefaultValueSql("GetDate()");
                }
            }
        }
    }

}

