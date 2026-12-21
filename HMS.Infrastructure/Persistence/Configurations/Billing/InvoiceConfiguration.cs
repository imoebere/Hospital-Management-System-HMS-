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
    public class InvoiceConfiguration : IEntityTypeConfiguration<Invoice>
    {
        public void Configure(EntityTypeBuilder<Invoice> builder)
        {
            builder.ToTable("Invoices");
            builder.HasKey(i => i.Id);

            builder.Property(i => i.InvoiceNumber).IsRequired().HasMaxLength(20);
            builder.Property(i => i.Status).HasConversion<string>().HasMaxLength(30);
            builder.Property(i => i.Notes).HasMaxLength(1000);
            // Money columns get decimal(18,2) from ConfigureConventions in the DbContext.
            // Balance has no setter, so EF Core does not map it.

            builder.HasOne(i => i.Patient)
                .WithMany(p => p.Invoices)
                .HasForeignKey(i => i.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(i => i.Admission)
                .WithMany()
                .HasForeignKey(i => i.AdmissionId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(i => i.InvoiceNumber).IsUnique();
            builder.HasIndex(i => new { i.PatientId, i.IssueDate });
            builder.HasIndex(i => i.Status);
        }
    }
}
