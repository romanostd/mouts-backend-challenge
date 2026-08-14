using Ambev.DeveloperEvaluation.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ambev.DeveloperEvaluation.ORM.Mapping;

public class SaleItemConfiguration : IEntityTypeConfiguration<SaleItem>
{
    public void Configure(EntityTypeBuilder<SaleItem> builder)
    {
        builder.ToTable("SaleItems");

        builder.HasKey(item => item.Id);
        builder.Property(item => item.Id)
            .HasColumnType("uuid")
            .HasDefaultValueSql("gen_random_uuid()");

        builder.Property(item => item.SaleId)
            .IsRequired();

        builder.Property(item => item.Quantity)
            .IsRequired();

        builder.Property(item => item.UnitPrice)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(item => item.Discount)
            .HasPrecision(18, 4)
            .IsRequired();

        builder.Property(item => item.TotalAmount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(item => item.Cancelled)
            .IsRequired();

        builder.OwnsOne(item => item.Product, product =>
        {
            product.Property(identity => identity.Id)
                .HasColumnName("ProductId")
                .HasColumnType("uuid")
                .IsRequired();

            product.Property(identity => identity.Name)
                .HasColumnName("ProductName")
                .HasMaxLength(200)
                .IsRequired();
        });
    }
}
