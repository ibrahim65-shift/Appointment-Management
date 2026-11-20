using AppointmentManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AppointmentManagement.DataAccess.Data.Configurations
{
    public class PersonConfiguration : IEntityTypeConfiguration<Person>
    {
        public void Configure(EntityTypeBuilder<Person> builder)
        {
            builder.ToTable("People");

            //==================
            // Primary Key
            //==================

            builder.HasKey(x => x.PersonId);

            //==================
            // Properties
            //==================

            builder.Property(x => x.PersonId).HasColumnName("PersonID");
            builder.Property(x => x.FirstName).HasColumnName("FirstName").HasMaxLength(100).IsRequired();
            builder.Property(x => x.SecondName).HasColumnName("SecondName").HasMaxLength(100).IsRequired();
            builder.Property(x => x.ThirdName).HasColumnName("ThirdName").HasMaxLength(100);
            builder.Property(x => x.LastName).HasColumnName("LastName").HasMaxLength(100).IsRequired();
            builder.Property(x => x.Email).HasColumnName("Email").HasMaxLength(150).IsRequired();
            builder.Property(x => x.MobilePhone).HasColumnName("MobilePhone").HasMaxLength(50).IsRequired();
            builder.Property(x => x.IsDeleted).HasColumnName("IsDeleted");
            builder.Property(x => x.CreatedDate).HasColumnName("CreatedDate").HasDefaultValueSql("SYSUTCDATETIME()");
            builder.Property(x => x.CreatedByUserId).HasColumnName("CreatedByUserID");
            builder.Property(x => x.EditedDate).HasColumnName("EditedDate");
            builder.Property(x => x.EditedByUserId).HasColumnName("EditedByUserID");

            //==================
            // Indexes
            //==================

            builder.HasIndex(x => x.Email).IsUnique().HasDatabaseName("UQ_People_Email");
            builder.HasIndex(x => x.MobilePhone).IsUnique().HasDatabaseName("UQ_People_MobilePhone");

            //==================
            // Relationships
            //==================

            builder.HasOne(x => x.CreatedByUser)
                   .WithMany(x => x.CreatedPeople)
                   .HasForeignKey(x => x.CreatedByUserId)
                   .OnDelete(DeleteBehavior.Restrict)
                   .HasConstraintName("FK_People_CreatedByUser");

            builder.HasOne(x => x.EditedByUser)
                   .WithMany(x => x.EditedPeople)
                   .HasForeignKey(x => x.EditedByUserId)
                   .OnDelete(DeleteBehavior.Restrict)
                   .HasConstraintName("FK_People_EditedByUser");

            // =========================
            // Query Filter
            // =========================

            builder.HasQueryFilter(x => !x.IsDeleted);
        }
    }
}
