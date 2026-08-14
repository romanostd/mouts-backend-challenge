using Ambev.DeveloperEvaluation.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ambev.DeveloperEvaluation.ORM.Mapping;

public class SaleConfiguration : IEntityTypeConfiguration<Sale>
{
    public void Configure(EntityTypeBuilder<Sale> builder)
    {
        builder.ToTable("Sales");

        builder.HasKey(sale => sale.Id);
        builder.Property(sale => sale.Id)
            .HasColumnType("uuid")
            .HasDefaultValueSql("gen_random_uuid()");

        builder.Property(sale => sale.SaleNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(sale => sale.SaleNumber)
            .IsUnique();

        builder.Property(sale => sale.SaleDate)
            .IsRequired();

        builder.Property(sale => sale.TotalAmount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(sale => sale.Cancelled)
            .IsRequired();

        builder.Property(sale => sale.CreatedAt)
            .IsRequired();

        builder.Property(sale => sale.UpdatedAt);

        builder.OwnsOne(sale => sale.Customer, customer =>
        {
            customer.Property(identity => identity.Id)
                .HasColumnName("CustomerId")
                .HasColumnType("uuid")
                .IsRequired();

            customer.Property(identity => identity.Name)
                .HasColumnName("CustomerName")
                .HasMaxLength(200)
                .IsRequired();
        });

        builder.OwnsOne(sale => sale.Branch, branch =>
        {
            branch.Property(identity => identity.Id)
                .HasColumnName("BranchId")
                .HasColumnType("uuid")
                .IsRequired();

            branch.Property(identity => identity.Name)
                .HasColumnName("BranchName")
                .HasMaxLength(200)
                .IsRequired();
        });

        builder.HasMany(sale => sale.Items)
            .WithOne()
            .HasForeignKey(item => item.SaleId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(sale => sale.Items)
            .HasField("_items")
            .UsePropertyAccessMode(PropertyAccessMode.Field)
            .AutoInclude();
    }
}
