using BookRental.Domain.Identity;

namespace BookRental.Domain.Entities.Identity;

public class RoleClaim : BaseIdentityRoleClaim<int>
{
    public RoleClaim()
    { }

    public RoleClaim(string claimType, string claimValue, DateTime createdAt)
    {
        ClaimType = claimType;
        ClaimValue = claimValue;
        CreatedAt = createdAt;
    }

    public RoleClaim(string claimType, string claimValue, DateTime createdAt, int roleId)
    {
        ClaimType = claimType;
        ClaimValue = claimValue;
        CreatedAt = createdAt;
        RoleId = roleId;
    }
}