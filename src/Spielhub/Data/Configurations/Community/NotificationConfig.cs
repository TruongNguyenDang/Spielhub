using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Spielhub.Entities.Community;

namespace Spielhub.Data.Configurations.Community
{
    public class NotificationConfig : IEntityTypeConfiguration<Notification>
    {
        public void Configure(EntityTypeBuilder<Notification> builder)
        {
            builder.ToTable("notifications");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Type).HasMaxLength(100).IsRequired();
            builder.Property(x => x.Title).HasMaxLength(255).IsRequired();
            builder.Property(x => x.Message).IsRequired();
            builder.Property(x => x.Status).HasConversion<string>().IsRequired();
            builder.Property(x => x.ReferenceType).HasMaxLength(100);

            // Index for faster query user's notification
            builder.HasIndex(x => x.UserId).HasDatabaseName("ix_notifications_user_id");
            // Fk to users
            builder.HasOne(x => x.User).WithMany()
                .HasForeignKey(x => x.UserId)
                .HasConstraintName("fk_notifications_user")
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

