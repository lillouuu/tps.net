using AspCoreFirstApp2526.Data;
using AspCoreFirstApp2526.Models;
using AspCoreFirstApp2526.Repositories;

namespace AspCoreFirstApp2526.Services;

public class GenreService : IGenreService
{
    private readonly IGenericRepository<Genre> _genres;
    private readonly IUnitOfWork<ApplicationDbContext> _uow;

    public GenreService(IGenericRepository<Genre> genres, IUnitOfWork<ApplicationDbContext> uow)
    {
        _genres = genres;
        _uow = uow;
    }

    public Task<IReadOnlyList<Genre>> GetAllAsync() => _genres.GetAllAsync();

    public async Task CreateAsync(Genre genre)
    {
        await _genres.AddAsync(genre);
        await _uow.SaveChangesAsync();
    }
}
