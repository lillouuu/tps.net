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

    public Task<List<Review>> GetByMovieAsync(int movieId)
        => _reviews.Find(r => r.MovieId == movieId).ToListAsync();

    public Task AddAsync(Review review) => _reviews.InsertOneAsync(review);
}