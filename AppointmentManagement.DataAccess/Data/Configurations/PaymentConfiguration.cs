using AppointmentManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AppointmentManagement.DataAccess.Data.Configurations
{
    public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
    {
        public void Configure(EntityTypeBuilder<Payment> builder)
        {
            builder.ToTable("Payments" , table=> 
            {
                table.HasCheckConstraint("CK_Payments_Amount", "[Amount] > 0");
            });

            //==================
            // Primary Key
            //==================

            builder.HasKey(x => x.PaymentId);

            //==================
            // Properties
            //==================

            builder.Property(x => x.PaymentId).HasColumnName("PaymentID");
            builder.Property(x => x.AppointmentId).HasColumnName("AppointmentID");
            builder.Property(x => x.Amount).HasColumnName("Amount").HasColumnType("decimal(10,2)");
            builder.Property(x => x.PaymentMethodId).HasColumnName("PaymentMethodID");
            builder.Property(x => x.PaymentDate).HasColumnName("PaymentDate");
            builder.Property(x => x.PaymentStatusId).HasColumnName("PaymentStatusID");
            builder.Property(x => x.CreatedDate).HasColumnName("CreatedDate").HasDefaultValueSql("SYSUTCDATETIME()");
            builder.Property(x => x.CreatedByUserId).HasColumnName("CreatedByUserID");
            builder.Property(x => x.EditedDate).HasColumnName("EditedDate");
            builder.Property(x => x.EditedByUserId).HasColumnName("EditedByUserID");

            //==================
            // Indexes
            //==================

            builder.HasIndex(x => x.AppointmentId).IsUnique().HasDatabaseName("UQ_Payments_AppointmentID");

            //==================
            // Relationships
            //==================

            builder.HasOne(x => x.Appointment)
                   .WithOne(x => x.Payment)
                   .HasForeignKey<Payment>(x => x.AppointmentId)
                   .OnDelete(DeleteBehavior.Restrict)
                   .HasConstraintName("FK_Payments_Appointment");

            builder.HasOne(x => x.PaymentMethod)
                   .WithMany(x => x.Payments)
                   .HasForeignKey(x => x.PaymentMethodId)
                   .OnDelete(DeleteBehavior.Restrict)
                   .HasConstraintName("FK_Payments_PaymentMethod");

            builder.HasOne(x => x.PaymentStatus)
                   .WithMany(x => x.Payments)
                   .HasForeignKey(x => x.PaymentStatusId)
                   .OnDelete(DeleteBehavior.Restrict)
                   .HasConstraintName("FK_Payments_PaymentStatus");

            builder.HasOne(x => x.CreatedByUser)
                   .WithMany(x => x.CreatedPayments)
                   .HasForeignKey(x => x.CreatedByUserId)
                   .OnDelete(DeleteBehavior.Restrict)
                   .HasConstraintName("FK_Payments_CreatedByUser");

            builder.HasOne(x => x.EditedByUser)
                   .WithMany(x => x.EditedPayments)
                   .HasForeignKey(x => x.EditedByUserId)
                   .OnDelete(DeleteBehavior.Restrict)
                   .HasConstraintName("FK_Payments_EditedByUser");
        }
    }
}
