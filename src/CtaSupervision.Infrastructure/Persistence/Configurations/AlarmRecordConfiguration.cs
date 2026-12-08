using CtaSupervision.Infrastructure.Persistence.Records;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CtaSupervision.Infrastructure.Persistence.Configurations;

internal sealed class AlarmRecordConfiguration : IEntityTypeConfiguration<AlarmRecord>
{
    public void Configure(EntityTypeBuilder<AlarmRecord> builder)
    {
        builder.ToTable("Alarms");
        builder.Property(record => record.Code).HasMaxLength(ColumnLengths.Identifier);
        builder.Property(record => record.Label).HasMaxLength(ColumnLengths.Label);
        builder.Property(record => record.Severity).HasConversion<string>().HasMaxLength(ColumnLengths.Identifier);
        builder.Property(record => record.AcknowledgedBy).HasMaxLength(ColumnLengths.UserName);
        builder.HasIndex(record => record.ClearedAt);
        builder.HasIndex(record => record.RaisedAt);
    }
}
