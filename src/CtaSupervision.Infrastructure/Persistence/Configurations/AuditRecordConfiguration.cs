using CtaSupervision.Infrastructure.Persistence.Records;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CtaSupervision.Infrastructure.Persistence.Configurations;

internal sealed class AuditRecordConfiguration : IEntityTypeConfiguration<AuditRecord>
{
    public void Configure(EntityTypeBuilder<AuditRecord> builder)
    {
        builder.ToTable("AuditLog");
        builder.Property(record => record.User).HasMaxLength(ColumnLengths.UserName);
        builder.Property(record => record.PointId).HasMaxLength(ColumnLengths.Identifier);
        builder.HasIndex(record => record.Timestamp);
    }
}
