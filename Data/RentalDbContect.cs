using Microsoft.EntityFrameworkCore;
using AspCoreFirstApp2526.Models;

namespace AspCoreFirstApp2526.Data;

public class RentalDbContext : DbContext
{
    public RentalDbContext(DbContextOptions<RentalDbContext> options) : base(options) { }

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Rental> Rentals => Set<Rental>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>().HasData(
            new Customer { Id = 1, Name = "Alice" },
            new Customer { Id = 2, Name = "Bob" });
    }
}