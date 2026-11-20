using AppointmentManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AppointmentManagement.DataAccess.Data.Configurations
{
    public class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
    {
        public void Configure(EntityTypeBuilder<Appointment> builder)
        {
            builder.ToTable("Appointments", table =>
            {
                table.HasCheckConstraint("CK_Appointments_DateRange", "[AppointmentStartDate]<[AppointmentEndDate]");
                table.HasTrigger("TR_Appointments_PreventOverlap");
            });

            // =========================
            // Primary Key
            // =========================

            builder.HasKey(x => x.AppointmentId);

            // =========================
            // Properties
            // =========================

            builder.Property(x => x.AppointmentId).HasColumnName("AppointmentID");
            builder.Property(x => x.CustomerUserId).HasColumnName("CustomerUserID");
            builder.Property(x => x.EmployeeId).HasColumnName("EmployeeID");
            builder.Property(x => x.ServiceId).HasColumnName("ServiceID");
            builder.Property(x => x.AppointmentStartDate).HasColumnName("AppointmentStartDate");
            builder.Property(x => x.AppointmentEndDate).HasColumnName("AppointmentEndDate");
            builder.Property(x => x.AppointmentStatusId).HasColumnName("AppointmentStatusID");
            builder.Property(x => x.Notes).HasColumnName("Notes").HasMaxLength(500);
            builder.Property(x => x.IsDeleted).HasColumnName("IsDeleted");
            builder.Property(x => x.CreatedDate).HasColumnName("CreatedDate").HasDefaultValueSql("SYSUTCDATETIME()");
            builder.Property(x => x.CreatedByUserId).HasColumnName("CreatedByUserID");
            builder.Property(x => x.EditedDate).HasColumnName("EditedDate");
            builder.Property(x => x.EditedByUserId).HasColumnName("EditedByUserID");
            builder.Property(x => x.RowVersion).HasColumnName("RowVersion").IsRowVersion();

            // =========================
            // Indexes
            // =========================

            builder.HasIndex(x => new
            {
                x.EmployeeId,
                x.AppointmentStartDate
            })
            .HasDatabaseName("IX_Appointments_Employee_StartDate");

            builder.HasIndex(x => new
            {
                x.CustomerUserId,
                x.AppointmentStartDate
            })
            .HasDatabaseName("IX_Appointments_Customer_StartDate");

            builder.HasIndex(x => new
            {
                x.EmployeeId,
                x.AppointmentStartDate,
                x.AppointmentEndDate
            })
            .HasDatabaseName("IX_Appointments_Employee_Dates");



            builder.HasIndex(x => x.ServiceId).HasDatabaseName("IX_Appointments_ServiceID");
            builder.HasIndex(x => x.AppointmentStatusId).HasDatabaseName("IX_Appointments_StatusID");

            // =========================
            // Relationships
            // =========================

            builder.HasOne(x => x.AppointmentStatus)
                .WithMany(x => x.Appointments)
                .HasForeignKey(x => x.AppointmentStatusId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Appointments_Status");

            builder.HasOne(x => x.Employee)
                .WithMany(x => x.Appointments)
                .HasForeignKey(x => x.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Appointments_Employee");

            builder.HasOne(x => x.Service)
                 .WithMany(x => x.Appointments)
                 .HasForeignKey(x => x.ServiceId)
                 .OnDelete(DeleteBehavior.Restrict)
                 .HasConstraintName("FK_Appointments_Service");

            builder.HasOne(x => x.CustomerUser)
                .WithMany(x => x.CustomerAppointments)
                .HasForeignKey(x => x.CustomerUserId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Appointments_CustomerUser");

            builder.HasOne(x => x.CreatedByUser)
                .WithMany(x => x.CreatedAppointments)
                .HasForeignKey(x => x.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Appointments_CreatedByUser");

            builder.HasOne(x => x.EditedByUser)
                .WithMany(x => x.EditedAppointments)
                .HasForeignKey(x => x.EditedByUserId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Appointments_EditedByUser");

            // =========================
            // Query Filter
            // =========================

            builder.HasQueryFilter(x => !x.IsDeleted);


        }
    }
}
