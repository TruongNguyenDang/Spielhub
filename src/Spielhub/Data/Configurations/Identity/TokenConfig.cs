using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Spielhub.Entities.Identity;

namespace Spielhub.Data.Configurations.Identity
{
    public class TokenConfig : IEntityTypeConfiguration<Token>
    {
        public void Configure(EntityTypeBuilder<Token> builder)
        {
            builder.ToTable("tokens");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.RefreshToken).HasMaxLength(500).IsRequired();
            builder.Property(x => x.DeviceInfo).HasMaxLength(255);
            // UserId, RefreshExpireAt, RevokedAt — snake_case tự động

            builder.HasIndex(x => x.RefreshToken).IsUnique().HasDatabaseName("uq_tokens_refresh_token");
        }
    }
}
