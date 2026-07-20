using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Spielhub.Entities.Identity;

namespace Spielhub.Data.Configurations.Identity
{
    public class UserConfig : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("users");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Email).HasMaxLength(255).IsRequired();
            builder.Property(x => x.Username).HasMaxLength(50).IsRequired();
            builder.Property(x => x.PasswordHash).HasMaxLength(255).IsRequired();
            builder.Property(x => x.DisplayName).HasMaxLength(100).IsRequired();
            builder.Property(x => x.Role).HasConversion<string>().IsRequired();
            builder.Property(x => x.Status).HasConversion<string>().IsRequired();

            builder.HasIndex(x => x.Email).IsUnique().HasDatabaseName("uq_users_email");
            builder.HasIndex(x => x.Username).IsUnique().HasDatabaseName("uq_users_username");

            builder.HasMany(x => x.Tokens).WithOne()
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(x => x.Profile).WithOne(p => p.User)
                .HasForeignKey<UserProfile>(p => p.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(x => x.DeletedAt == null);
        }
    }
}