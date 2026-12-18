using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AspCoreFirstApp2526.Models;
using AspCoreFirstApp2526.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using AspCoreFirstApp2526.Services;
using AspCoreFirstApp2526.ViewModels;
using AspCoreFirstApp2526.Repositories;

namespace AspCoreFirstApp2526.Controllers;

[Route("Movie")]
public class MovieController : Controller
{
private readonly IMovieService _movies;
private readonly IGenreService _genres;
private readonly IReviewRepository _reviews;

public MovieController(IMovieService movies, IGenreService genres, IReviewRepository reviews)
{
    _movies = movies;
    _genres = genres;
    _reviews = reviews;
}
[AllowAnonymous]
[Route("")]
[Route("Index")]
public async Task<IActionResult> Index(string? sortOrder, int page = 1, int pageSize = 5)
{
    var result = await _movies.GetPagedAsync(sortOrder, page, pageSize);

    // Data for the view
    ViewData["SortOrder"] = sortOrder;
    ViewData["Page"] = result.Page;
    ViewData["PageSize"] = result.PageSize;
    ViewData["TotalPages"] = result.TotalPages;

    return View(result.Items);
}

[Authorize(Roles = "Admin")]
[HttpGet("Create")]
public async Task<IActionResult> Create()
{
    await PopulateGenres();
    return View();
}

[Authorize(Roles = "Admin")]
[HttpPost("Create")]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Create([Bind("Name,GenreId")] Movie movie)
{
    if (movie.GenreId == Guid.Empty)
        ModelState.AddModelError(nameof(Movie.GenreId), "Veuillez choisir un genre.");

    if (!ModelState.IsValid)
    {
        await PopulateGenres(movie.GenreId);
        return View(movie);
    }

    await _movies.CreateAsync(movie);
    return RedirectToAction(nameof(Index));
}
    
[Authorize(Roles = "Admin")]
[HttpGet("Edit/{id:int}")]
public async Task<IActionResult> Edit(int id)
{
    var movie = await _movies.GetWithGenreAsync(id);
    if (movie == null) return NotFound();
    await PopulateGenres(movie.GenreId);
    return View(movie);
}
[Authorize(Roles = "Admin")]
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

    if (!await _movies.UpdateAsync(id, movie.Name, movie.GenreId)) return NotFound();

    return RedirectToAction(nameof(Index));
}


[AllowAnonymous]
[Route("Details/{id:int}")]
public async Task<IActionResult> Details(int id)
{
    var movie = await _movies.GetWithGenreAsync(id);
    if (movie == null) return NotFound();

    var vm = new MovieDetailsViewModel
    {
        Movie = movie,
        Reviews = await _reviews.GetByMovieAsync(id),
        AverageRating = await _reviews.GetAverageRatingAsync(id)
    };
    return View(vm);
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
private async Task PopulateGenres(Guid? selectedId = null)
{
    var genres = await _genres.GetAllAsync();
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
[Authorize(Roles = "Admin")]
[HttpGet("Delete/{id:int}")]
public async Task<IActionResult> Delete(int id)
{
    var movie = await _movies.GetWithGenreAsync(id);
    if (movie == null) return NotFound();
    return View(movie);
}

[Authorize(Roles = "Admin")]
[HttpPost("Delete/{id:int}")]
[ValidateAntiForgeryToken]
public async Task<IActionResult> DeleteConfirmed(int id)
{
    await _movies.DeleteAsync(id);
    return RedirectToAction(nameof(Index));
}
[HttpPost("AddReview/{id:int}")]
[ValidateAntiForgeryToken]
public async Task<IActionResult> AddReview(int id, int rating, string? comment, string? tags)
{
    // Mongo has no foreign keys, so we check the movie exists ourselves (in SQL)
    if (!await _movies.ExistsAsync(id))
        return NotFound();

    if (rating < 1 || rating > 5)
    {
        TempData["Error"] = "La note doit être comprise entre 1 et 5.";
        return RedirectToAction(nameof(Details), new { id });
    }

    if (comment != null && comment.Length > 500)
    {
        TempData["Error"] = "Le commentaire ne doit pas dépasser 500 caractères.";
        return RedirectToAction(nameof(Details), new { id });
    }

    var review = new Review
    {
        MovieId = id,
        Rating = rating,
        Comment = string.IsNullOrWhiteSpace(comment) ? null : comment.Trim(),
        Tags = (tags ?? "")
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Distinct()
            .ToList()
    };
    await _reviews.AddAsync(review);

    TempData["Success"] = "Merci pour votre avis !";
    return RedirectToAction(nameof(Details), new { id });
}

}