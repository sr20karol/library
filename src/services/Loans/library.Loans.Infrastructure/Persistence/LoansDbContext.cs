
using library.Loans.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace library.Loans.Infrastructure.Persistence;

internal class LoansDbContext : DbContext
{
    public LoansDbContext(DbContextOptions<LoansDbContext> options)
        : base(options)
    {
    }

    public DbSet<Loan> Loans => Set<Loan>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(LoansDbContext).Assembly);
    }
}
