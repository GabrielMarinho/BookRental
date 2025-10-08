using FastEndpoints;

namespace BookRental.Application.Endpoints.Books.List;

public class BookListRequest
{
    [FromQuery, BindFrom("pageNumber")]
    public int PageNumber { get; set; }
    [FromQuery, BindFrom("pageSize")]
    public int PageSize { get; set; }
    [FromQuery, BindFrom("term")]
    public string? Term { get; set; }
}