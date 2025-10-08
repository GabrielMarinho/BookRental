using BookRental.Domain.Dtos;

namespace BookRental.Application.Endpoints.Books.List;

public record BookListResponse(int total, IEnumerable<BookDto>? books);