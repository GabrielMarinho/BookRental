using BookRental.Domain.Interfaces.Entities;
using Microsoft.AspNetCore.Identity;

namespace BookRental.Domain.Identity;

public class BaseIdentityUser<TKey> : IdentityUser<TKey>, IEntity<TKey> 
    where TKey : IEquatable<TKey>
{
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool Active { get; set; }
}