using BookRental.Domain.Identity;

namespace BookRental.Domain.Entities.Identity;

public class Role : BaseIdentityRole<int>
{
    public string Text { get; set; }

    public Role(string name)
    {
        Name = name;
    }
}