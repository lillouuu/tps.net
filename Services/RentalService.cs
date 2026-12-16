using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AspCoreFirstApp2526.Data;
using AspCoreFirstApp2526.Models;

namespace AspCoreFirstApp2526.Services;

public record RentalResult(bool Success, string? Error = null);

public class RentalService
{
    private readonly ApplicationDbContext _catalog;
    private readonly RentalDbContext _rentals;
    private readonly ILogger<RentalService> _logger;

    public RentalService(ApplicationDbContext catalog, RentalDbContext rentals,
                         ILogger<RentalService> logger)
    {
        _catalog = catalog;
        _rentals = rentals;
        _logger = logger;
    }

    public async Task<List<SelectListItem>> GetCustomerOptionsAsync()
        => await _rentals.Customers
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new SelectListItem { Text = c.Name, Value = c.Id.ToString() })
            .ToListAsync();

    public async Task<RentalResult> RentAsync(int movieId, int customerId)
    {
        // 1. Checks (nothing is written yet)
        if (!await _rentals.Customers.AnyAsync(c => c.Id == customerId))
            return new(false, "Client introuvable.");

        var movie = await _catalog.Movies.FindAsync(movieId);
        if (movie == null) return new(false, "Film introuvable.");
        if (!movie.IsAvailable) return new(false, "Ce film est déjà loué.");

        // 2. Reserve the movie in the catalogue (optimistic concurrency)
        movie.IsAvailable = false;
        try
        {
            await _catalog.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return new(false, "Ce film vient d'être loué par quelqu'un d'autre.");
        }

        // 3. Record the rental in the other database; compensate on failure
        try
        {
            _rentals.Rentals.Add(new Rental
            {
                MovieId = movieId,
                CustomerId = customerId,
                RentedAt = DateTime.UtcNow
            });
            await _rentals.SaveChangesAsync();
            return new(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Rental insert failed for movie {MovieId}", movieId);
            try
            {
                movie.IsAvailable = true;                 // compensation
                await _catalog.SaveChangesAsync();
            }
            catch (Exception ex2)
            {
                _logger.LogCritical(ex2, "COMPENSATION FAILED: movie {MovieId} is stuck unavailable", movieId);
            }
            return new(false, "Erreur lors de l'enregistrement de la location. Réessayez.");
        }
    }
}