using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyProc.Web.Domain.Entities.User;
using MyProc.Web.Domain.Enums;

namespace MyProc.Web.Data.Configurations;

/// <summary>
/// EF Core Fluent API configuration for <see cref="MasterUser"/>.
/// </summary>
public class MasterUserConfiguration : IEntityTypeConfiguration<MasterUser>
{
    public void Configure(EntityTypeBuilder<MasterUser> builder)
    {
        builder.ToTable("master_user", "public");

        builder.HasKey(u => u.UserId);

        builder.Property(u => u.RUserId)
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(u => u.Email)
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(u => u.FirstName)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(u => u.LastName)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(u => u.Site)
            .HasMaxLength(100);

        builder.Property(u => u.Department)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(u => u.Position)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(u => u.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .HasDefaultValue(UserStatus.PENDING)
            .IsRequired();

        builder.Property(u => u.PasswordHash)
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(u => u.FlagInitialChangePassword)
            .HasDefaultValue(false)
            .IsRequired();

        builder.Property(u => u.RequestDate)
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .IsRequired();

        builder.Property(u => u.ModifyDate)
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .IsRequired();

        builder.Property(u => u.ModifyBy)
            .HasMaxLength(255);

        builder.HasIndex(u => u.RUserId)
            .IsUnique();

        builder.HasIndex(u => u.Email)
            .IsUnique();

        builder.HasIndex(u => u.Status);

        builder.HasOne(u => u.Role)
            .WithMany(r => r.Users)
            .HasForeignKey(u => u.RoleId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
