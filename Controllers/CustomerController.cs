using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AspCoreFirstApp2526.Data;
using AspCoreFirstApp2526.Models;
using AspCoreFirstApp2526.ViewModels;

namespace AspCoreFirstApp2526.Controllers;

public class CustomerController : Controller
{
    private readonly RentalDbContext _db;
    public CustomerController(RentalDbContext db) => _db = db;

    // Approach 1: Include (loads full entities)
    public async Task<IActionResult> Index()
    {
        var query = _db.Customers
            .AsNoTracking()
            .Include(c => c.MembershipType)
            .OrderBy(c => c.Name);

        Console.WriteLine(query.ToQueryString());

        var customers = await query.ToListAsync();
        var model = customers.Select(c => new CustomerListItemViewModel
        {
            Name = c.Name,
            Email = c.Email,
            MembershipName = c.MembershipType?.Name ?? "",
            DiscountPercent = c.MembershipType?.DiscountPercent ?? 0
        }).ToList();
        return View(model);
    }

    // Approach 2: Select into a ViewModel (loads only the useful columns)
    public async Task<IActionResult> IndexLight()
    {
        var query = _db.Customers
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new CustomerListItemViewModel
            {
                Name = c.Name,
                Email = c.Email,
                MembershipName = c.MembershipType!.Name,
                DiscountPercent = c.MembershipType!.DiscountPercent
            });

        Console.WriteLine(query.ToQueryString());

        return View("Index", await query.ToListAsync());
    }
    public IActionResult Create()
{
    LoadMemberships();
    return View();
}

[HttpPost]
[ValidateAntiForgeryToken]
public IActionResult Create(Customer c)
{
    if (!ModelState.IsValid)
    {
        LoadMemberships();
        ViewBag.Errors = ModelState.Values
            .SelectMany(v => v.Errors)
            .Select(e => e.ErrorMessage)
            .ToList();
        return View(c);
    }
    _db.Customers.Add(c);
    _db.SaveChanges();
    return RedirectToAction(nameof(Index));
}

private void LoadMemberships()
{
    ViewBag.Memberships = _db.MembershipTypes
        .AsNoTracking()
        .Select(m => new SelectListItem { Text = m.Name, Value = m.Id.ToString() })
        .ToList();
}
}