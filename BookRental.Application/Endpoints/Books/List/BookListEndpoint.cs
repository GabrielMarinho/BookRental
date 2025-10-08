using BookRental.Domain.Dtos;
using BookRental.Domain.Extensions;
using BookRental.Domain.Interfaces.Repository;
using FastEndpoints;
using Microsoft.Extensions.Logging;

namespace BookRental.Application.Endpoints.Books.List;

public class BookListEndpoint(
    ILogger<BookListEndpoint> logger,
    IBookRepository bookRepository) : Endpoint<BookListRequest, BookListResponse>
{
    public override void Configure() => Get("/books");

    public override async Task HandleAsync(BookListRequest req, CancellationToken ct)
    {   
        logger.LogInformation("Handling Book List Request. Page Number: {PageNumber}, Page Size: {PageSize}, Term: {Term}", req.PageNumber, req.PageSize, req.Term);
        
        var response = await bookRepository
            .GetAllAsync(req.PageNumber, req.PageSize, req.Term);
    
        await Send.OkAsync(new BookListResponse(
            response.total,
            response.books?
                .Select(s => s.ToDto())
                .ToList() ?? Enumerable.Empty<BookDto>()
        ), ct);
    }
}