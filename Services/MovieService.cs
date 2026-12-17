using Microsoft.EntityFrameworkCore;
using AspCoreFirstApp2526.Models;
using AspCoreFirstApp2526.Repositories;
using AspCoreFirstApp2526.ViewModels;

namespace AspCoreFirstApp2526.Services;

public class MovieService : IMovieService
{
   private readonly IMovieRepository _movies;
private readonly IGenericRepository<Genre> _genres;

public MovieService(IMovieRepository movies, IGenericRepository<Genre> genres)
{
    _movies = movies;
    _genres = genres;
}
    // 1. Films of a genre chosen by the user (by genre name)
    public async Task<IReadOnlyList<Movie>> GetByGenreNameAsync(string genreName)
        => await _movies.Query()
            .Include(m => m.Genre)
            .Where(m => m.Genre!.Name == genreName)
            .ToListAsync();

    // 2. All films by name ascending, then by genre
    public async Task<IReadOnlyList<Movie>> GetAllOrderedAsync()
        => await _movies.Query()
            .Include(m => m.Genre)
            .OrderBy(m => m.Name)
            .ThenBy(m => m.Genre!.Name)
            .ToListAsync();

    // 3. Films by GenreId
    public Task<IReadOnlyList<Movie>> GetByGenreIdAsync(Guid genreId)
        => _movies.GetByGenreAsync(genreId);

    // 4. Available films of a genre, with sorting and pagination
    public async Task<PagedResult<Movie>> GetAvailableByGenrePagedAsync(
        Guid genreId, string? sortOrder, int page, int pageSize)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 5;

        IQueryable<Movie> query = _movies.Query()
            .Include(m => m.Genre)
            .Where(m => m.IsAvailable && m.GenreId == genreId);

        query = sortOrder switch
        {
            "name_desc" => query.OrderByDescending(m => m.Name),
            _           => query.OrderBy(m => m.Name)
        };

        int total = await query.CountAsync();

        IQueryable<Movie> paged = query.Skip((page - 1) * pageSize).Take(pageSize);
        Console.WriteLine("--- SQL (query 4) ---");
        Console.WriteLine(paged.ToQueryString());

        var items = await paged.ToListAsync();
        return new PagedResult<Movie> { Items = items, Total = total, Page = page, PageSize = pageSize };
    }

    // 4 (BAD version): ToList() placed too early
    public async Task<PagedResult<Movie>> GetAvailableByGenrePagedEarlyToListAsync(
        Guid genreId, string? sortOrder, int page, int pageSize)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 5;

        var all = await _movies.Query().Include(m => m.Genre).ToListAsync();   // executes NOW

        var filtered = all
            .Where(m => m.IsAvailable && m.GenreId == genreId)
            .OrderBy(m => m.Name)
            .ToList();

        var items = filtered.Skip((page - 1) * pageSize).Take(pageSize).ToList();
        return new PagedResult<Movie> { Items = items, Total = filtered.Count, Page = page, 
        PageSize = pageSize };
    }
    // 5. Projection: a list of view models, without exposing the Movie entity
public async Task<List<MovieListItemVm>> GetMovieListAsync()
    => await _movies.Query()
        .Select(m => new MovieListItemVm
        {
            Name = m.Name,
            GenreName = m.Genre!.Name,
            IsAvailable = m.IsAvailable
        })
        .ToListAsync();

// 6. Number of films per genre, most films first, including genres with no film
public async Task<List<GenreCountVm>> GetMovieCountByGenreAsync()
{
    var counts = await _movies.Query()
        .GroupBy(m => m.GenreId)
        .Select(g => new { GenreId = g.Key, Count = g.Count() })
        .ToListAsync();

    var genres = await _genres.Query().ToListAsync();

    return genres
        .GroupJoin(counts,
                   g => g.Id,
                   c => c.GenreId,
                   (g, cs) => new GenreCountVm
                   {
                       GenreName = g.Name,
                       Count = cs.Select(c => c.Count).FirstOrDefault()
                   })
        .OrderByDescending(x => x.Count)
        .ThenBy(x => x.GenreName)
        .ToList();
}

// 7. Optional filters chained dynamically, case-insensitive
public async Task<IReadOnlyList<Movie>> SearchAsync(string? keyword, Guid? genreId, bool onlyAvailable)
{
    IQueryable<Movie> query = _movies.Query().Include(m => m.Genre);

    if (!string.IsNullOrWhiteSpace(keyword))
    {
        var k = keyword.Trim().ToLower();
        query = query.Where(m => m.Name.ToLower().Contains(k));
    }

    if (genreId.HasValue)
        query = query.Where(m => m.GenreId == genreId.Value);

    if (onlyAvailable)
        query = query.Where(m => m.IsAvailable);

    return await query.OrderBy(m => m.Name).ToListAsync();
}

// 8. True only if the genre contains no film
public async Task<bool> CanDeleteGenreAsync(Guid genreId)
    => !await _movies.Query().AnyAsync(m => m.GenreId == genreId);
    // Equivalent with All: await _movies.Query().AllAsync(m => m.GenreId != genreId)
}