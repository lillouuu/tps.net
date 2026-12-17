using Microsoft.EntityFrameworkCore;
using AspCoreFirstApp2526.Data;
using AspCoreFirstApp2526.Models;

namespace AspCoreFirstApp2526.Repositories;

public class MovieRepository : GenericRepository<Movie, ApplicationDbContext>, IMovieRepository
{
    public MovieRepository(ApplicationDbContext context) : base(context) { }

    public async Task<IReadOnlyList<Movie>> GetByGenreAsync(Guid genreId)
        => await _set.AsNoTracking()
                     .Include(m => m.Genre)          // eager loading
                     .Where(m => m.GenreId == genreId)
                     .ToListAsync();

    public async Task<IReadOnlyList<Movie>> GetAvailableAsync()
        => await _set.AsNoTracking()
                     .Include(m => m.Genre)          // eager loading
                     .Where(m => m.IsAvailable)
                     .ToListAsync();
}