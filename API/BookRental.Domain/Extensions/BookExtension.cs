using BookRental.Domain.Dtos;
using BookRental.Domain.Entities;

namespace BookRental.Domain.Extensions;

public static class BookExtension
{
    public static BookDto ToDto(this Book book)
    {
        return new BookDto
        {
            Identifier = book.Identifier,
            Name = book.Name,
            Total = book.Total,
            TotalAvailable = book.TotalAvailable
        };
    }
}