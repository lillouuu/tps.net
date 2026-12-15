using Microsoft.AspNetCore.Mvc;
using AspCoreFirstApp2526.Models;
using AspCoreFirstApp2526.ViewModels;

namespace AspCoreFirstApp2526.Controllers;

[Route("Movie")]
public class MovieController : Controller
{
    private static readonly List<Movie> _movies = new()
{
    new Movie { Id = 1, Name = "Inception" },
    new Movie { Id = 2, Name = "The Matrix" },
    new Movie { Id = 3, Name = "Interstellar" },
    new Movie { Id = 4, Name = "Blade Runner 2049" },
};
    [Route("")]
    [Route("Index")]
    public IActionResult Index()
    {
        return View(_movies);
    }

    [Route("Edit/{id}")]
    public IActionResult Edit(int id)
{
    return Content("Test Id" + id);
}
[Route("Details/{id:int}")]
public IActionResult Details(int id)
{
    var movie = _movies.FirstOrDefault(m => m.Id == id);
    if (movie == null)
        return NotFound();
    return View(movie);
}

[Route("released/{year:int:length(4)}/{month:int:range(1,12)?}")]
public IActionResult ByRelease(int year, int? month)
{
    if (month.HasValue)
        return Content($"Films sortis en {month}/{year}");
    return Content($"Films sortis en {year}");
}
private static readonly List<Customer> _customers = new()
{
    new Customer{Id=1 , Name="Alice"},
    new Customer { Id = 2, Name = "Bob" },
    new Customer { Id = 3, Name = "Sami" },
};


[Route("WithCustomers")]
public IActionResult WithCustomers()
    {
        var vm=new MovieCustomerViewModel
        {
            Movie=new Movie{Id=1 , Name="Movie1"},
            Customers=_customers
        };
        return View (vm);
    }
[Route("CustomerDetails/{id:int}")]
public IActionResult CustomerDetails(int id)
{
    var customer = _customers.FirstOrDefault(c => c.Id == id);

    if (customer == null)
        return Content("Client introuvable");

    return Content(customer.Name ?? "");
}

}