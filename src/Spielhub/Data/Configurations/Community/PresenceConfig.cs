using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Spielhub.Entities.Community;

namespace Spielhub.Data.Configurations.Community
{
    public class PresenceConfig : IEntityTypeConfiguration<Presence>
    {
        public void Configure(EntityTypeBuilder<Presence> builder)
        {
            builder.ToTable("presences");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Status).HasConversion<string>().IsRequired();
            // Unique index for User 1-1 Presence)
            builder.HasIndex(x => x.UserId).IsUnique().HasDatabaseName("uq_presences_user_id");
            // Fk to games (nullable)
            builder.HasOne(x => x.CurrentGame).WithMany()
                .HasForeignKey(x => x.CurrentGameId)
                .HasConstraintName("fk_presences_current_game")
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}