using Microsoft.AspNetCore.Mvc;
using AspCoreFirstApp2526.Data;
using AspCoreFirstApp2526.Models;

namespace AspCoreFirstApp2526.Controllers;

public class ReviewController : Controller
{
    private readonly ReviewService _reviews;
    public ReviewController(ReviewService reviews) => _reviews = reviews;

    // DEMO ONLY: a GET that writes data, just to test easily
    [Route("Review/Add/{movieId:int}")]
    public async Task<IActionResult> Add(int movieId, int rating, string? comment, string? tags)
    {
        var review = new Review
        {
            MovieId = movieId,
            Rating = rating,
            Comment = comment,
            Tags = (tags ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries).ToList()
        };
        await _reviews.AddAsync(review);
        return Content("Avis ajouté");
    }

    [Route("Review/Movie/{movieId:int}")]
    public async Task<IActionResult> ForMovie(int movieId)
        => Json(await _reviews.GetByMovieAsync(movieId));
}