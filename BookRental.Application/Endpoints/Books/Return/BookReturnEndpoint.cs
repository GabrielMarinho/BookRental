using BookRental.Domain.Interfaces.Repository;
using FastEndpoints;
using Microsoft.Extensions.Logging;

namespace BookRental.Application.Endpoints.Books.Return;

public class BookReturnEndpoint(
    ILogger<BookReturnEndpoint> logger,
    IBookRepository bookRepository) : Endpoint<BookReturnRequest, BookReturnResponse>
{
    public override void Configure()
    {
        Post("/book/{Identifier:guid}/return");
    }

    public override async Task HandleAsync(BookReturnRequest req, CancellationToken ct)
    {
        logger.LogInformation("Handling Book Return Request. Book Identifier: {Identifier}", req.Identifier);
        
        var book = await bookRepository.GetByIdentifierAsync(req.Identifier);
        if (book is null)
            AddError("Book not found.");
        
        ThrowIfAnyErrors();
        
        var totalAvailable = book?.TotalAvailable + 1 ?? 0;
        
        if (totalAvailable > book?.Total)
            AddError("Cannot return book. The number of available copies cannot exceed the total inventory.");
        
        ThrowIfAnyErrors();
        
        await bookRepository.UpdateTotalAvailableAsync(req.Identifier, totalAvailable);
        
        await Send.OkAsync(new BookReturnResponse(totalAvailable), ct);
    }
}