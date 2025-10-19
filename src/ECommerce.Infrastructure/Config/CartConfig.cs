using ECommerce.Domain.Orders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Infrastructure.Config;

public sealed class CartConfig : IEntityTypeConfiguration<Cart>
{
    public void Configure(EntityTypeBuilder<Cart> b)
    {
        b.ToTable("Carts");
        b.HasKey(x => x.Id);

        b.Property(x => x.CustomerId).IsRequired();
        b.Property(x => x.CreatedAt).IsRequired();

        b.HasMany(c => c.Items)
         .WithOne()
         .HasForeignKey("CartId")
         .OnDelete(DeleteBehavior.Cascade);

        b.Navigation(c => c.Items)
         .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

