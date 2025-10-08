using System.Reflection;
using BookRental.Domain.Entities;
using BookRental.Domain.Entities.Identity;
using BookRental.Domain.Identity;
using BookRental.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;

namespace BookRental.Infrastructure.Context;

public class BookRentalContext(DbContextOptions<BookRentalContext> options) : BaseIdentityDbContext<User, Role, int>(options)
{
    public DbSet<User> Users { get; set; }
    public DbSet<Role> Role { get; set; }
    public DbSet<RoleClaim> RoleClaim { get; set; }
    public DbSet<UserClaim> UserClaim { get; set; }
    public DbSet<ClaimType> ClaimType { get; set; }
    public DbSet<ClaimValue> ClaimValue { get; set; }
    public DbSet<Book> Books { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        
        modelBuilder
            .Entity<BaseEntity<int>>()
            .HasQueryFilter(q => q.Active)
            .ToTable(nameof(BaseEntity<int>), t => t.ExcludeFromMigrations());

        SetIdentityTables(modelBuilder);
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSeeding((context, _) =>
        {
            var total = context.Set<Book>().Count();
            if (total > 0)
                return;

            context.Set<Book>().Add(new Book { Id = 1, Name = "On the Origin of Species", Total = 10, TotalAvailable = 9, Identifier = Guid.NewGuid(), CreatedAt = DateTime.Now, Active = true });
            context.Set<Book>().Add(new Book { Id = 2, Name = "The Great Gatsby", Total = 10, TotalAvailable = 5, Identifier = Guid.NewGuid(), CreatedAt = DateTime.Now, Active = true});
            context.Set<Book>().Add(new Book { Id = 3, Name = "The Catcher In The Rye", Total = 10, TotalAvailable = 1, Identifier = Guid.NewGuid(), CreatedAt = DateTime.Now, Active = true});
            context.Set<Book>().Add(new Book { Id = 4, Name = "1984", Total = 10, TotalAvailable = 10, Identifier = Guid.NewGuid(), CreatedAt = DateTime.Now, Active = true});
            context.Set<Book>().Add(new Book { Id = 5, Name = "The Outsiders", Total = 10, TotalAvailable = 0, Identifier = Guid.NewGuid(), CreatedAt = DateTime.Now, Active = false});
            
            context.SaveChanges();
        });
        
        base.OnConfiguring(optionsBuilder);
    }

    private static void SetIdentityTables(ModelBuilder modelBuilder)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            var tableName = entityType.GetTableName();

            // Rename default AspNet identity tables
            if (tableName.StartsWith("AspNet"))
            {
                entityType.SetTableName(tableName.Substring(6, tableName.Length - 7));
            }
        }
    }
}