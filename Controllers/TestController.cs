using Microsoft.AspNetCore.Mvc;
using AspCoreFirstApp2526.Services;

namespace AspCoreFirstApp2526.Controllers;

public class TestController : Controller
{
    private readonly IMovieService _service;
    

    public async Task<IActionResult> ByName(string genre)
        => Json((await _service.GetByGenreNameAsync(genre)).Select(m => m.Name));

    public async Task<IActionResult> Ordered()
        => Json((await _service.GetAllOrderedAsync()).Select(m => m.Name));

    public async Task<IActionResult> ById(Guid genreId)
        => Json((await _service.GetByGenreIdAsync(genreId)).Select(m => m.Name));

    public async Task<IActionResult> Paged(Guid genreId, int page = 1, int pageSize = 2)
    {
        var r = await _service.GetAvailableByGenrePagedAsync(genreId, "name", page, pageSize);
        return Json(new { r.Total, r.Page, r.TotalPages, Items = r.Items.Select(m => m.Name) });
    }

    public async Task<IActionResult> PagedBad(Guid genreId, int page = 1, int pageSize = 2)
    {
        var r = await _service.GetAvailableByGenrePagedEarlyToListAsync(genreId, "name", page, pageSize);
        return Json(new { r.Total, r.Page, r.TotalPages, Items = r.Items.Select(m => m.Name) });
    }
    public async Task<IActionResult> List()
    => Json(await _service.GetMovieListAsync());


public async Task<IActionResult> CountByGenre()
    => Json(await _service.GetMovieCountByGenreAsync());

public async Task<IActionResult> Search(string? keyword, Guid? genreId, bool onlyAvailable = false)
    => Json((await _service.SearchAsync(keyword, genreId, onlyAvailable)).Select(m => m.Name));

public async Task<IActionResult> CanDelete(Guid genreId)
    => Json(await _service.CanDeleteGenreAsync(genreId));
private readonly IRentalService _rental;

public TestController(IMovieService service, IRentalService rental)
{
    _service = service;
    _rental = rental;
}

public async Task<IActionResult> History(int customerId)
    => Json(await _rental.GetRentalHistoryAsync(customerId));

public async Task<IActionResult> Last(int customerId, int n = 3)
    => Json(await _rental.GetLastRentalsAsync(customerId, n));

public async Task<IActionResult> MostRented(int top = 3)
    => Json(await _rental.GetMostRentedMoviesAsync(top));

public async Task<IActionResult> NeverRented()
    => Json((await _rental.GetNeverRentedMoviesAsync()).Select(m => m.Name));

public async Task<IActionResult> AvgRentals()
    => Json(await _rental.GetAverageRentalsPerCustomerAsync());
}