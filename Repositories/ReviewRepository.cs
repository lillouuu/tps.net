using MongoDB.Driver;
using AspCoreFirstApp2526.Models;

namespace AspCoreFirstApp2526.Repositories;

public class ReviewRepository : IReviewRepository
{
    private readonly IMongoCollection<Review> _reviews;

    public ReviewRepository(IConfiguration config)
    {
        var client = new MongoClient(config["MongoDb:ConnectionString"]);
        var db = client.GetDatabase(config["MongoDb:DatabaseName"]);
        _reviews = db.GetCollection<Review>("reviews");
    }

    public Task<List<Review>> GetByMovieAsync(int movieId)
        => _reviews.Find(r => r.MovieId == movieId)
                   .SortByDescending(r => r.CreatedAt)
                   .ToListAsync();

    public Task AddAsync(Review review) => _reviews.InsertOneAsync(review);

    public async Task<double> GetAverageRatingAsync(int movieId)
    {
        var result = await _reviews.Aggregate()
            .Match(r => r.MovieId == movieId)
            .Group(r => r.MovieId, g => new { Avg = g.Average(x => x.Rating) })
            .FirstOrDefaultAsync();

        return result?.Avg ?? 0;
    }
}