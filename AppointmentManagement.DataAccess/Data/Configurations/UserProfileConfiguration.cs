using AppointmentManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AppointmentManagement.DataAccess.Data.Configurations
{
    public class UserProfileConfiguration : IEntityTypeConfiguration<UserProfile>
    {
        public void Configure(EntityTypeBuilder<UserProfile> builder)
        {
            builder.ToTable("UserProfiles" , table=>
            {
                table.HasCheckConstraint("CK_UserProfiles_Gender", "[Gender] IS NULL OR ([Gender]=(2) OR [Gender]=(1))");
            });

            //==================
            // Primary Key
            //==================

            builder.HasKey(x => x.UserId );

            //==================
            // Properties
            //==================

            builder.Property(x => x.UserId).HasColumnName("UserID");
            builder.Property(x => x.ProfileImageUrl).HasColumnName("ProfileImageUrl").HasMaxLength(500);
            builder.Property(x => x.Bio).HasColumnName("Bio").HasMaxLength(500);
            builder.Property(x => x.DateOfBirth).HasColumnName("DateOfBirth");
            builder.Property(x => x.Gender).HasColumnName("Gender");
            builder.Property(x => x.PreferredLanguage).HasColumnName("PreferredLanguage").HasMaxLength(10);
            builder.Property(x => x.TimeZone).HasColumnName("TimeZone").HasMaxLength(100);
            builder.Property(x => x.CreatedDate).HasColumnName("CreatedDate").HasDefaultValueSql("SYSUTCDATETIME()");
            builder.Property(x => x.EditedDate).HasColumnName("EditedDate");

            //==================
            // Relationships
            //==================

            builder.HasOne(x => x.User)
                   .WithOne(x => x.UserProfile)
                   .HasForeignKey<UserProfile>(x => x.UserId)
                   .OnDelete(DeleteBehavior.Restrict)
                   .HasConstraintName("FK_UserProfiles_Users");
        }
    }
}
