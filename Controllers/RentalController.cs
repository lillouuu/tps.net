using Microsoft.AspNetCore.Mvc;
using AspCoreFirstApp2526.Data;
using AspCoreFirstApp2526.Models;

namespace AspCoreFirstApp2526.Controllers;

public class RentalController : Controller
{
    private readonly ApplicationDbContext _catalog;
    private readonly RentalDbContext _rentals;

    public RentalController(ApplicationDbContext catalog, RentalDbContext rentals)
    {
        _catalog = catalog;
        _rentals = rentals;
    }

    // DEMO ONLY: a GET that changes data is bad practice, it's here to make testing easy
    [Route("Rental/Rent/{movieId:int}/{customerId:int}")]
    public async Task<IActionResult> Rent(int movieId, int customerId)
    {
        var movie = await _catalog.Movies.FindAsync(movieId);
        if (movie == null || !movie.IsAvailable)
            return Content("Film introuvable ou déjà loué");

        _rentals.Rentals.Add(new Rental { MovieId = movieId, CustomerId = customerId });
        await _rentals.SaveChangesAsync();      // written to rental.db

        // throw new Exception("crash");        // <- experiment below

        movie.IsAvailable = false;
        await _catalog.SaveChangesAsync();      // written to cinema.db

        return Content("Location enregistrée");
    }
}