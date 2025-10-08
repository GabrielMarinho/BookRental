using BookRental.Domain.Identity;

namespace BookRental.Domain.Entities.Identity;

public class ClaimValue : BaseEntity<int>
{
    public string Value { get; set; }
    public virtual ClaimType ClaimType { get; set; }
    public string Description { get; set; }
}