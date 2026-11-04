using AppointmentManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace AppointmentManagement.DataAccess.Data.Configurations
{
    public class PaymentMethodConfiguration : IEntityTypeConfiguration<PaymentMethod>
    {
        public void Configure(EntityTypeBuilder<PaymentMethod> builder)
        {
            builder.ToTable("PaymentMethods");

            //===================
            // Primary key
            //===================

            builder.HasKey(x => x.PaymentMethodId);

            //===================
            // Properties
            //===================

            builder.Property(x => x.PaymentMethodId).HasColumnName("PaymentMethodID");
            builder.Property(x => x.Method).HasColumnName("Method").HasMaxLength(150);

            //===================
            // Indexes
            //===================

            builder.HasIndex(x => x.Method).IsUnique().HasDatabaseName("UQ_PaymentMethods_Method");

        }
    }
}
