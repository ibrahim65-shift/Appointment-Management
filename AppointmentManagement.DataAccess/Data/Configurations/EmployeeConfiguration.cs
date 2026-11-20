using AppointmentManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace AppointmentManagement.DataAccess.Data.Configurations
{
    public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.ToTable("Employees", table =>
            {
                table.HasCheckConstraint("CK_Employees_Salary", "[Salary] >= 0");
            });

            //==================
            // Primary Key
            //==================

            builder.HasKey(x => x.EmployeeId);

            //==================
            // Properties
            //==================

            builder.Property(x => x.EmployeeId).HasColumnName("EmployeeID");
            builder.Property(x => x.PersonId).HasColumnName("PersonID");
            builder.Property(x => x.Salary).HasColumnName("Salary").HasColumnType("decimal(10,2)");
            builder.Property(x => x.HireDate).HasColumnName("HireDate");
            builder.Property(x => x.IsActive).HasColumnName("IsActive").HasDefaultValue(true);
            builder.Property(x => x.IsDeleted).HasColumnName("IsDeleted").HasDefaultValue(false);
            builder.Property(x => x.CreatedDate).HasColumnName("CreatedDate").HasDefaultValueSql("SYSUTCDATETIME()");
            builder.Property(x => x.CreatedByUserId).HasColumnName("CreatedByUserID");
            builder.Property(x => x.EditedDate).HasColumnName("EditedDate");
            builder.Property(x => x.EditedByUserId).HasColumnName("EditedByUserID");

            //==================
            // Indexes
            //==================

            builder.HasIndex(x => x.PersonId).IsUnique().HasDatabaseName("UQ_Employees_PersonID");

            //==================
            // Relationships
            //==================

            builder.HasOne(x => x.Person)
                .WithOne(x => x.Employee)
                .HasForeignKey<Employee>(x => x.PersonId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Employees_People");

            builder.HasOne(x => x.CreatedByUser)
                .WithMany(x => x.CreatedEmployees)
                .HasForeignKey(x => x.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Employees_CreatedByUser");

            builder.HasOne(x => x.EditedByUser)
                .WithMany(x => x.EditedEmployees)
                .HasForeignKey(x => x.EditedByUserId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Employees_EditedByUser");

            // =========================
            // Query Filter
            // =========================

            builder.HasQueryFilter(x => !x.IsDeleted);

        }
    }
}
