using Microsoft.EntityFrameworkCore;

namespace AspCoreFirstApp2526.Repositories;

public interface IUnitOfWork<TContext> where TContext : DbContext
{
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}

public class UnitOfWork<TContext> : IUnitOfWork<TContext> where TContext : DbContext
{
    private readonly TContext _context;
    public UnitOfWork(TContext context) => _context = context;

    public Task<int> SaveChangesAsync(CancellationToken ct = default)
        => _context.SaveChangesAsync(ct);
}