using HMS.Domain.Entities.Staff;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HMS.Infrastructure.Persistence.Configurations.Staff
{
    public class LabTechnicianConfiguration : StaffMemberConfiguration<LabTechnician>
    {
        protected override string TableName => "LabTechnicians";

        protected override void ConfigureRole(EntityTypeBuilder<LabTechnician> builder)
        {
            builder.Property(t => t.LicenseNumber).IsRequired().HasMaxLength(50);

            builder.HasIndex(t => t.LicenseNumber).IsUnique();
        }
    }
}
