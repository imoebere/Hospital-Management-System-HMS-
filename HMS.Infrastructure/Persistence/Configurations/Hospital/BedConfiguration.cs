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
    public class BedConfiguration : IEntityTypeConfiguration<Bed>
    {
        public void Configure(EntityTypeBuilder<Bed> builder)
        {
            builder.ToTable("Beds");
            builder.HasKey(b => b.Id);

            builder.Property(b => b.BedNumber).IsRequired().HasMaxLength(20);
            builder.Property(b => b.Status).HasConversion<string>().HasMaxLength(30);

            builder.HasOne(b => b.Room)
                .WithMany(r => r.Beds)
                .HasForeignKey(b => b.RoomId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(b => new { b.RoomId, b.BedNumber }).IsUnique();
            builder.HasIndex(b => b.Status);
        }
    }
}
