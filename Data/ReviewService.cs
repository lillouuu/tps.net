using MongoDB.Driver;
using AspCoreFirstApp2526.Models;

namespace AspCoreFirstApp2526.Data;

public class ReviewService
{
    private readonly IMongoCollection<Review> _reviews;

    public ReviewService(IConfiguration config)
    {
        var client = new MongoClient(config["MongoDb:ConnectionString"]);
        var db = client.GetDatabase(config["MongoDb:DatabaseName"]);
        _reviews = db.GetCollection<Review>("reviews");
    }

    // All reviews of a movie, newest first
    public Task<List<Review>> GetByMovieAsync(int movieId)
        => _reviews.Find(r => r.MovieId == movieId)
                   .SortByDescending(r => r.CreatedAt)
                   .ToListAsync();

    // Insert a review
    public Task AddAsync(Review review) => _reviews.InsertOneAsync(review);

    // Average rating, computed by MongoDB itself
    public async Task<double> GetAverageRatingAsync(int movieId)
    {
        var result = await _reviews.Aggregate()
            .Match(r => r.MovieId == movieId)
            .Group(r => r.MovieId, g => new { Avg = g.Average(x => x.Rating) })
            .FirstOrDefaultAsync();

        return result?.Avg ?? 0;
    }
}