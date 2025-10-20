using ECommerce.Infrastructure.Outbox;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Infrastructure.Config;

public sealed class OutboxMessageConfig : IEntityTypeConfiguration<OutboxMessage>
{
    public void Configure(EntityTypeBuilder<OutboxMessage> b)
    {
        b.HasKey(x => x.Id);

        b.Property(x => x.Topic).HasMaxLength(200).IsRequired();
        b.Property(x => x.Type).HasMaxLength(200).IsRequired();
        b.Property(x => x.Payload).IsRequired();

        // Store enum as int (0..3)
        b.Property(x => x.Status).HasConversion<int>().IsRequired();

        b.HasIndex(x => new { x.Status, x.OccurredOnUtc });
        b.HasIndex(x => x.LockedUntilUtc);
    }
}


