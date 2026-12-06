using EMS.API.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EMS.API.Data.Configurations
{
    public class AttendanceConfiguration : IEntityTypeConfiguration<Attendance>
    {
        public void Configure(EntityTypeBuilder<Attendance> builder)
        {
            builder.ToTable("Attendances");

            builder.HasKey(a => a.Id);

            builder.Property(a => a.Date)
                .IsRequired()
                .HasColumnType("date");

            builder.Property(a => a.Status)
                .IsRequired()
                .HasConversion<int>()
                .HasDefaultValue(AttendanceStatus.Present);

            builder.Property(a => a.Remarks)
                .HasMaxLength(500);

            // Audit fields
            builder.Property(a => a.CreatedAt)
                .IsRequired()
                .HasDefaultValueSql("GETUTCDATE()");

            builder.Property(a => a.CreatedBy)
                .HasMaxLength(100);

            builder.Property(a => a.UpdatedBy)
                .HasMaxLength(100);

            // Ignore computed property
            builder.Ignore(a => a.WorkDuration);

            // Relationships
            builder.HasOne(a => a.Employee)
                .WithMany(e => e.Attendances)
                .HasForeignKey(a => a.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);

            // Indexes
            // One attendance row per employee per day
            builder.HasIndex(a => new { a.EmployeeId, a.Date })
                .IsUnique()
                .HasDatabaseName("IX_Attendances_EmployeeId_Date");

            builder.HasIndex(a => a.Date)
                .HasDatabaseName("IX_Attendances_Date");

            builder.HasIndex(a => a.Status)
                .HasDatabaseName("IX_Attendances_Status");
        }
    }
}
