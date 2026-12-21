using HMS.Domain.Entities.Medical;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;


namespace HMS.Infrastructure.Persistence.Configurations.Medical
{
    public class VitalSignConfiguration : IEntityTypeConfiguration<VitalSign>
    {
        public void Configure(EntityTypeBuilder<VitalSign> builder)
        {
            builder.ToTable("VitalSigns");
            builder.HasKey(v => v.Id);

            builder.Property(v => v.Temperature).HasPrecision(4, 1);       // 36.6
            builder.Property(v => v.OxygenSaturation).HasPrecision(5, 2);  // 98.50
            builder.Property(v => v.Weight).HasPrecision(5, 2);            // 72.40
            builder.Property(v => v.Height).HasPrecision(5, 1);            // 175.0

            builder.HasOne(v => v.Patient)
                .WithMany(p => p.VitalSigns)
                .HasForeignKey(v => v.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(v => v.MedicalRecord)
                .WithMany(m => m.VitalSigns)
                .HasForeignKey(v => v.MedicalRecordId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(v => v.RecordedByNurse)
                .WithMany(n => n.VitalSignsRecorded)
                .HasForeignKey(v => v.RecordedByNurseId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(v => new { v.PatientId, v.RecordedAt });
        }
    }
}
