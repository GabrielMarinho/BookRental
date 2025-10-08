using BookRental.Domain.Entities;

namespace BookRental.Domain.Interfaces.Repository;

public interface IBookRepository
{
    Task<(int total, IEnumerable<Book>? books)> GetAllAsync(int pageNumber, int pageSize, string? term);
    Task<Book?> GetByIdentifierAsync(Guid identifier);
    Task UpdateTotalAvailableAsync(Guid identifier, int totalAvailable);
}