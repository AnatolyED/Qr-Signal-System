using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QrSignalSystem.Identity.Domain.Entities;

namespace QrSignalSystem.Identity.Infrastructure.Data.Configurations;

public class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.HasKey(a => a.Id);

        builder.Property(a => a.UserId).IsRequired();

        builder.HasOne<User>()
            .WithOne()
            .HasForeignKey<Account>(a => a.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(a => a.UserId).IsUnique();

        builder.Property(a => a.FirstName).IsRequired(false).HasMaxLength(100);

        builder.Property(a => a.SecondName).IsRequired(false).HasMaxLength(100);

        builder.Property(a => a.LastName).IsRequired(false).HasMaxLength(100);

        builder.Property(a => a.PhoneNumber).IsRequired(false).HasMaxLength(15);

        builder.Property(a => a.Country).IsRequired(false).HasMaxLength(100);

        builder.Property(a => a.City).IsRequired(false).HasMaxLength(100);

        builder.Property(a => a.UpdatedAt).IsRequired(false);

        builder.ToTable("Accounts");
    }
}
