using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AspCoreFirstApp2526.Models;
using AspCoreFirstApp2526.Services;

namespace AspCoreFirstApp2526.Controllers;

[Authorize(Roles = "Admin")]
public class GenreController : Controller
{
    private readonly IGenreService _genres;
    public GenreController(IGenreService genres) => _genres = genres;

    public async Task<IActionResult> Index()
        => View(await _genres.GetAllAsync());

    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name")] Genre genre)
    {
        if (!ModelState.IsValid) return View(genre);
        await _genres.CreateAsync(genre);
        return RedirectToAction(nameof(Index));
    }
}
