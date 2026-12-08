using CtaSupervision.Infrastructure.Persistence.Records;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CtaSupervision.Infrastructure.Persistence.Configurations;

internal sealed class MeasurementRecordConfiguration : IEntityTypeConfiguration<MeasurementRecord>
{
    public void Configure(EntityTypeBuilder<MeasurementRecord> builder)
    {
        builder.ToTable("Measurements");
        builder.Property(record => record.PointId).HasMaxLength(ColumnLengths.Identifier);
        builder.HasIndex(record => new { record.PointId, record.Timestamp });
    }
}
