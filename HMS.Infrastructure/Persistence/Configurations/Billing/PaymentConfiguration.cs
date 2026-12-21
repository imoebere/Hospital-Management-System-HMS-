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
    public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
    {
        public void Configure(EntityTypeBuilder<Payment> builder)
        {
            builder.ToTable("Payments");
            builder.HasKey(p => p.Id);

            builder.Property(p => p.PaymentReference).IsRequired().HasMaxLength(50);
            builder.Property(p => p.Method).HasConversion<string>().HasMaxLength(30);
            builder.Property(p => p.Status).HasConversion<string>().HasMaxLength(30);
            builder.Property(p => p.TransactionId).HasMaxLength(100);
            builder.Property(p => p.Notes).HasMaxLength(500);

            // Never lose payment history when an invoice is touched
            builder.HasOne(p => p.Invoice)
                .WithMany(i => i.Payments)
                .HasForeignKey(p => p.InvoiceId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(p => p.ReceivedByAccountant)
                .WithMany(a => a.PaymentsReceived)
                .HasForeignKey(p => p.ReceivedByAccountantId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(p => p.PaymentReference).IsUnique();
            builder.HasIndex(p => p.TransactionId);
        }
    }
}
