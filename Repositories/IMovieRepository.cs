using AspCoreFirstApp2526.Models;

namespace AspCoreFirstApp2526.Repositories;

public interface IMovieRepository : IGenericRepository<Movie>
{
    Task<IReadOnlyList<Movie>> GetByGenreAsync(Guid genreId);
    Task<IReadOnlyList<Movie>> GetAvailableAsync();
}