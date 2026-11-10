using AppointmentManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AppointmentManagement.DataAccess.Data.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users");

            //==================
            // Primary Key
            //==================

            builder.HasKey(x => x.UserId);

            //==================
            // Properties
            //==================

            builder.Property(x => x.UserId).HasColumnName("UserID");
            builder.Property(x => x.PersonId).HasColumnName("PersonID");
            builder.Property(x => x.UserName).HasColumnName("UserName").HasMaxLength(150);
            builder.Property(x => x.PasswordHash).HasColumnName("PasswordHash").HasMaxLength(255);
            builder.Property(x => x.RoleId).HasColumnName("RoleID");
            builder.Property(x => x.IsActive).HasColumnName("IsActive").HasDefaultValue(true);
            builder.Property(x => x.IsDeleted).HasColumnName("IsDeleted").HasDefaultValue(false);
            builder.Property(x => x.CreatedDate).HasColumnName("CreatedDate").HasDefaultValueSql("SYSUTCDATETIME()");
            builder.Property(x => x.CreatedByUserId).HasColumnName("CreatedByUserID");
            builder.Property(x => x.EditedDate).HasColumnName("EditedDate");
            builder.Property(x => x.EditedByUserId).HasColumnName("EditedByUserID");

            //==================
            // Indexes
            //==================

            builder.HasIndex(x => x.PersonId).IsUnique().HasDatabaseName("UQ_Users_PersonID");
            builder.HasIndex(x => x.UserName).IsUnique().HasDatabaseName("UQ_Users_UserName");

            //==================
            // Relationships
            //==================

            builder.HasOne(x => x.Person)
                .WithOne(p => p.User)
                .HasForeignKey<User>(x => x.PersonId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Users_People");

            builder.HasOne(x => x.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(x => x.RoleId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Users_Roles");

            builder.HasOne(x => x.CreatedByUser)
                .WithMany(u => u.CreatedUsers)
                .HasForeignKey(x => x.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Users_CreatedByUser");

            builder.HasOne(x => x.EditedByUser)
                .WithMany(u => u.EditedUsers)
                .HasForeignKey(x => x.EditedByUserId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Users_EditedByUser");

            // =========================
            // Query Filter
            // =========================

            builder.HasQueryFilter(x => !x.IsDeleted);
        }
    }
}
