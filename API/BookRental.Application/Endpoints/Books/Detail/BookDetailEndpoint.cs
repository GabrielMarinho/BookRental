using BookRental.Domain.Extensions;
using BookRental.Domain.Interfaces.Repository;
using FastEndpoints;
using Microsoft.Extensions.Logging;

namespace BookRental.Application.Endpoints.Books.Detail;

public class BookDetailEndpoint(
    ILogger<BookDetailEndpoint> logger,
    IBookRepository bookRepository) : Endpoint<BookDetailRequest, BookDetailResponse>
{
    public override void Configure()
    {
        Get("/book/{Identifier:guid}");
    }

    public override async Task HandleAsync(BookDetailRequest req, CancellationToken ct)
    {
        logger.LogInformation("Handling Book Detail Request. Book Identifier: {Identifier}", req.Identifier);

        var book = await bookRepository
            .GetByIdentifierAsync(req.Identifier);
        
        if (book is null)
            AddError("Book not found.");
        
        ThrowIfAnyErrors();

        await Send
            .OkAsync(new BookDetailResponse(book?.ToDto()), ct);
    }
}