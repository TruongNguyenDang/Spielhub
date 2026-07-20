using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Spielhub.Entities.Games;
using Spielhub.Entities.Identity;

namespace Spielhub.Data.Configurations.Games
{
    public class GameConfig : IEntityTypeConfiguration<Game>
    {
        public void Configure(EntityTypeBuilder<Game> builder)
        {
            builder.ToTable("games");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name).HasMaxLength(150).IsRequired();
            builder.Property(x => x.Slug).HasMaxLength(150).IsRequired();
            builder.Property(x => x.Description).IsRequired();
            builder.Property(x => x.SecretApiKey).HasMaxLength(255).IsRequired();
            // CreatedBy, IsActive, DeletedAt — snake_case tự động

            builder.HasIndex(x => x.Slug).IsUnique().HasDatabaseName("uq_games_slug");

            // Game → User (Publisher) — 1 chiều
            // User không có ICollection<Game> ngược lại
            // Restrict: không xóa User nếu họ còn là Publisher của Game nào đó
            builder.HasOne(x => x.Publisher).WithMany()
                   .HasForeignKey(x => x.CreatedBy)
                   .HasConstraintName("fk_games_created_by")
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(x => x.DeletedAt == null);
        }
    }
}
