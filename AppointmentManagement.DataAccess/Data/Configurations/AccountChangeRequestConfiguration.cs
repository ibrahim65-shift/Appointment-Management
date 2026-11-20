using AppointmentManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AppointmentManagement.DataAccess.Data.Configurations
{
    public class AccountChangeRequestConfiguration : IEntityTypeConfiguration<AccountChangeRequest>
    {
        public void Configure(EntityTypeBuilder<AccountChangeRequest> builder)
        {
            builder.ToTable("AccountChangeRequests", table =>
            {
                table.HasCheckConstraint("CK_AccountChangeRequests_ChangeType", "[ChangeType] IN(1,2,3)");
                table.HasCheckConstraint("CK_AccountChangeRequests_AttemptCount", "[AttemptCount] >= 0");
                table.HasCheckConstraint("CK_AccountChangeRequests_Expiration", "[ExpiresAt] > [CreatedDate]");
            });

            // =========================
            // Primary Key
            // =========================

            builder.HasKey(x => x.AccountChangeRequestId);

            // =========================
            // Properties
            // =========================

            builder.Property(x => x.AccountChangeRequestId).HasColumnName("AccountChangeRequestID");
            builder.Property(x => x.UserId).HasColumnName("UserID").IsRequired();
            builder.Property(x => x.ChangeType).HasColumnName("ChangeType").HasConversion<byte>().IsRequired();
            builder.Property(x => x.NewValue).HasColumnName("NewValue").HasMaxLength(320).IsRequired();
            builder.Property(x => x.VerificationCodeHash).HasColumnName("VerificationCodeHash").HasMaxLength(500).IsRequired();
            builder.Property(x => x.ExpiresAt).HasColumnName("ExpiresAt").HasPrecision(0).IsRequired();
            builder.Property(x => x.AttemptCount).HasColumnName("AttemptCount").HasDefaultValue((byte)0).IsRequired();
            builder.Property(x => x.VerifiedAt).HasColumnName("VerifiedAt").HasPrecision(0);
            builder.Property(x => x.CreatedDate).HasColumnName("CreatedDate").HasPrecision(0)
                .HasDefaultValueSql("SYSUTCDATETIME()").IsRequired();

            // =========================
            // Indexes
            // =========================

            builder.HasIndex(x => new
            {
                x.UserId,
                x.ChangeType
            }).HasDatabaseName("IX_AccountChangeRequests_UserID_ChangeType");

            // =========================
            // Relationships
            // =========================

            builder.HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
