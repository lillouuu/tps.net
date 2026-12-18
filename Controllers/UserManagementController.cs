using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AspCoreFirstApp2526.Models;
using AspCoreFirstApp2526.ViewModels;

namespace AspCoreFirstApp2526.Controllers;

[Authorize(Roles = "Admin")]
public class UserManagementController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    public UserManagementController(UserManager<ApplicationUser> userManager) => _userManager = userManager;

    // GET /UserManagement
    public async Task<IActionResult> Index()
    {
        var users = await _userManager.Users
            .AsNoTracking()
            .OrderBy(u => u.Email)
            .Select(u => new UserListItemVm { Email = u.Email ?? "", City = u.City ?? "" })
            .ToListAsync();
        return View(users);
    }
}
