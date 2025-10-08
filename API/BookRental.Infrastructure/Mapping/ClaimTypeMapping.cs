using BookRental.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookRental.Infrastructure.Mapping;

public class ClaimTypeMap : IEntityTypeConfiguration<ClaimType>
{
    public void Configure(EntityTypeBuilder<ClaimType> builder)
    {
        builder.HasIndex(u => u.Type).IsUnique();
        builder.Property(u => u.Description).IsRequired();
    }
}