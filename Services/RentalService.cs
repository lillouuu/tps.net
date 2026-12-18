using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AspCoreFirstApp2526.Data;
using AspCoreFirstApp2526.Models;
using AspCoreFirstApp2526.Repositories;
using AspCoreFirstApp2526.ViewModels;

namespace AspCoreFirstApp2526.Services;

public class RentalService : IRentalService
{
    private readonly IGenericRepository<Rental> _rentals;          // rental database
    private readonly IGenericRepository<Customer> _customers;      // rental database
    private readonly IMovieRepository _movies;                     // catalogue database
    private readonly IUnitOfWork<ApplicationDbContext> _catalogUow;
    private readonly IUnitOfWork<RentalDbContext> _rentalUow;
    private readonly ILogger<RentalService> _logger;

    public RentalService(
        IGenericRepository<Rental> rentals,
        IGenericRepository<Customer> customers,
        IMovieRepository movies,
        IUnitOfWork<ApplicationDbContext> catalogUow,
        IUnitOfWork<RentalDbContext> rentalUow,
        ILogger<RentalService> logger)
    {
        _rentals = rentals;
        _customers = customers;
        _movies = movies;
        _catalogUow = catalogUow;
        _rentalUow = rentalUow;
        _logger = logger;
    }

    public async Task<List<SelectListItem>> GetCustomerOptionsAsync()
        => await _customers.Query()
            .OrderBy(c => c.Name)
            .Select(c => new SelectListItem { Text = c.Name, Value = c.Id.ToString() })
            .ToListAsync();

    public async Task<RentalResult> RentAsync(int movieId, int customerId)
    {
        if (!await _customers.Query().AnyAsync(c => c.Id == customerId))
            return new(false, "Client introuvable.");

        var movie = await _movies.GetByIdAsync(movieId);   // tracked entity
        if (movie == null) return new(false, "Film introuvable.");
        if (!movie.IsAvailable) return new(false, "Ce film est déjà loué.");

        // 1. Reserve in the catalogue (optimistic concurrency)
        movie.IsAvailable = false;
        try
        {
            await _catalogUow.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return new(false, "Ce film vient d'être loué par quelqu'un d'autre.");
        }

        // 2. Record the rental; compensate if it fails
        try
        {
            await _rentals.AddAsync(new Rental
            {
                MovieId = movieId,
                CustomerId = customerId,
                RentedAt = DateTime.UtcNow
            });
            await _rentalUow.SaveChangesAsync();
            return new(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Rental insert failed for movie {MovieId}", movieId);
            try
            {
                movie.IsAvailable = true;                      // compensation
                await _catalogUow.SaveChangesAsync();
            }
            catch (Exception ex2)
            {
                _logger.LogCritical(ex2, "COMPENSATION FAILED for movie {MovieId}", movieId);
            }
            return new(false, "Erreur lors de l'enregistrement de la location. Réessayez.");
        }
    }

    // I.6: history across two contexts (Q4)
    public async Task<List<RentalHistoryItemVm>> GetRentalHistoryAsync(int customerId)
    {
        // Query 1: rentals of the customer (rental database)
        var rentals = await _rentals.Query()
            .Where(r => r.CustomerId == customerId)
            .OrderByDescending(r => r.RentedAt)
            .ToListAsync();

        // Query 2: ONE query for all the needed titles (catalogue database)
        var movieIds = rentals.Select(r => r.MovieId).Distinct().ToList();
        var titles = await _movies.Query()
            .Where(m => movieIds.Contains(m.Id))
            .ToDictionaryAsync(m => m.Id, m => m.Name);

        // Combine in memory
        return rentals.Select(r => new RentalHistoryItemVm
        {
            RentalId = r.Id,
            MovieTitle = titles.GetValueOrDefault(r.MovieId, "(film supprimé)"),
            RentedAt = r.RentedAt
        }).ToList();
    }

    // Q11: a customer can only read their OWN rentals (ownership check in the query itself)
    public async Task<RentalDetailsVm?> GetRentalDetailsAsync(int rentalId, int customerId)
    {
        var rental = await _rentals.Query()
            .Include(r => r.Customer)
            .Where(r => r.Id == rentalId && r.CustomerId == customerId)
            .FirstOrDefaultAsync();
        if (rental == null) return null;      // not found OR not yours: same answer

        var movie = await _movies.Query().FirstOrDefaultAsync(m => m.Id == rental.MovieId);
        return new RentalDetailsVm
        {
            RentalId = rental.Id,
            MovieTitle = movie?.Name ?? "(film supprimé)",
            CustomerName = rental.Customer?.Name ?? "",
            RentedAt = rental.RentedAt
        };
    }

    // 9. The n last rentals of a customer
    public async Task<List<Rental>> GetLastRentalsAsync(int customerId, int n)
        => await _rentals.Query()
            .Where(r => r.CustomerId == customerId)
            .OrderByDescending(r => r.RentedAt)
            .Take(n)
            .ToListAsync();

    // 10. Most rented movies with title and count (two contexts)
    public async Task<List<MostRentedVm>> GetMostRentedMoviesAsync(int top)
    {
        var grouped = await _rentals.Query()
            .GroupBy(r => r.MovieId)
            .Select(g => new { MovieId = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .ThenBy(x => x.MovieId)
            .Take(top)
            .ToListAsync();

        var ids = grouped.Select(x => x.MovieId).ToList();
        var titles = await _movies.Query()
            .Where(m => ids.Contains(m.Id))
            .ToDictionaryAsync(m => m.Id, m => m.Name);

        return grouped.Select(x => new MostRentedVm
        {
            Title = titles.GetValueOrDefault(x.MovieId, "(film supprimé)"),
            Count = x.Count
        }).ToList();
    }

    // 11. Catalogue movies never rented (two contexts)
    public async Task<List<Movie>> GetNeverRentedMoviesAsync()
    {
        var rentedIds = await _rentals.Query()
            .Select(r => r.MovieId)
            .Distinct()
            .ToListAsync();

        return await _movies.Query()
            .Include(m => m.Genre)
            .Where(m => !rentedIds.Contains(m.Id))
            .OrderBy(m => m.Name)
            .ToListAsync();
    }

    // 12. Average number of rentals per customer (customers with 0 rentals count)
    public async Task<double> GetAverageRentalsPerCustomerAsync()
    {
        if (!await _customers.Query().AnyAsync()) return 0;

        return await _customers.Query()
            .Select(c => c.Rentals.Count)
            .AverageAsync();
    }
    
}