using ECommerce.Domain.Orders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Infrastructure.Config;

public sealed class OrderLineConfig : IEntityTypeConfiguration<OrderLine>
{
    public void Configure(EntityTypeBuilder<OrderLine> b)
    {
        b.ToTable("OrderLines");
        b.HasKey(x => x.Id);

        b.Property<Guid>("OrderId").IsRequired();

        b.OwnsOne(x => x.UnitPrice, m =>
        {
            m.Property(p => p.Amount).HasColumnName("UnitPrice").HasColumnType("decimal(18,2)");
            m.Property(p => p.Currency).HasColumnName("Currency").HasMaxLength(3);
        });

        b.OwnsOne(x => x.Quantity, q =>
        {
            q.Property(p => p.Value).HasColumnName("Quantity");
        });

        b.Property(x => x.ProductId).IsRequired();
    }
}
