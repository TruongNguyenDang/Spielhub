using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Spielhub.Entities.Tournaments;

namespace Spielhub.Data.Configurations.Tournaments
{
    public class TeamConfig : IEntityTypeConfiguration<Team>
    {
        public void Configure(EntityTypeBuilder<Team> builder)
        {
            builder.ToTable("teams");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Name).HasMaxLength(50).IsRequired();
            builder.Property(x => x.Description).HasMaxLength(255);
            builder.Property(x => x.Tag).HasMaxLength(5);

            builder.HasOne(x => x.Game).WithMany()
                .HasForeignKey(x => x.GameId)
                .HasConstraintName("fk_team_game_id")
                .OnDelete(DeleteBehavior.NoAction);
            
            // NOTE: Không cần cấu hình x.Members ở đây nữa vì đã cấu hình đầu kia
            // trong TeamMemberConfig (builder.HasOne<Team>().WithMany(t => t.Members))
            // Cấu hình 1 nơi là đủ để tránh conflict.
        }
    }
}