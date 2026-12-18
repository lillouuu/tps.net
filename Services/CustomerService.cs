using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AspCoreFirstApp2526.Data;
using AspCoreFirstApp2526.Models;
using AspCoreFirstApp2526.Repositories;
using AspCoreFirstApp2526.ViewModels;

namespace AspCoreFirstApp2526.Services;

public class CustomerService : ICustomerService
{
    private readonly IGenericRepository<Customer> _customers;
    private readonly IGenericRepository<MembershipType> _memberships;
    private readonly IUnitOfWork<RentalDbContext> _uow;

    public CustomerService(IGenericRepository<Customer> customers,
        IGenericRepository<MembershipType> memberships,
        IUnitOfWork<RentalDbContext> uow)
    {
        _customers = customers;
        _memberships = memberships;
        _uow = uow;
    }

    // Approach 1: Include (loads full entities)
    public async Task<List<CustomerListItemViewModel>> GetListAsync()
    {
        var query = _customers.Query()
            .Include(c => c.MembershipType)
            .OrderBy(c => c.Name);

        Console.WriteLine(query.ToQueryString());

        var customers = await query.ToListAsync();
        return customers.Select(c => new CustomerListItemViewModel
        {
            Name = c.Name,
            Email = c.Email,
            MembershipName = c.MembershipType?.Name ?? "",
            DiscountPercent = c.MembershipType?.DiscountPercent ?? 0
        }).ToList();
    }

    // Approach 2: Select into a ViewModel (loads only the useful columns)
    public async Task<List<CustomerListItemViewModel>> GetListLightAsync()
    {
        var query = _customers.Query()
            .OrderBy(c => c.Name)
            .Select(c => new CustomerListItemViewModel
            {
                Name = c.Name,
                Email = c.Email,
                MembershipName = c.MembershipType!.Name,
                DiscountPercent = c.MembershipType!.DiscountPercent
            });

        Console.WriteLine(query.ToQueryString());

        return await query.ToListAsync();
    }

    public async Task<List<SelectListItem>> GetMembershipOptionsAsync()
        => await _memberships.Query()
            .Select(m => new SelectListItem { Text = m.Name, Value = m.Id.ToString() })
            .ToListAsync();

    public async Task CreateAsync(Customer customer)
    {
        await _customers.AddAsync(customer);
        await _uow.SaveChangesAsync();
    }

    private const int StandardMembershipId = 1;   // seeded "Standard" membership

    public async Task<Customer> CreateForUserAsync(string name, string? email)
    {
        var customer = new Customer
        {
            Name = name,
            Email = email,
            MembershipTypeId = StandardMembershipId
        };
        await _customers.AddAsync(customer);
        await _uow.SaveChangesAsync();
        return customer;
    }

    public async Task DeleteAsync(int id)
    {
        var customer = await _customers.GetByIdAsync(id);
        if (customer == null) return;
        _customers.Remove(customer);
        await _uow.SaveChangesAsync();
    }
}
