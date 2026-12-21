using HMS.Domain.Entities.Patients;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;


namespace HMS.Infrastructure.Persistence.Configurations.Patients
{
    public class AdmissionConfiguration : IEntityTypeConfiguration<Admission>
    {
        public void Configure(EntityTypeBuilder<Admission> builder)
        {
            builder.ToTable("Admissions");
            builder.HasKey(a => a.Id);

            builder.Property(a => a.AdmissionNumber).IsRequired().HasMaxLength(20);
            builder.Property(a => a.ReasonForAdmission).IsRequired().HasMaxLength(1000);
            builder.Property(a => a.Status).HasConversion<string>().HasMaxLength(30);
            builder.Property(a => a.DischargeSummary).HasMaxLength(4000);

            builder.HasOne(a => a.Patient)
                .WithMany(p => p.Admissions)
                .HasForeignKey(a => a.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(a => a.Bed)
                .WithMany(b => b.Admissions)
                .HasForeignKey(a => a.BedId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(a => a.AdmittingDoctor)
                .WithMany(d => d.Admissions)
                .HasForeignKey(a => a.AdmittingDoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(a => a.AdmissionNumber).IsUnique();
            builder.HasIndex(a => new { a.BedId, a.Status });
        }
    }
}
