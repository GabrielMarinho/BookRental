namespace BookRental.Domain.Dtos;

public record BookDto
{
    public Guid Identifier { get; set; }
    public string Name { get; set; }
    public int Total { get; set; }
    public int TotalAvailable { get; set; }
}