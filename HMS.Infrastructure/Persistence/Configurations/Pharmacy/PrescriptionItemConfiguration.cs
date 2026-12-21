using HMS.Domain.Entities.Pharmacy;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HMS.Infrastructure.Persistence.Configurations.Pharmacy
{
    public class PrescriptionItemConfiguration : IEntityTypeConfiguration<PrescriptionItem>
    {
        public void Configure(EntityTypeBuilder<PrescriptionItem> builder)
        {
            builder.ToTable("PrescriptionItems");
            builder.HasKey(i => i.Id);

            builder.Property(i => i.Dosage).IsRequired().HasMaxLength(100);
            builder.Property(i => i.Frequency).IsRequired().HasMaxLength(100);
            builder.Property(i => i.Instructions).HasMaxLength(500);

            // Items belong to the prescription
            builder.HasOne(i => i.Prescription)
                .WithMany(p => p.Items)
                .HasForeignKey(i => i.PrescriptionId)
                .OnDelete(DeleteBehavior.Cascade);

            // Never delete a drug that has been prescribed
            builder.HasOne(i => i.Medication)
                .WithMany(m => m.PrescriptionItems)
                .HasForeignKey(i => i.MedicationId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
