using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Spielhub.Entities.Tournaments;

namespace Spielhub.Data.Configurations.Tournaments
{
    public class TeamMemberConfig : IEntityTypeConfiguration<TeamMember>
    {
        public void Configure(EntityTypeBuilder<TeamMember> builder)
        {
            builder.ToTable("team_members");
            builder.HasKey(x => new { x.TeamId, x.UserProfileId });
            builder.Property(x => x.Role).HasConversion<string>().IsRequired();

            // Composition: Team ◆─ TeamMember (Cascade) — cấu hình từ phía TeamMember
            // TeamMember không có nav ngược về Team → dùng HasOne<Team>() generic
            builder.HasOne<Team>().WithMany(t => t.Members)
                   .HasForeignKey(x => x.TeamId)
                   .HasConstraintName("fk_team_members_team_id")
                   .OnDelete(DeleteBehavior.Cascade);

            // TeamMember → UserProfile (1 chiều)
            // TeamMember có virtual UserProfile → dùng expression
            builder.HasOne(x => x.UserProfile).WithMany()
                   .HasForeignKey(x => x.UserProfileId)
                   .HasConstraintName("fk_team_members_user_profile_id")
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
