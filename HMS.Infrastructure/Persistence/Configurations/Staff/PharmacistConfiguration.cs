using HMS.Domain.Entities.Staff;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HMS.Infrastructure.Persistence.Configurations.Staff
{
    public class PharmacistConfiguration : StaffMemberConfiguration<Pharmacist>
    {
        protected override string TableName => "Pharmacists";

        protected override void ConfigureRole(EntityTypeBuilder<Pharmacist> builder)
        {
            builder.Property(p => p.LicenseNumber).IsRequired().HasMaxLength(50);

            builder.HasIndex(p => p.LicenseNumber).IsUnique();
        }
    }
}
