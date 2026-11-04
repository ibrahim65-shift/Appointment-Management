using AppointmentManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AppointmentManagement.DataAccess.Data.Configurations
{
    public class PaymentStatusConfiguration : IEntityTypeConfiguration<PaymentStatus>
    {
        public void Configure(EntityTypeBuilder<PaymentStatus> builder)
        {
            builder.ToTable("PaymentStatuses");

            //===================
            // Primary key
            //===================

            builder.HasKey(x => x.StatusId);

            //===================
            // Properties
            //===================

            builder.Property(x => x.StatusId).HasColumnName("StatusID");
            builder.Property(x => x.StatusName).HasColumnName("StatusName").HasMaxLength(150);

            //===================
            // Indexes
            //===================

            builder.HasIndex(x => x.StatusName).IsUnique().HasDatabaseName("UQ_PaymentStatuses_StatusName");
        }
    }
}
