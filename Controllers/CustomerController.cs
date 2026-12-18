using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AspCoreFirstApp2526.Models;
using AspCoreFirstApp2526.Services;

namespace AspCoreFirstApp2526.Controllers;

[Authorize(Roles = "Admin")]
public class CustomerController : Controller
{
    private readonly ICustomerService _customers;
    public CustomerController(ICustomerService customers) => _customers = customers;

    // Approach 1: Include (loads full entities)
    public async Task<IActionResult> Index()
        => View(await _customers.GetListAsync());

    // Approach 2: Select into a ViewModel (loads only the useful columns)
    public async Task<IActionResult> IndexLight()
        => View("Index", await _customers.GetListLightAsync());

    public async Task<IActionResult> Create()
    {
        await LoadMemberships();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Customer c)
    {
        if (!ModelState.IsValid)
        {
            await LoadMemberships();
            ViewBag.Errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();
            return View(c);
        }
        await _customers.CreateAsync(c);
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadMemberships()
        => ViewBag.Memberships = await _customers.GetMembershipOptionsAsync();
}
