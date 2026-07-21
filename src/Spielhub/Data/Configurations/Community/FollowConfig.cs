using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Spielhub.Entities.Community;

namespace Spielhub.Data.Configurations.Community
{
    public class FollowConfig : IEntityTypeConfiguration<Follow>
    {
        public void Configure(EntityTypeBuilder<Follow> builder)
        {
            builder.ToTable("follows");
            builder.HasKey(x => new {x.FollowerId, x.FollowingId});

            builder.Property(x => x.Status).HasConversion<string>();

            builder.HasOne(x => x.Follower).WithMany()
                .HasForeignKey(x => x.FollowerId)
                .HasConstraintName("fk_follows_follower")
                .OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(x => x.Following).WithMany()
                .HasForeignKey(x => x.FollowingId)
                .HasConstraintName("fk_follows_following")
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}