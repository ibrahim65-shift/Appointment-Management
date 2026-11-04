using AppointmentManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AppointmentManagement.DataAccess.Data.Configurations
{
    public class AppointmentStatusConfiguration : IEntityTypeConfiguration<AppointmentStatus>
    {
        public void Configure(EntityTypeBuilder<AppointmentStatus> builder)
        {
            builder.ToTable("AppointmentStatuses");

            //===================
            // Primary key
            //===================

            builder.HasKey(x => x.StatusId);

            //===================
            // Properties
            //===================

            builder.Property(x => x.StatusId).HasColumnName("StatusID");
            builder.Property(x => x.StatusName).HasColumnName("StatusName").HasMaxLength(150).IsRequired();

            //===================
            // Indexes
            //===================

            builder.HasIndex(x=>x.StatusName).IsUnique().HasDatabaseName("UQ_AppointmentStatuses_StatusName");
                   
        }
    }
}
