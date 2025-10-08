using BookRental.Domain.Interfaces.Entities;
using Microsoft.AspNetCore.Identity;

namespace BookRental.Domain.Identity;

public class BaseIdentityRoleClaim<TKey> : IdentityRoleClaim<TKey>, IEntity<int> 
    where TKey : IEquatable<TKey>
{
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool Active { get; set; }
    public bool Deleted { get; set; }
}