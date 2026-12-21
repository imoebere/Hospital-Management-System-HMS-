using HMS.Domain.Common;
using HMS.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HMS.Infrastructure.Persistence.Configurations.Staff
{
    public abstract class StaffMemberConfiguration<TStaff> : IEntityTypeConfiguration<TStaff>
    where TStaff : StaffMember
    {
        protected abstract string TableName { get; }

        public void Configure(EntityTypeBuilder<TStaff> builder)
        {
            builder.ToTable(TableName);
            builder.HasKey(s => s.Id);

            builder.Property(s => s.StaffNumber).IsRequired().HasMaxLength(20);
            builder.Property(s => s.FirstName).IsRequired().HasMaxLength(100);
            builder.Property(s => s.LastName).IsRequired().HasMaxLength(100);
            builder.Property(s => s.Email).IsRequired().HasMaxLength(256);
            builder.Property(s => s.PhoneNumber).HasMaxLength(20);
            builder.Property(s => s.EmploymentStatus).HasConversion<string>().HasMaxLength(30);

            builder.HasIndex(s => s.StaffNumber).IsUnique();
            builder.HasIndex(s => s.Email).IsUnique();

            // Real FK to the Identity Users table, one profile per login
            builder.HasOne<ApplicationUser>()
                .WithOne()
                .HasForeignKey<TStaff>(s => s.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            ConfigureRole(builder);
        }

        /// <summary>Override to map the fields specific to one role.</summary>
        protected virtual void ConfigureRole(EntityTypeBuilder<TStaff> builder)
        {
        }
    }
}
