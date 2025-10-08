using BookRental.Domain.Interfaces.Repository;
using FastEndpoints;

namespace BookRental.Application.Endpoints.Books.Return;

public class BookReturnEndpoint(IBookRepository bookRepository) : Endpoint<BookReturnRequest, BookReturnResponse>
{
    public override void Configure()
    {
        Post("/book/{Identifier:guid}/return");
    }

    public override async Task HandleAsync(BookReturnRequest req, CancellationToken ct)
    {
        var book = await bookRepository.GetByIdentifierAsync(req.Identifier);
        if (book is null)
            AddError("Book not found.");
        
        ThrowIfAnyErrors();
        
        var totalAvailable = book?.TotalAvailable + 1 ?? 0;
        await bookRepository.UpdateTotalAvailableAsync(req.Identifier, totalAvailable);
        
        await Send.OkAsync(new BookReturnResponse(totalAvailable), ct);
    }
}