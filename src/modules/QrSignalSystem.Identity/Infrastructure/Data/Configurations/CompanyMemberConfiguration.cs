using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QrSignalSystem.Identity.Domain.Entities;

namespace QrSignalSystem.Identity.Infrastructure.Data.Configurations;

public class CompanyMemberConfiguration : IEntityTypeConfiguration<CompanyMember>
{
    public void Configure(EntityTypeBuilder<CompanyMember> builder)
    {
        builder.HasKey(cm => cm.Id);

        builder.Property(cm => cm.CompanyId).IsRequired();

        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(cm => cm.CompanyId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(cm => cm.UserId).IsRequired();

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(cm => cm.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(cm => cm.Role).IsRequired().HasMaxLength(50);

        builder.Property(cm => cm.JoinedAt).IsRequired();

        builder.HasIndex(cm => new { cm.CompanyId, cm.UserId }).IsUnique();

        builder.ToTable("CompaniesMembers");
    }
}
