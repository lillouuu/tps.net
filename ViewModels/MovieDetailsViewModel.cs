using AspCoreFirstApp2526.Models;

namespace AspCoreFirstApp2526.ViewModels;

public class MovieDetailsViewModel
{
    public Movie Movie { get; set; } = null!;
    public List<Review> Reviews { get; set; } = new();
    public double AverageRating { get; set; }
}