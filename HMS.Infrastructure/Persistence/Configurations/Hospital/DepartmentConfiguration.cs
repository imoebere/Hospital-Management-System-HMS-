using HMS.Domain.Entities.Hospital;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HMS.Infrastructure.Persistence.Configurations.Hospital
{
    public class DepartmentConfiguration : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.ToTable("Departments");
            builder.HasKey(d => d.Id);

            builder.Property(d => d.Name).IsRequired().HasMaxLength(100);
            builder.Property(d => d.Code).IsRequired().HasMaxLength(20);
            builder.Property(d => d.Description).HasMaxLength(500);

            builder.HasIndex(d => d.Name).IsUnique();
            builder.HasIndex(d => d.Code).IsUnique();
        }
    }
}
