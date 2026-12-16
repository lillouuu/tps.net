using Microsoft.AspNetCore.Mvc.Rendering;
using AspCoreFirstApp2526.Models;

namespace AspCoreFirstApp2526.ViewModels;

public class MovieDetailsViewModel
{
    public Movie Movie { get; set; } = null!;
    public List<SelectListItem> Customers { get; set; } = new();
    public List<Review> Reviews { get; set; } = new();
    public double AverageRating { get; set; }
}