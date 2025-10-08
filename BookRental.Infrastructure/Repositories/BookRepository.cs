using System.Globalization;
using BookRental.Domain.Entities;
using BookRental.Domain.Interfaces.Repository;
using BookRental.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace BookRental.Infrastructure.Repositories;

public class BookRepository(BookRentalContext context) : BaseRepository(context), IBookRepository
{
    public async Task<(int total, IEnumerable<Book>? books)> GetAllAsync(int pageNumber, int pageSize, string? term)
    {
        var query = Context.Books.AsQueryable();

        if (!string.IsNullOrEmpty(term))
        {
            var baseTerm = term.AsSpan();
            var upperTerm = new Span<char>();
            var searchTerm = baseTerm
                .ToUpper(upperTerm, CultureInfo.CurrentCulture)
                .ToString();
            
            query = query.Where(e => e.NameNormalized.Contains(searchTerm));
        }

        var totalRecords = await query.CountAsync();
        var result = await query
            .OrderBy(e => e.Name)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (totalRecords, result);
    }

    public Task<Book?> GetByIdentifierAsync(Guid identifier)
    {
        return Context.Books.FirstOrDefaultAsync(e => e.Identifier == identifier);
    }

    public async Task UpdateTotalAvailableAsync(Guid identifier, int totalAvailable)
    {
        await Context.Books.Where(w => w.Identifier == identifier)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(entity => entity.TotalAvailable, totalAvailable));
    }
}