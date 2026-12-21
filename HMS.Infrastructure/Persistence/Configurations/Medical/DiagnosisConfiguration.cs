using HMS.Domain.Entities.Medical;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HMS.Infrastructure.Persistence.Configurations.Medical
{
    public class DiagnosisConfiguration : IEntityTypeConfiguration<Diagnosis>
    {
        public void Configure(EntityTypeBuilder<Diagnosis> builder)
        {
            builder.ToTable("Diagnoses");
            builder.HasKey(d => d.Id);

            builder.Property(d => d.Code).IsRequired().HasMaxLength(10);
            builder.Property(d => d.Description).IsRequired().HasMaxLength(500);
            builder.Property(d => d.Type).HasConversion<string>().HasMaxLength(30);
            builder.Property(d => d.Notes).HasMaxLength(1000);

            // A diagnosis cannot exist without its record
            builder.HasOne(d => d.MedicalRecord)
                .WithMany(m => m.Diagnoses)
                .HasForeignKey(d => d.MedicalRecordId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(d => d.Code);
        }
    }
}
