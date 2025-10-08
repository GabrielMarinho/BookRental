using FastEndpoints;

namespace BookRental.Application.Endpoints.Books.List;

public class BookListRequest
{
    [BindFrom("pageNumber")]
    public int PageNumber { get; set; }
    [BindFrom("pageSize")]
    public int PageSize { get; set; }
    [BindFrom("term")]
    public string? Term { get; set; }
}