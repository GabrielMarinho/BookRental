using BookRental.Domain.Identity;

namespace BookRental.Domain.Entities.Identity;

public class ClaimType : BaseEntity<int>
{
    public string Type { get; set; }
    public string Description { get; set; }
    public virtual List<ClaimValue> ClaimValue { get; set; }
}