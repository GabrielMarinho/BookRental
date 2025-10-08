using Microsoft.EntityFrameworkCore;

namespace BookRental.Infrastructure.Identity
{
    public class BaseDbContext(DbContextOptions options) : DbContext(options);
}
