using BookRental.Domain.Dtos;

namespace BookRental.Application.Endpoints.Books.Detail;

public record BookDetailResponse(BookDto? book);