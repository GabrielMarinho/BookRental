using BookRental.Domain.Entities;
using BookRental.Domain.Interfaces.Repository;
using BookRental.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace BookRental.Infrastructure.Repositories;

public class BookRepository(BookRentalContext context) : BaseRepository(context), IBookRepository
{
    public async Task<(int total, IEnumerable<Book>? books)> GetAllAsync(int pageNumber, int pageSize)
    {
        var totalRecords = await Context.Books.CountAsync();
        var result = await Context.Books
            .OrderBy(e => e.Name)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (totalRecords, result);
    }

    public Task<Book?> GetByIdentifierAsync(Guid identifier)
    {
        throw new NotImplementedException();
    }

    public async Task UpdateTotalAvailableAsync(Guid identifier, int totalAvailable)
    {
        await Context.Books.Where(w => w.Identifier == identifier)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(entity => entity.TotalAvailable, totalAvailable));
    }
}