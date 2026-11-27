using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyProc.Web.Domain.Entities.Auth;
using MyProc.Web.Domain.Enums;

namespace MyProc.Web.Data.Configurations;

/// <summary>
/// EF Core Fluent API configuration for <see cref="ConfigRole"/>.
/// </summary>
public class ConfigRoleConfiguration : IEntityTypeConfiguration<ConfigRole>
{
    public void Configure(EntityTypeBuilder<ConfigRole> builder)
    {
        builder.ToTable("config_role", "public");

        builder.HasKey(r => r.RoleId);

        builder.Property(r => r.RoleName)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(r => r.RoleDescription)
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(r => r.StatusRole)
            .HasConversion<string>()
            .HasMaxLength(20)
            .HasDefaultValue(RoleStatus.ACTIVE)
            .IsRequired();

        builder.Property(r => r.ModifyDate)
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .IsRequired();

        builder.Property(r => r.ModifyBy)
            .HasMaxLength(255);

        builder.HasIndex(r => r.RoleName)
            .IsUnique();
    }
}
