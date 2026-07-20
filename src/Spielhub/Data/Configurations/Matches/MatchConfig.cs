using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Spielhub.Entities.Matches;

namespace Spielhub.Data.Configurations.Matches
{
    public class MatchConfig : IEntityTypeConfiguration<Match>
    {
        public void Configure(EntityTypeBuilder<Match> builder)
        {
            builder.ToTable("matches");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Status).HasConversion<string>().IsRequired();
            builder.Property(x => x.Mode).HasConversion<string>().IsRequired();
            // GameId, TournamentId, CreatedBy, StartedAt, EndedAt — snake_case tự động

            // Composition: Match ◆─[1]──[*]─ MatchParticipant (Cascade)
            // Cấu hình relationship từ phía Cha (Match)
            // Navigation 1 chiều: chỉ Match có ICollection<MatchParticipant>
            builder.HasMany(x => x.Participants)
                   .WithOne()                        // MatchParticipant không có virtual Match
                   .HasForeignKey(p => p.MatchId)
                   .HasConstraintName("fk_match_participants_match_id")
                   .OnDelete(DeleteBehavior.Cascade);

            // Match → Game (Restrict: không xóa Game nếu còn Match)
            builder.HasOne(x => x.Game)
                   .WithMany()
                   .HasForeignKey(x => x.GameId)
                   .HasConstraintName("fk_matches_game_id")
                   .OnDelete(DeleteBehavior.Restrict);

            // Match → Tournament (SetNull: xóa Tournament → Match vẫn tồn tại, TournamentId = null)
            builder.HasOne(x => x.Tournament)
                   .WithMany()
                   .HasForeignKey(x => x.TournamentId)
                   .IsRequired(false)
                   .HasConstraintName("fk_matches_tournament_id")
                   .OnDelete(DeleteBehavior.SetNull);

            // CreatedBy → users (Restrict)
            builder.HasOne<Spielhub.Entities.Identity.User>()
                   .WithMany()
                   .HasForeignKey(x => x.CreatedBy)
                   .HasConstraintName("fk_matches_created_by")
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
