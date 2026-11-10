using AppointmentManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AppointmentManagement.DataAccess.Data.Configurations
{
    public class ServiceConfiguration : IEntityTypeConfiguration<Service>
    {
        public void Configure(EntityTypeBuilder<Service> builder)
        {
            builder.ToTable("Services" , table =>
            {
                table.HasCheckConstraint("CK_Services_EstimatedDurationMinutes", "[EstimatedDurationMinutes]>(0)");
                table.HasCheckConstraint("CK_Services_Price", "[Price]>(0)");
            });

            //==================
            // Primary Key
            //==================

            builder.HasKey(x => x.ServiceId);

            //==================
            // Properties
            //==================

            builder.Property(x => x.ServiceId).HasColumnName("ServiceID");
            builder.Property(x => x.ServiceName).HasColumnName("ServiceName").HasMaxLength(200);
            builder.Property(x => x.EstimatedDurationMinutes).HasColumnName("EstimatedDurationMinutes");
            builder.Property(x => x.Price).HasColumnName("Price").HasColumnType("decimal(10,2)");
            builder.Property(x => x.Description).HasColumnName("Description").HasMaxLength(500);
            builder.Property(x => x.IsActive).HasColumnName("IsActive").HasDefaultValue(true);
            builder.Property(x => x.IsDeleted).HasColumnName("IsDeleted").HasDefaultValue(false);
            builder.Property(x => x.CreatedDate).HasColumnName("CreatedDate").HasDefaultValueSql("SYSUTCDATETIME()");
            builder.Property(x => x.CreatedByUserId).HasColumnName("CreatedByUserID");
            builder.Property(x => x.EditedDate).HasColumnName("EditedDate");
            builder.Property(x => x.EditedByUserId).HasColumnName("EditedByUserID");

            //==================
            // Indexes
            //==================

            builder.HasIndex(x => x.ServiceName).IsUnique().HasDatabaseName("UQ_Services_ServiceName");

            //==================
            // Relationships
            //==================

            builder.HasOne(x => x.CreatedByUser)
                 .WithMany(x => x.CreatedServices)
                 .HasForeignKey(x => x.CreatedByUserId)
                 .OnDelete(DeleteBehavior.Restrict)
                 .HasConstraintName("FK_Services_CreatedByUser");

            builder.HasOne(x => x.EditedByUser)
                   .WithMany(x => x.EditedServices)
                   .HasForeignKey(x => x.EditedByUserId)
                   .OnDelete(DeleteBehavior.Restrict)
                   .HasConstraintName("FK_Services_EditedByUser");

            // =========================
            // Query Filter
            // =========================

            builder.HasQueryFilter(x => !x.IsDeleted);

        }
    }
}
