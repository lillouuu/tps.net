using Microsoft.AspNetCore.Mvc;
using AspCoreFirstApp2526.Models;
using AspCoreFirstApp2526.ViewModels;
using Microsoft.EntityFrameworkCore;
using AspCoreFirstApp2526.Data;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AspCoreFirstApp2526.Controllers;

[Route("Movie")]
public class MovieController : Controller
{
    private readonly ApplicationDbContext _db;
    public MovieController(ApplicationDbContext db) => _db = db;
[Route("")]
[Route("Index")]
public async Task<IActionResult> Index(string? sortOrder, int page = 1, int pageSize = 5)
{
    // 1. Sanitize the inputs (they come from the URL, so don't trust them)
    if (page < 1) page = 1;
    if (pageSize < 1) pageSize = 5;
    if (pageSize > 50) pageSize = 50;

    // 2. Base query (not executed yet)
    IQueryable<Movie> query = _db.Movies
        .Include(m => m.Genre)
        .AsNoTracking();

    // 3. Sorting
    query = sortOrder switch
    {
        "name"        => query.OrderBy(m => m.Name),
        "name_desc"   => query.OrderByDescending(m => m.Name),
        "genre"       => query.OrderBy(m => m.Genre!.Name),
        "genre_desc"  => query.OrderByDescending(m => m.Genre!.Name),
        "id_desc"     => query.OrderByDescending(m => m.Id),
        _             => query.OrderBy(m => m.Id)
    };

    // 4. Pagination
    int total = await query.CountAsync();
    int totalPages = (int)Math.Ceiling(total / (double)pageSize);
    if (totalPages > 0 && page > totalPages) page = totalPages;

    var movies = await query
        .Skip((page - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync();

    // 5. Data for the view
    ViewData["SortOrder"] = sortOrder;
    ViewData["Page"] = page;
    ViewData["PageSize"] = pageSize;
    ViewData["TotalPages"] = totalPages;

    return View(movies);
}

[HttpGet("Create")]
public async Task<IActionResult> Create()
{
    await PopulateGenres();
    return View();
}

[HttpPost("Create")]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Create([Bind("Name,GenreId")] Movie movie)
{
    if (!ModelState.IsValid)
    {
        await PopulateGenres(movie.GenreId);
        return View(movie);
    }
    _db.Movies.Add(movie);
    await _db.SaveChangesAsync();
    return RedirectToAction(nameof(Index));
}
    
[HttpGet("Edit/{id:int}")]
public async Task<IActionResult> Edit(int id)
{
    var movie = await _db.Movies.FindAsync(id);
    if (movie == null) return NotFound();
    await PopulateGenres(movie.GenreId);
    return View(movie);
}
[HttpPost("Edit/{id:int}")]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Edit(int id, [Bind("Id,Name,GenreId")] Movie movie)
{
    if (id != movie.Id) return BadRequest();

    if (!ModelState.IsValid)
    {
        await PopulateGenres(movie.GenreId);
        return View(movie);
    }

    try
    {
        _db.Update(movie);
        await _db.SaveChangesAsync();
    }
    catch (DbUpdateConcurrencyException)
    {
        if (!await _db.Movies.AnyAsync(m => m.Id == id)) return NotFound();
        throw;
    }
    return RedirectToAction(nameof(Index));
}

[Route("Details/{id:int}")]
public async Task<IActionResult> Details(int id)
{
    var movie = await _db.Movies.AsNoTracking()
                                .FirstOrDefaultAsync(m => m.Id == id);
    if (movie == null) return NotFound();
    return View(movie);
}

[Route("released/{year:int:length(4)}/{month:int:range(1,12)?}")]
public IActionResult ByRelease(int year, int? month)
{
    if (month.HasValue)
        return Content($"Films sortis en {month}/{year}");
    return Content($"Films sortis en {year}");
}
private static readonly List<Customer> _customers = new()
{
    new Customer{Id=1 , Name="Alice"},
    new Customer { Id = 2, Name = "Bob" },
    new Customer { Id = 3, Name = "Sami" },
};
private async Task PopulateGenres(int? selectedId = null)
{
    var genres = await _db.Genres.AsNoTracking().ToListAsync();
    ViewBag.Genres = new SelectList(genres, "Id", "Name", selectedId);
}

[Route("WithCustomers")]
public IActionResult WithCustomers()
    {
        var vm=new MovieCustomerViewModel
        {
            Movie=new Movie{Id=1 , Name="Movie1"},
            Customers=_customers
        };
        return View (vm);
    }
[Route("CustomerDetails/{id:int}")]
public IActionResult CustomerDetails(int id)
{
    var customer = _customers.FirstOrDefault(c => c.Id == id);

    if (customer == null)
        return Content("Client introuvable");

    return Content(customer.Name ?? "");
}
[HttpGet("Delete/{id:int}")]
public async Task<IActionResult> Delete(int id)
{
    var movie = await _db.Movies
        .Include(m => m.Genre)
        .AsNoTracking()
        .FirstOrDefaultAsync(m => m.Id == id);
    if (movie == null) return NotFound();
    return View(movie);
}

[HttpPost("Delete/{id:int}")]
[ValidateAntiForgeryToken]
public async Task<IActionResult> DeleteConfirmed(int id)
{
    var movie = await _db.Movies.FindAsync(id);
    if (movie != null)
    {
        _db.Movies.Remove(movie);
        await _db.SaveChangesAsync();
    }
    return RedirectToAction(nameof(Index));
}

}