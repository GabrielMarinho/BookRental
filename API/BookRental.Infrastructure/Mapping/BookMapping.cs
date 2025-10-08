using BookRental.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookRental.Infrastructure.Mapping;

public class BookMapping : IEntityTypeConfiguration<Book>
{
    public void Configure(EntityTypeBuilder<Book> builder)
    {
        // Table
        builder.ToTable("Books");

        // Primary Key
        builder.HasKey(b => b.Id);
        builder.Property(b => b.Id).ValueGeneratedOnAdd();

        // Properties
        builder.Property(b => b.Name)
            .IsRequired()
            .HasMaxLength(200)
            .HasColumnType("varchar(200)"); // MySQL

        builder.Property(b => b.NameNormalized)
            .IsRequired()
            .HasMaxLength(200)
            .HasColumnType("varchar(200)"); // MySQL
        
        builder.Property(b => b.Total)
            .IsRequired()
            .HasColumnType("int")
            .HasDefaultValue(0);

        builder.Property(b => b.TotalAvailable)
            .IsRequired()
            .HasColumnType("int")
            .HasDefaultValue(0);

        builder.Property(b => b.Identifier)
            .IsRequired()
            .HasColumnType("char(36)"); // store Guid as string for MySQL

        // Indexes
        builder.HasIndex(b => b.Identifier).IsUnique();

        // Timestamps/flags from BaseEntity
        builder.Property(b => b.CreatedAt)
            .IsRequired()
            .HasColumnType("datetime(6)");

        builder.Property(b => b.UpdatedAt)
            .HasColumnType("datetime(6)");

        builder.Property(b => b.Active)
            .IsRequired()
            .HasColumnType("tinyint(1)") // MySQL boolean
            .HasDefaultValue(true);
    }
}