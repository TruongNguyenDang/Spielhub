using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Spielhub.Entities.Matches;

namespace Spielhub.Data.Configurations.Matches
{
    public class MatchParticipantConfig : IEntityTypeConfiguration<MatchParticipant>
    {
        public void Configure(EntityTypeBuilder<MatchParticipant> builder)
        {
            // Check constraint đặt ngay sau ToTable (IDE convention)
            builder.ToTable("match_participants", t =>
                t.HasCheckConstraint(
                    "chk_participant_fk",
                    "(type = 'Player' AND user_profile_id IS NOT NULL AND team_id IS NULL) OR " +
                    "(type = 'TournamentTeam' AND team_id IS NOT NULL AND user_profile_id IS NULL)"
                )
            );
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Type).HasConversion<string>().IsRequired();
            builder.Property(x => x.Role).HasConversion<string>();   // nullable
            builder.Property(x => x.Score).HasColumnType("decimal(18,2)");
            builder.Property(x => x.Result).HasConversion<string>(); // nullable
            // MatchId, UserProfileId, TeamId, MatchGroupIndex, Ranking, EloDelta — snake_case tự động

            // FK về Match được cấu hình từ MatchConfig (HasMany.WithOne())
            // Không cấu hình lại ở đây để tránh conflict

            // MatchParticipant → UserProfile (nullable, Restrict)
            // Navigation 1 chiều: MatchParticipant có virtual UserProfile?, UserProfile không có collection ngược
            builder.HasOne(x => x.UserProfile)
                   .WithMany()
                   .HasForeignKey(x => x.UserProfileId)
                   .IsRequired(false)
                   .HasConstraintName("fk_match_participants_user_profile_id")
                   .OnDelete(DeleteBehavior.Restrict);

            // MatchParticipant → Team (nullable, Restrict)
            // Navigation 1 chiều: MatchParticipant có virtual Team?, Team không có collection ngược
            builder.HasOne(x => x.Team)
                   .WithMany()
                   .HasForeignKey(x => x.TeamId)
                   .IsRequired(false)
                   .HasConstraintName("fk_match_participants_team_id")
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}