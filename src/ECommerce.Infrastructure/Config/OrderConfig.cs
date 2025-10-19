using ECommerce.Domain.Orders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Infrastructure.Config;

public sealed class OrderConfig : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> b)
    {
        b.ToTable("Orders");
        b.HasKey(x => x.Id);

        b.Property(x => x.CustomerId).IsRequired();
        b.Property(x => x.Status).IsRequired();
        b.Property(x => x.CreatedAt).IsRequired();

        b.OwnsOne(x => x.ShippingAddress, a =>
        {
            a.Property(p => p.Line1).HasColumnName("Ship_Line1").HasMaxLength(200);
            a.Property(p => p.City).HasColumnName("Ship_City").HasMaxLength(100);
            a.Property(p => p.State).HasColumnName("Ship_State").HasMaxLength(100);
            a.Property(p => p.Zip).HasColumnName("Ship_Zip").HasMaxLength(20);
            a.Property(p => p.Country).HasColumnName("Ship_Country").HasMaxLength(2);
        });

        b.OwnsOne(x => x.Email, e =>
        {
            e.Property(p => p.Value).HasColumnName("Email").HasMaxLength(200);
        });

        // Map the navigation property and tell EF to use the backing field "_lines"
        b.HasMany(o => o.Lines)
         .WithOne()
         .HasForeignKey("OrderId")       // shadow FK on OrderLine
         .OnDelete(DeleteBehavior.Cascade);

        b.Navigation(o => o.Lines)
         .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
