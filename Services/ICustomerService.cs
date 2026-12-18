using Microsoft.AspNetCore.Mvc.Rendering;
using AspCoreFirstApp2526.Models;
using AspCoreFirstApp2526.ViewModels;

namespace AspCoreFirstApp2526.Services;

public interface ICustomerService
{
    Task<List<CustomerListItemViewModel>> GetListAsync();        // Include approach
    Task<List<CustomerListItemViewModel>> GetListLightAsync();   // Select approach
    Task<List<SelectListItem>> GetMembershipOptionsAsync();
    Task CreateAsync(Customer customer);

    // Used at registration: creates the Customer linked to a new account (default "Standard" membership)
    Task<Customer> CreateForUserAsync(string name, string? email);
    Task DeleteAsync(int id);
}
