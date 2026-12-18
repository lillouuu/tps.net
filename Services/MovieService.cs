using Microsoft.EntityFrameworkCore;
using AspCoreFirstApp2526.Data;
using AspCoreFirstApp2526.Models;
using AspCoreFirstApp2526.Repositories;
using AspCoreFirstApp2526.ViewModels;

namespace AspCoreFirstApp2526.Services;

public class MovieService : IMovieService
{
    private readonly IMovieRepository _movies;
    private readonly IGenericRepository<Genre> _genres;
    private readonly IUnitOfWork<ApplicationDbContext> _uow;

    public MovieService(IMovieRepository movies, IGenericRepository<Genre> genres,
        IUnitOfWork<ApplicationDbContext> uow)
    {
        _movies = movies;
        _genres = genres;
        _uow = uow;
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

    // ---- Listing and CRUD used by MovieController ----

    public async Task<PagedResult<Movie>> GetPagedAsync(string? sortOrder, int page, int pageSize)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 5;
        if (pageSize > 50) pageSize = 50;

        IQueryable<Movie> query = _movies.Query().Include(m => m.Genre);

        query = sortOrder switch
        {
            "name"       => query.OrderBy(m => m.Name),
            "name_desc"  => query.OrderByDescending(m => m.Name),
            "genre"      => query.OrderBy(m => m.Genre!.Name),
            "genre_desc" => query.OrderByDescending(m => m.Genre!.Name),
            "id_desc"    => query.OrderByDescending(m => m.Id),
            _            => query.OrderBy(m => m.Id)
        };

        int total = await query.CountAsync();
        int totalPages = (int)Math.Ceiling(total / (double)pageSize);
        if (totalPages > 0 && page > totalPages) page = totalPages;

        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return new PagedResult<Movie> { Items = items, Total = total, Page = page, PageSize = pageSize };
    }

    public async Task<Movie?> GetWithGenreAsync(int id)
        => await _movies.Query().Include(m => m.Genre).FirstOrDefaultAsync(m => m.Id == id);

    public async Task<bool> ExistsAsync(int id)
        => await _movies.Query().AnyAsync(m => m.Id == id);

    public async Task CreateAsync(Movie movie)
    {
        movie.IsAvailable = true;
        await _movies.AddAsync(movie);
        await _uow.SaveChangesAsync();
    }

    public async Task<bool> UpdateAsync(int id, string name, Guid genreId)
    {
        var existing = await _movies.GetByIdAsync(id);   // tracked
        if (existing == null) return false;
        existing.Name = name;
        existing.GenreId = genreId;
        await _uow.SaveChangesAsync();
        return true;
    }

    public async Task DeleteAsync(int id)
    {
        var movie = await _movies.GetByIdAsync(id);
        if (movie == null) return;
        _movies.Remove(movie);
        await _uow.SaveChangesAsync();
    }
}
