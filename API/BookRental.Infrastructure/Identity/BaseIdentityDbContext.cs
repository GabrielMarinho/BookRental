using BookRental.Domain.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BookRental.Infrastructure.Identity;

public class BaseIdentityDbContext<TUser, TRole, TKey>(DbContextOptions options) : 
    IdentityDbContext<TUser, TRole, TKey>(options)
    where TUser : BaseIdentityUser<TKey>
    where TRole : BaseIdentityRole<TKey>
    where TKey : IEquatable<TKey>;