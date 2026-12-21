using HMS.Domain.Entities.Staff;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HMS.Infrastructure.Persistence.Configurations.Staff
{
    public class DoctorConfiguration : StaffMemberConfiguration<Doctor>
    {
        protected override string TableName => "Doctors";

        protected override void ConfigureRole(EntityTypeBuilder<Doctor> builder)
        {
            builder.Property(d => d.LicenseNumber).IsRequired().HasMaxLength(50);
            builder.Property(d => d.Specialization).IsRequired().HasMaxLength(100);

            builder.HasIndex(d => d.LicenseNumber).IsUnique();

            builder.HasOne(d => d.Department)
                .WithMany(dep => dep.Doctors)
                .HasForeignKey(d => d.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
