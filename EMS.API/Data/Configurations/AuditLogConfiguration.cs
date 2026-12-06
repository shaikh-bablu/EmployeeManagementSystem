using EMS.API.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EMS.API.Data.Configurations
{
    public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
    {
        public void Configure(EntityTypeBuilder<AuditLog> builder)
        {
            builder.ToTable("AuditLogs");

            builder.HasKey(a => a.Id);

            // BIGINT identity
            builder.Property(a => a.Id)
                .ValueGeneratedOnAdd();

            builder.Property(a => a.UserId)
                .HasMaxLength(50);

            builder.Property(a => a.UserName)
                .HasMaxLength(256);

            builder.Property(a => a.Action)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(a => a.EntityName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(a => a.EntityId)
                .HasMaxLength(50);

            builder.Property(a => a.Details)
                .HasMaxLength(4000);

            builder.Property(a => a.IpAddress)
                .HasMaxLength(45); // IPv6 max length

            builder.Property(a => a.HttpMethod)
                .HasMaxLength(10);

            builder.Property(a => a.Path)
                .HasMaxLength(500);

            builder.Property(a => a.StatusCode);

            builder.Property(a => a.Timestamp)
                .IsRequired()
                .HasDefaultValueSql("GETUTCDATE()");

            // Indexes — optimized for audit queries
            builder.HasIndex(a => a.Timestamp)
                .HasDatabaseName("IX_AuditLogs_Timestamp")
                .IsDescending();

            builder.HasIndex(a => new { a.EntityName, a.EntityId })
                .HasDatabaseName("IX_AuditLogs_Entity");

            builder.HasIndex(a => a.UserId)
                .HasDatabaseName("IX_AuditLogs_UserId");

            builder.HasIndex(a => a.Action)
                .HasDatabaseName("IX_AuditLogs_Action");
        }
    }
}
