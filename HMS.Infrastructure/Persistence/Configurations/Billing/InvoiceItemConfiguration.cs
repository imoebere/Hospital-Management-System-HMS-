using HMS.Domain.Entities.Billing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HMS.Infrastructure.Persistence.Configurations.Billing
{
    public class InvoiceItemConfiguration : IEntityTypeConfiguration<InvoiceItem>
    {
        public void Configure(EntityTypeBuilder<InvoiceItem> builder)
        {
            builder.ToTable("InvoiceItems");
            builder.HasKey(i => i.Id);

            builder.Property(i => i.ItemType).HasConversion<string>().HasMaxLength(30);
            builder.Property(i => i.Description).IsRequired().HasMaxLength(300);
            // LineTotal has no setter, so EF Core does not map it.

            builder.HasOne(i => i.Invoice)
                .WithMany(inv => inv.Items)
                .HasForeignKey(i => i.InvoiceId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(i => new { i.ItemType, i.ReferenceId });
        }
    }
}
