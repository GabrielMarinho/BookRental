using BookRental.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookRental.Web.Controllers;

[Authorize]
public class BooksController(IRestApiClient apiClient) : Controller
{
    public async Task<IActionResult> Index(int pageNumber = 1, int pageSize = 50, string? term = null)
    {
        var result = await apiClient.GetBooksAsync(pageNumber, pageSize, term);
        return View(result);
    }

    public async Task<IActionResult> Detail(Guid id)
    {
        var result = await apiClient.GetBookDetailAsync(id);
        if (result?.book is null)
            return NotFound();
        return View(result);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Rent(Guid id)
    {
        await apiClient.RentBookAsync(id);
        return RedirectToAction("Detail", new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Return(Guid id)
    {
        await apiClient.ReturnBookAsync(id);
        return RedirectToAction("Detail", new { id });
    }
}
