using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using AspCoreFirstApp2526.Models;
using AspCoreFirstApp2526.Services;

namespace AspCoreFirstApp2526.Controllers;

[Authorize]
public class RentalController : Controller
{
    private readonly IRentalService _rentals;
    private readonly ICustomerService _customers;
    private readonly UserManager<ApplicationUser> _userManager;

    public RentalController(IRentalService rentals, ICustomerService customers,
        UserManager<ApplicationUser> userManager)
    {
        _rentals = rentals;
        _customers = customers;
        _userManager = userManager;
    }

    // POST /Rental/Louer/{movieId}
    [HttpPost("Rental/Louer/{movieId:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Louer(int movieId)
    {
        var user = await _userManager.FindByIdAsync(_userManager.GetUserId(User)!);
        if (user == null) return Challenge();

        int customerId = await EnsureCustomerAsync(user);   // lazy creation if missing (Q8)

        var result = await _rentals.RentAsync(movieId, customerId);
        if (!result.Success)
        {
            TempData["Error"] = result.Error;
            return RedirectToAction("Details", "Movie", new { id = movieId });
        }

        TempData["Success"] = "Location enregistrée.";
        return RedirectToAction(nameof(MesLocations));
    }

    // GET /Rental/MesLocations
    [HttpGet("Rental/MesLocations")]
    public async Task<IActionResult> MesLocations()
    {
        var user = await _userManager.FindByIdAsync(_userManager.GetUserId(User)!);
        if (user?.CustomerId == null)
            return View(new List<ViewModels.RentalHistoryItemVm>());

        return View(await _rentals.GetRentalHistoryAsync(user.CustomerId.Value));
    }

    // GET /Rental/Details/{id}
    [HttpGet("Rental/Details/{id:int}")]
    public async Task<IActionResult> Details(int id)
    {
        var user = await _userManager.FindByIdAsync(_userManager.GetUserId(User)!);
        if (user?.CustomerId == null) return NotFound();

        var vm = await _rentals.GetRentalDetailsAsync(id, user.CustomerId.Value);
        if (vm == null) return NotFound();
        return View(vm);
    }

    // Safety net: a user without CustomerId (e.g. the admin account, or a registration
    // whose customer creation failed) gets a Customer created on first rental.
    private async Task<int> EnsureCustomerAsync(ApplicationUser user)
    {
        if (user.CustomerId.HasValue) return user.CustomerId.Value;

        var customer = await _customers.CreateForUserAsync(user.Email ?? user.UserName ?? "client", user.Email);
        user.CustomerId = customer.Id;
        await _userManager.UpdateAsync(user);
        return customer.Id;
    }
}
