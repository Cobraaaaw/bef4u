using CtaSupervision.Infrastructure.Persistence.Records;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CtaSupervision.Infrastructure.Persistence.Configurations;

internal sealed class ScheduleSlotRecordConfiguration : IEntityTypeConfiguration<ScheduleSlotRecord>
{
    public void Configure(EntityTypeBuilder<ScheduleSlotRecord> builder)
    {
        builder.ToTable("ScheduleSlots");
        builder.Property(record => record.Day).HasConversion<string>().HasMaxLength(ColumnLengths.Identifier);
        builder.Property(record => record.Mode).HasConversion<string>().HasMaxLength(ColumnLengths.Identifier);
        builder.HasIndex(record => record.Day);
    }
}
