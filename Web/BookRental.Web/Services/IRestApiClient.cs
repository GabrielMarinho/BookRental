using System.Security.Claims;
using System.Text;
using System.Text.Json;

namespace BookRental.Web.Services;

public interface IRestApiClient
{
    Task<LoginResult?> LoginAsync(string email, string password, CancellationToken ct = default);
    Task<BookListResult?> GetBooksAsync(int pageNumber = 1, int pageSize = 50, string? term = null, CancellationToken ct = default);
    Task<BookDetailResult?> GetBookDetailAsync(Guid identifier, CancellationToken ct = default);
    Task<bool> RentBookAsync(Guid identifier, CancellationToken ct = default);
    Task<bool> ReturnBookAsync(Guid identifier, CancellationToken ct = default);
}

public record LoginResult(string email, string token);
public record BookDto(Guid Identifier, string Name, int Total, int TotalAvailable);
public record BookListResult(int total, IEnumerable<BookDto> books);
public record BookDetailResult(BookDto? book);
