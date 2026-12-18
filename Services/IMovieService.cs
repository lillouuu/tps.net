using AspCoreFirstApp2526.Models;
using AspCoreFirstApp2526.ViewModels;

namespace AspCoreFirstApp2526.Services;

public interface IMovieService
{
    Task<IReadOnlyList<Movie>> GetByGenreNameAsync(string genreName);                 // 1
    Task<IReadOnlyList<Movie>> GetAllOrderedAsync();                                  // 2
    Task<IReadOnlyList<Movie>> GetByGenreIdAsync(Guid genreId);                       // 3
    Task<PagedResult<Movie>> GetAvailableByGenrePagedAsync(                           // 4
        Guid genreId, string? sortOrder, int page, int pageSize);
Task<List<MovieListItemVm>> GetMovieListAsync();                                          // 5
Task<List<GenreCountVm>> GetMovieCountByGenreAsync();                                     // 6
Task<IReadOnlyList<Movie>> SearchAsync(string? keyword, Guid? genreId, bool onlyAvailable); // 7
Task<bool> CanDeleteGenreAsync(Guid genreId);                                             // 8

    // Used by MovieController (CRUD + listing)
    Task<PagedResult<Movie>> GetPagedAsync(string? sortOrder, int page, int pageSize);
    Task<Movie?> GetWithGenreAsync(int id);
    Task<bool> ExistsAsync(int id);
    Task CreateAsync(Movie movie);
    Task<bool> UpdateAsync(int id, string name, Guid genreId);
    Task DeleteAsync(int id);
}
