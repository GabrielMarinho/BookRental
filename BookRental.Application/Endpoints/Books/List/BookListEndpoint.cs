using BookRental.Domain.Dtos;
using BookRental.Domain.Extensions;
using BookRental.Domain.Interfaces.Repository;
using FastEndpoints;

namespace BookRental.Application.Endpoints.Books.List;

public class BookListEndpoint(IBookRepository bookRepository) : Endpoint<BookListRequest, BookListResponse>
{
    public override void Configure() => Get("/books");

    public override async Task HandleAsync(BookListRequest req, CancellationToken ct)
    {
        var response = await bookRepository
            .GetAllAsync(req.PageNumber, req.PageSize);

        await Send.OkAsync(new BookListResponse(
            response.total,
            response.books?
                .Select(s => s.ToDto())
                .ToList() ?? Enumerable.Empty<BookDto>()
        ), ct);
    }
}