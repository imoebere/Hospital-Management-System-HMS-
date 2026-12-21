using HMS.Domain.Entities.Hospital;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;


namespace HMS.Infrastructure.Persistence.Configurations.Hospital
{
    public class RoomConfiguration : IEntityTypeConfiguration<Room>
    {
        public void Configure(EntityTypeBuilder<Room> builder)
        {
            builder.ToTable("Rooms");
            builder.HasKey(r => r.Id);

            builder.Property(r => r.RoomNumber).IsRequired().HasMaxLength(20);
            builder.Property(r => r.RoomType).HasConversion<string>().HasMaxLength(30);

            builder.HasOne(r => r.Ward)
                .WithMany(w => w.Rooms)
                .HasForeignKey(r => r.WardId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(r => r.RoomNumber).IsUnique();
        }
    }
}
