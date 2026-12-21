using HMS.Domain.Entities.Laboratory;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HMS.Infrastructure.Persistence.Configurations.Laboratory
{
    public class LabResultConfiguration : IEntityTypeConfiguration<LabResult>
    {
        public void Configure(EntityTypeBuilder<LabResult> builder)
        {
            builder.ToTable("LabResults");
            builder.HasKey(r => r.Id);

            builder.Property(r => r.ResultValue).IsRequired().HasMaxLength(500);
            builder.Property(r => r.Unit).HasMaxLength(50);
            builder.Property(r => r.ReferenceRange).HasMaxLength(100);
            builder.Property(r => r.Interpretation).HasMaxLength(2000);
            builder.Property(r => r.AttachmentUrl).HasMaxLength(1000);

            // The LabRequest <-> LabResult 1:1 is configured in LabRequestConfiguration

            builder.HasOne(r => r.PerformedByTechnician)
                .WithMany(t => t.LabResults)
                .HasForeignKey(r => r.PerformedByTechnicianId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
