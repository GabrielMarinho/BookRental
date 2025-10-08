using BookRental.Domain.Interfaces.Entities;
using Microsoft.AspNetCore.Identity;

namespace BookRental.Domain.Identity;

public class BaseIdentityUserClaim<TKey> : IdentityUserClaim<TKey>, IEntity<int> 
    where TKey : IEquatable<TKey>
{
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool Active { get; set; }
}