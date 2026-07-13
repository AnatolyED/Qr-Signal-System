using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QrSignalSystem.Identity.Domain.Entities;

namespace QrSignalSystem.Identity.Infrastructure.Data.Configurations;

public class CompanyConfiguration : IEntityTypeConfiguration<Company>
{
    public void Configure(EntityTypeBuilder<Company> builder)
    {
        builder.HasKey(c => c.Id);

        builder.Property(c => c.OwnerId).IsRequired();

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(c => c.OwnerId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(c => c.Name).IsRequired().HasMaxLength(100);

        builder.Property(c => c.Description).IsRequired(false).HasMaxLength(2048);

        builder.Property(c => c.LogoUrl).IsRequired(false).HasMaxLength(128);

        builder.Property(c => c.CreatedAt).IsRequired();

        builder.Property(c => c.UpdatedAt).IsRequired(false);

        builder.HasMany<CompanyMember>()
            .WithOne()
            .HasForeignKey(cm => cm.CompanyId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Metadata
            .FindNavigation(nameof(Company.Members))!
            .SetPropertyAccessMode(PropertyAccessMode.Field);

        builder.ToTable("Companies");
    }
}