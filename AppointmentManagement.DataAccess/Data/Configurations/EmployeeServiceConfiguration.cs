using AppointmentManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AppointmentManagement.DataAccess.Data.Configurations
{
    public class EmployeeServiceConfiguration : IEntityTypeConfiguration<EmployeeService>
    {
        public void Configure(EntityTypeBuilder<EmployeeService> builder)
        {
            builder.ToTable("EmployeeServices");

            //==================
            // Primary Key
            //==================

            builder.HasKey(x => new
            {
                x.EmployeeId,
                x.ServiceId
            });

            //==================
            // Properties
            //==================

            builder.Property(x => x.EmployeeId).HasColumnName("EmployeeID");
            builder.Property(x => x.ServiceId).HasColumnName("ServiceID");

            //==================
            // Indexes
            //==================

            builder.HasIndex(x => x.ServiceId).HasDatabaseName("IX_EmployeeServices_ServiceID");

            //==================
            // Relationships
            //==================

            builder.HasOne(x => x.Employee)
                .WithMany(x => x.EmployeeServices)
                .HasForeignKey(x => x.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EmployeeServices_Employees");

            builder.HasOne(x => x.Service)
                .WithMany(x => x.EmployeeServices)
                .HasForeignKey(x => x.ServiceId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EmployeeServices_Services");
        }
    }
}
