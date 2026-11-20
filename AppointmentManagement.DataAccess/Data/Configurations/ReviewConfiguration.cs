using AppointmentManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AppointmentManagement.DataAccess.Data.Configurations
{
    public class ReviewConfiguration : IEntityTypeConfiguration<Review>
    {
        public void Configure(EntityTypeBuilder<Review> builder)
        {
            builder.ToTable("Reviews", table =>
            {
                table.HasCheckConstraint("CK_Reviews_Rating", "[Rating]>=(1) AND [Rating]<=(5)");
            });

            //==================
            // Primary Key
            //==================

            builder.HasKey(x => x.ReviewId);

            //==================
            // Properties
            //==================

            builder.Property(x => x.ReviewId).HasColumnName("ReviewID");
            builder.Property(x => x.AppointmentId).HasColumnName("AppointmentID");
            builder.Property(x => x.Rating).HasColumnName("Rating");
            builder.Property(x => x.Comment).HasColumnName("Comment").HasMaxLength(500);
            builder.Property(x => x.CreatedDate).HasColumnName("CreatedDate").HasDefaultValueSql("SYSUTCDATETIME()");
            builder.Property(x => x.CreatedByUserId).HasColumnName("CreatedByUserID");
            builder.Property(x => x.EditedDate).HasColumnName("EditedDate");
            builder.Property(x => x.EditedByUserId).HasColumnName("EditedByUserID");

            //==================
            // Indexes
            //==================

            builder.HasIndex(x => x.AppointmentId).IsUnique().HasDatabaseName("UQ_Reviews_AppointmentID");

            //==================
            // Relationships
            //==================

            builder.HasOne(x => x.Appointment)
                .WithOne(x => x.Review)
                .HasForeignKey<Review>(x => x.AppointmentId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Reviews_Appointment");

            builder.HasOne(x => x.CreatedByUser)
                .WithMany(x => x.CreatedReviews)
                .HasForeignKey(x => x.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Reviews_CreatedByUser");

            builder.HasOne(x => x.EditedByUser)
                .WithMany(x => x.EditedReviews)
                .HasForeignKey(x => x.EditedByUserId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Reviews_EditedByUser");
        }
    }
}
