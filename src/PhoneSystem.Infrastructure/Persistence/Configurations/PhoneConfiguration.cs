using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PhoneSystem.Domain.Entities;

namespace PhoneSystem.Infrastructure.Persistence.Configurations;

public class PhoneConfiguration : IEntityTypeConfiguration<Phone>
{
    public void Configure(EntityTypeBuilder<Phone> builder)
    {
        builder.ToTable("Phones");

        builder.HasKey(p => p.PhoneId);

        builder.Property(p => p.Model)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(p => p.Color)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(p => p.CountryMadeIn)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasOne(p => p.User)
               .WithMany(u => u.Phones)
               .HasForeignKey(p => p.UserId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
