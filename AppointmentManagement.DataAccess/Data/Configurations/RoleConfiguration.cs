using AppointmentManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AppointmentManagement.DataAccess.Data.Configurations
{
    public class RoleConfiguration : IEntityTypeConfiguration<Role>
    {
        public void Configure(EntityTypeBuilder<Role> builder)
        {
            builder.ToTable("Roles");

            //==================
            // Primary Key
            //==================

            builder.HasKey(x => x.RoleId);

            //==================
            // Properties
            //==================

            builder.Property(x => x.RoleId).HasColumnName("RoleID");
            builder.Property(x => x.RoleName).HasColumnName("RoleName").HasMaxLength(150).IsRequired();

            //==================
            // Indexes
            //==================

            builder.HasIndex(x => x.RoleName).IsUnique().HasDatabaseName("UQ_Roles_RoleName");
        }
    }
}
