using AppointmentManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AppointmentManagement.DataAccess.Data.Configurations
{
    public class RefreshTokenConfiguration: IEntityTypeConfiguration<RefreshToken>
    {
        public void Configure(EntityTypeBuilder<RefreshToken> builder)
        {
            builder.ToTable("RefreshTokens");

            // =========================
            // Primary Key
            // =========================

            builder.HasKey(x => x.RefreshTokenId);

            // =========================
            // Properties
            // =========================

            builder.Property(x => x.RefreshTokenId).HasColumnName("RefreshTokenID");
            builder.Property(x => x.UserId).HasColumnName("UserID");
            builder.Property(x => x.TokenHash).HasColumnName("TokenHash").HasMaxLength(255).IsRequired();
            builder.Property(x => x.ExpiresAt).HasColumnName("ExpiresAt").IsRequired();
            builder.Property(x => x.CreatedAt).HasColumnName("CreatedAt").HasDefaultValueSql("SYSUTCDATETIME()").IsRequired();
            builder.Property(x => x.RevokedAt).HasColumnName("RevokedAt");
            
            // =========================
            // Indexes
            // =========================

            builder.HasIndex(x => x.TokenHash).IsUnique().HasDatabaseName("UQ_Refreshtokens_TokenHash");
            builder.HasIndex(x => x.UserId).HasDatabaseName("IX_RefreshTokens_UserID");

            // =========================
            // Relationships
            // =========================

            builder.HasOne(x => x.User)
                .WithMany(x => x.RefreshTokens)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_RefreshTokens_Users");

         
        }
    }
}
