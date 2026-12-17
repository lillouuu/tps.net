using Microsoft.AspNetCore.Mvc;
using AspCoreFirstApp2526.Models;
using AspCoreFirstApp2526.Repositories;

namespace AspCoreFirstApp2526.Controllers;

public class TestController : Controller
{
    private readonly IGenericRepository<Movie> _movies;
    public TestController(IGenericRepository<Movie> movies) => _movies = movies;

    public async Task<IActionResult> Index()
        => Content($"Movies: {(await _movies.GetAllAsync()).Count}");
}