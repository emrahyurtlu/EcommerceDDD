using ECommerce.Domain.Customers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Infrastructure.Config;

public sealed class CustomerConfig : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> b)
    {
        b.ToTable("Customers");
        b.HasKey(x => x.Id);
        b.Property(x => x.IsActive).IsRequired();
        b.Property(x => x.CreatedAt).IsRequired();

        b.OwnsOne(x => x.Name, n =>
        {
            n.Property(p => p.First).HasColumnName("FirstName").HasMaxLength(100).IsRequired();
            n.Property(p => p.Middle).HasColumnName("MiddleName").HasMaxLength(100);
            n.Property(p => p.Last).HasColumnName("Surname").HasMaxLength(100).IsRequired();
        });

        b.OwnsOne(x => x.Email, e =>
        {
            e.Property(p => p.Value).HasColumnName("Email").HasMaxLength(200).IsRequired();
            e.HasIndex(p => p.Value).IsUnique();
        });

        b.OwnsOne(x => x.DefaultShippingAddress, a =>
        {
            a.Property(p => p.Line1).HasColumnName("Ship_Line1").HasMaxLength(200);
            a.Property(p => p.City).HasColumnName("Ship_City").HasMaxLength(100);
            a.Property(p => p.State).HasColumnName("Ship_State").HasMaxLength(100);
            a.Property(p => p.Zip).HasColumnName("Ship_Zip").HasMaxLength(20);
            a.Property(p => p.Country).HasColumnName("Ship_Country").HasMaxLength(2);
        });
    }
}
