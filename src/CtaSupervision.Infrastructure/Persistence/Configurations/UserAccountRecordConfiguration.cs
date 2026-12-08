using CtaSupervision.Infrastructure.Persistence.Records;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CtaSupervision.Infrastructure.Persistence.Configurations;

internal sealed class UserAccountRecordConfiguration : IEntityTypeConfiguration<UserAccountRecord>
{
    public void Configure(EntityTypeBuilder<UserAccountRecord> builder)
    {
        builder.ToTable("Users");
        builder.Property(record => record.UserName).HasMaxLength(ColumnLengths.UserName);
        builder.Property(record => record.DisplayName).HasMaxLength(ColumnLengths.UserName);
        builder.Property(record => record.Role).HasMaxLength(ColumnLengths.Identifier);
        builder.HasIndex(record => record.UserName).IsUnique();
    }
}
