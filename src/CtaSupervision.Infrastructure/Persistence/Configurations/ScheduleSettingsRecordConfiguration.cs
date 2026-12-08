using CtaSupervision.Infrastructure.Persistence.Records;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CtaSupervision.Infrastructure.Persistence.Configurations;

internal sealed class ScheduleSettingsRecordConfiguration : IEntityTypeConfiguration<ScheduleSettingsRecord>
{
    public void Configure(EntityTypeBuilder<ScheduleSettingsRecord> builder)
    {
        builder.ToTable("ScheduleSettings");
        builder.Property(record => record.Id).ValueGeneratedNever();
        builder.Property(record => record.UnoccupiedMode).HasConversion<string>().HasMaxLength(ColumnLengths.Identifier);
    }
}
