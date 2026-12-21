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
    public class LabRequestConfiguration : IEntityTypeConfiguration<LabRequest>
    {
        public void Configure(EntityTypeBuilder<LabRequest> builder)
        {
            builder.ToTable("LabRequests");
            builder.HasKey(r => r.Id);

            builder.Property(r => r.RequestNumber).IsRequired().HasMaxLength(20);
            builder.Property(r => r.TestName).IsRequired().HasMaxLength(200);
            builder.Property(r => r.Priority).HasConversion<string>().HasMaxLength(20);
            builder.Property(r => r.Status).HasConversion<string>().HasMaxLength(30);
            builder.Property(r => r.ClinicalNotes).HasMaxLength(2000);

            builder.HasOne(r => r.Patient)
                .WithMany(p => p.LabRequests)
                .HasForeignKey(r => r.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(r => r.RequestedByDoctor)
                .WithMany(d => d.LabRequests)
                .HasForeignKey(r => r.RequestedByDoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(r => r.MedicalRecord)
                .WithMany(m => m.LabRequests)
                .HasForeignKey(r => r.MedicalRecordId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            // One request has at most one result
            builder.HasOne(r => r.Result)
                .WithOne(res => res.LabRequest)
                .HasForeignKey<LabResult>(res => res.LabRequestId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(r => r.RequestNumber).IsUnique();
            builder.HasIndex(r => new { r.Status, r.Priority });
        }
    }
}
