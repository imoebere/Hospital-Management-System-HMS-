using HMS.Domain.Entities.Patients;
using HMS.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;


namespace HMS.Infrastructure.Persistence.Configurations.Patients
{
    public class PatientConfiguration : IEntityTypeConfiguration<Patient>
    {
        public void Configure(EntityTypeBuilder<Patient> builder)
        {
            builder.ToTable("Patients");
            builder.HasKey(p => p.Id);

            builder.Property(p => p.PatientNumber).IsRequired().HasMaxLength(20);
            builder.Property(p => p.FirstName).IsRequired().HasMaxLength(100);
            builder.Property(p => p.LastName).IsRequired().HasMaxLength(100);
            builder.Property(p => p.Gender).HasConversion<string>().HasMaxLength(10);
            builder.Property(p => p.BloodGroup).HasConversion<string>().HasMaxLength(15);
            builder.Property(p => p.PhoneNumber).IsRequired().HasMaxLength(20);
            builder.Property(p => p.Email).HasMaxLength(256);
            builder.Property(p => p.Address).HasMaxLength(500);
            builder.Property(p => p.Allergies).HasMaxLength(1000);
            builder.Property(p => p.EmergencyContactName).HasMaxLength(200);
            builder.Property(p => p.EmergencyContactPhone).HasMaxLength(20);

            builder.HasIndex(p => p.PatientNumber).IsUnique();
            builder.HasIndex(p => p.PhoneNumber);
            builder.HasIndex(p => new { p.LastName, p.FirstName });

            // Optional login: walk in patients may not have an account
            builder.HasOne<ApplicationUser>()
                .WithOne()
                .HasForeignKey<Patient>(p => p.UserId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
