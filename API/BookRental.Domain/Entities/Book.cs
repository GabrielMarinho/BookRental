using BookRental.Domain.Identity;
using BookRental.Domain.Interfaces.Entities;

namespace BookRental.Domain.Entities;

public class Book : BaseEntity<int>, IIdentifiable
{
    public string Name { get; set; }
    public string NameNormalized { get; set; }
    public int Total { get; set; }
    public int TotalAvailable { get; set; }
    public Guid Identifier { get; set; } = Guid.NewGuid();
}