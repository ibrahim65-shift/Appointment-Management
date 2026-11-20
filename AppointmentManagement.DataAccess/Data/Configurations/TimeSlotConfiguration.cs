using AppointmentManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AppointmentManagement.DataAccess.Data.Configurations
{
    public class TimeSlotConfiguration : IEntityTypeConfiguration<TimeSlot>
    {
        public void Configure(EntityTypeBuilder<TimeSlot> builder)
        {
            builder.ToTable("TimeSlots", table =>
            {
                table.HasCheckConstraint("CK_TimeSlots_TimeRange", "[StartTime]<[EndTime]");
            });

            //==================
            // Primary Key
            //==================

            builder.HasKey(x => x.TimeSlotId);

            //==================
            // Properties
            //==================

            builder.Property(x => x.TimeSlotId).HasColumnName("TimeSlotID");
            builder.Property(x => x.EmployeeId).HasColumnName("EmployeeID");
            builder.Property(x => x.SlotDate).HasColumnName("SlotDate");
            builder.Property(x => x.StartTime).HasColumnName("StartTime");
            builder.Property(x => x.EndTime).HasColumnName("EndTime");
            builder.Property(x => x.IsAvailable).HasColumnName("IsAvailable").HasDefaultValue(true);

            //==================
            // Indexes
            //==================

            builder.HasIndex(x => new
            {
                x.EmployeeId,
                x.SlotDate,
                x.StartTime,
                x.EndTime
            })
            .IsUnique()
            .HasDatabaseName("UQ_TimeSlots_Employee_Date_Time");

            builder.HasIndex(x => new
            {
                x.EmployeeId,
                x.SlotDate
            })
            .HasDatabaseName("IX_TimeSlots_Employee_Date");

            //==================
            // Relationships
            //==================

            builder.HasOne(x => x.Employee)
                .WithMany(x => x.TimeSlots)
                .HasForeignKey(x => x.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_TimeSlots_Employee");
        }
    }
}
