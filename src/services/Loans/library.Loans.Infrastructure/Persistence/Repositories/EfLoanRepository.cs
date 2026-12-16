
using library.Loans.Application.Interfaces;
using library.Loans.Domain.Entities;
using library.Loans.Domain.Identifiers;
using library.Loans.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace library.Loans.Infrastructure.Persistence.Repositories;

internal sealed class EfLoanRepository : ILoanRepository
{
    private readonly LoansDbContext _context;

    public EfLoanRepository(LoansDbContext context)
    {
        _context = context;
    }

    public async Task<Loan?> GetByIdAsync(LoanId id)
    {
        return await _context.Loans
            .FirstOrDefaultAsync(loan => loan.Id == id);
    }

    public async Task AddAsync(Loan loan)
    {
        await _context.Loans.AddAsync(loan);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Loan loan)
    {
        _context.Loans.Update(loan);
        await _context.SaveChangesAsync();
    }

    public async Task<IReadOnlyList<Loan>> GetAllAsync()
    {
        return await _context.Loans
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Loan?> GetByIdReadOnlyAsync(LoanId id)
    {
        return await _context.Loans
            .AsNoTracking()
            .FirstOrDefaultAsync(loan => loan.Id == id);
    }
}
