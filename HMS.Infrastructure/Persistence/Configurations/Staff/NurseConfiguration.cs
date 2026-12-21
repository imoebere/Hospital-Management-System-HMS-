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
    public class NurseConfiguration : StaffMemberConfiguration<Nurse>
    {
        protected override string TableName => "Nurses";

        protected override void ConfigureRole(EntityTypeBuilder<Nurse> builder)
        {
            builder.Property(n => n.LicenseNumber).IsRequired().HasMaxLength(50);

            builder.HasIndex(n => n.LicenseNumber).IsUnique();

            builder.HasOne(n => n.Department)
                .WithMany(dep => dep.Nurses)
                .HasForeignKey(n => n.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
