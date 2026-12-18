using AspCoreFirstApp2526.Models;

namespace AspCoreFirstApp2526.Services;

public interface IGenreService
{
    Task<IReadOnlyList<Genre>> GetAllAsync();
    Task CreateAsync(Genre genre);
}
