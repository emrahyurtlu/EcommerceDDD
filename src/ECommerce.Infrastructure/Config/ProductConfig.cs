// File: ECommerce.Infrastructure/Config/ProductConfig.cs
using ECommerce.Domain.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Infrastructure.Config;

public sealed class ProductConfig : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> b)
    {
        b.ToTable("Products");
        b.HasKey(x => x.Id);

        b.Property(x => x.CategoryId).IsRequired();
        b.Property(x => x.IsActive).IsRequired();
        b.Property(x => x.CreatedAt).IsRequired();

        b.OwnsOne(x => x.Sku, sk =>
        {
            sk.Property(p => p.Value).HasColumnName("Sku").HasMaxLength(100).IsRequired();
        });

        b.OwnsOne(x => x.Name, n =>
        {
            n.Property(p => p.Value).HasColumnName("Name").HasMaxLength(200).IsRequired();
        });

        b.OwnsOne(x => x.Price, m =>
        {
            m.Property(p => p.Amount).HasColumnName("Price").HasColumnType("decimal(18,2)");
            m.Property(p => p.Currency).HasColumnName("Currency").HasMaxLength(3).HasDefaultValue("USD");
        });
    }
}
