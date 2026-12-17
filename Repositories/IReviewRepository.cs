using AspCoreFirstApp2526.Models;

namespace AspCoreFirstApp2526.Repositories;

public interface IReviewRepository
{
    Task<List<Review>> GetByMovieAsync(int movieId);
    Task AddAsync(Review review);
    Task<double> GetAverageRatingAsync(int movieId);
}
