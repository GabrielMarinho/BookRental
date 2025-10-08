using BookRental.Domain.Interfaces.Repository;
using FastEndpoints;

namespace BookRental.Application.Endpoints.Books.Rent;

public class BookRentEndpoint(IBookRepository bookRepository) : Endpoint<BookRentRequest, BookRentResponse>
{
    public override void Configure()
    {
        Post("/book/{Identifier:guid}/rent");
    }

    public override async Task HandleAsync(BookRentRequest req, CancellationToken ct)
    {
        var book = await bookRepository.GetByIdentifierAsync(req.Identifier);
        if (book is null)
            AddError("Book not found.");
        
        if (book?.TotalAvailable <= 0)
            AddError("Book is not available.");
        
        ThrowIfAnyErrors();

        var totalAvailable = book?.TotalAvailable - 1 ?? 0;
        // Prevent negative total available
        totalAvailable = totalAvailable < 0 ? 0 : totalAvailable;

        await bookRepository.UpdateTotalAvailableAsync(req.Identifier, totalAvailable);
        
        await Send.OkAsync(new BookRentResponse(totalAvailable), ct);
    }
}