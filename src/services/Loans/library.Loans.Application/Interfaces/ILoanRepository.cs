using library.Loans.Domain.Entities;
using library.Loans.Domain.Identifiers;

namespace library.Loans.Application.Interfaces;

public interface ILoanRepository
{
    Task<Loan?> GetByIdAsync(LoanId id);

    Task AddAsync(Loan loan);

    Task UpdateAsync(Loan loan);
}