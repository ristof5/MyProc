using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyProc.Web.Domain.Entities.Master;
using MyProc.Web.Domain.Enums;

namespace MyProc.Web.Data.Configurations;

/// <summary>
/// EF Core Fluent API configuration for <see cref="MasterVendor"/>.
/// </summary>
public class MasterVendorConfiguration : IEntityTypeConfiguration<MasterVendor>
{
    public void Configure(EntityTypeBuilder<MasterVendor> builder)
    {
        builder.ToTable("master_vendor", "public");

        builder.HasKey(v => v.VendorId);

        builder.Property(v => v.RVendorId)
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(v => v.VendorLoginCode)
            .HasMaxLength(50);

        builder.Property(v => v.VendorName)
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(v => v.Email)
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(v => v.PasswordHash)
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(v => v.FlagInitialChangePassword)
            .HasDefaultValue(false)
            .IsRequired();

        builder.Property(v => v.ActiveStatus)
            .HasConversion<string>()
            .HasMaxLength(20)
            .HasDefaultValue(VendorStatus.PENDING)
            .IsRequired();

        builder.Property(v => v.RequestDate)
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .IsRequired();

        builder.Property(v => v.ModifyDate)
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .IsRequired();

        builder.Property(v => v.ModifyBy)
            .HasMaxLength(255);

        builder.HasIndex(v => v.RVendorId)
            .IsUnique();

        builder.HasIndex(v => v.VendorLoginCode)
            .IsUnique();

        builder.HasIndex(v => v.Email)
            .IsUnique();

        builder.HasIndex(v => v.ActiveStatus);
    }
}
