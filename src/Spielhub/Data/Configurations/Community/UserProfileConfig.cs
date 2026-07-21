using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Spielhub.Entities.Identity;

namespace Spielhub.Data.Configurations.Community
{
    public class UserProfileConfig : IEntityTypeConfiguration<UserProfile>
    {
        public void Configure(EntityTypeBuilder<UserProfile> builder)
        {
            builder.ToTable("user_profiles");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.AvatarUrl).HasMaxLength(500);
            builder.Property(x => x.BannerUrl).HasMaxLength(500);
            builder.Property(x => x.Bio).HasMaxLength(1000);
            builder.Property(x => x.Location).HasMaxLength(100);

            builder.HasIndex(x => x.UserId).IsUnique().HasDatabaseName("uq_user_profiles_user_id");

            builder.HasQueryFilter(x => x.DeletedAt == null);
        }
    }
}
