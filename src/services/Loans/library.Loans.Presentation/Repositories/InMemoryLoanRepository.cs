using library.Loans.Application.Interfaces;
using library.Loans.Domain.Entities;
using library.Loans.Domain.Identifiers;

namespace library.Loans.Presentation.Repositories;

public class InMemoryLoanRepository : ILoanRepository
{
    private readonly Dictionary<Guid, Loan> _loans = new();

    public Task<Loan?> GetByIdAsync(LoanId id)
    {
        _loans.TryGetValue(id.Value, out var loan);
        return Task.FromResult(loan);
    }

    public Task AddAsync(Loan loan)
    {
        _loans.Add(loan.Id.Value, loan);
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Loan loan)
    {
        _loans[loan.Id.Value] = loan;
        return Task.CompletedTask;
    }
}